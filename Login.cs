using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMIDesktopApp
{
    public partial class Login : Form
    {
        int progressValue = 0;
        public Login()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string biometricId = txtBiometricid.Text;
            string connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                string query = "SELECT COUNT(*) FROM ClientInformation WHERE Biomatric = @Biomatric";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Biomatric", biometricId);
                    try
                    {
                        connection.Open();
                        int count = (int)command.ExecuteScalar();

                        if (count > 0 && biometricId.Length > 4)
                        {
                            lblStatus.Text = "";
                            int lineCount = 0;
                            Session.BiometricID = biometricId;
                            dashboard form1 = new dashboard(Session.BiometricID, lineCount);
                            form1.Show();
                        }
                        else
                        {
                            //MessageBox.Show("Invalid Biometric ID. Please enter correct Biometric ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            lblStatus.Text = "Invalid Biometric ID. Please enter correct Biometric ID.";
                            lblStatus.ForeColor = Color.Red;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressValue < 100)
            {
                progressValue += 5; // Increase slowly (adjust if needed)
                progressBar1.Value = progressValue;
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Sync Completed!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                progressBar1.Visible = false;
            }
        }

        private void syncData_Click(object sender, EventArgs e)
        {

            progressBar1.Value = 0;
            progressBar1.Visible = true;
            progressValue = 0;
            timer1.Start(); // Start progress animation
            string folderPath = Path.Combine(Application.StartupPath, "OfflineData");
            string userfolderPath = Path.Combine(Application.StartupPath, "OfflineUserData");
            if (!Directory.Exists(userfolderPath))
            {
                MessageBox.Show("No offline data to sync.");
               // return;
            }
            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("No offline data to sync.");
               // return;
            }

            foreach (string userfile in Directory.GetFiles(userfolderPath, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(userfile);
                    var data = JsonConvert.DeserializeObject<UserModel>(json);
                    if (data != null)
                    {
                        bool sucess = SaveUserDateToDatabase(data); // sync to DB
                        AddUserProfile(data);
                        if (sucess) File.Delete(userfile); // remove file after sync
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error syncing file: " + userfile + "\n" + ex.Message);
                }
            }

            foreach (string file in Directory.GetFiles(folderPath, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var data = JsonConvert.DeserializeObject<fingureprintModel>(json);
                    if (data != null)
                    {
                    bool sucess=    SaveFingerprintToDatabase(data); // sync to DB
                        if(sucess)File.Delete(file); // remove file after sync
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error syncing file: " + file + "\n" + ex.Message);
                }
            }
            progressBar1.Visible = false;
            MessageBox.Show("Sync completed.");
        }

        private string UploadImageBytes(byte[] imageBytes, string folderName, string fileName)
        {
            string baseUrl = "https://live.imiinfinitycare.com"; // replace with your MVC project's running URL
            string requestUrl = $"{baseUrl}/FileUpload/UploadImage?folderName={Uri.EscapeDataString(folderName)}";

            using (var client = new HttpClient())
            using (var content = new MultipartFormDataContent())
            {
                var stream = new MemoryStream(imageBytes);
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

                content.Add(fileContent, "file", fileName);

                HttpResponseMessage response = client.PostAsync(requestUrl, content).Result; // synchronous call

                if (response.IsSuccessStatusCode)
                {
                    string json = response.Content.ReadAsStringAsync().Result; // synchronous read
                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    return result.path;
                }
                else
                {
                    throw new Exception($"Upload failed: {response.StatusCode}");
                }
            }
        }
        private string UploadUserImageBytes(byte[] imageBytes, string folderName, string fileName)
        {
            string baseUrl = "https://app.imiinfinitycare.com"; // Make sure this is correct
            string requestUrl = $"{baseUrl}/clientPhoto"; // Must match your server endpoint

            using (var client = new HttpClient())
            using (var content = new MultipartFormDataContent())
            using (var stream = new MemoryStream(imageBytes))
            {
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

                content.Add(fileContent, "file", fileName);
                content.Add(new StringContent(folderName), "folderName"); // Only if server expects it

                try
                {
                    HttpResponseMessage response = client.PostAsync(requestUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string json = response.Content.ReadAsStringAsync().Result;
                        dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                        return result?.path ?? throw new Exception("Path not found in response.");
                    }
                    else
                    {
                        string responseBody = response.Content.ReadAsStringAsync().Result;
                        throw new Exception($"Upload failed: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {responseBody}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error during image upload: " + ex.Message, ex);
                }
            }
        }



        public bool SaveFingerprintToDatabase(fingureprintModel data)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString;
                connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();

                        string imagePath = Convert.ToString(data.Hand + "-" + data.FingerType + "-" + data.PositionOfFingerprint + ".jpg");
                        cmd.CommandText = CheckIfRecordExists(con, data) ?
                            "UPDATE BiomatricFingerprintMapping SET FingerprintImagePath = @FingerprintImagePath, UpdatedTime = @UpdatedTime WHERE Hand = @Hand AND FingerType = @FingerType AND PositionOfFingerprint = @PositionOfFingerprint and BiomatricLogId = @BiomatricLogId" :
                            "INSERT INTO BiomatricFingerprintMapping (BiomatricLogId, Hand, FingerType, PositionOfFingerprint, FingerprintImagePath, CreatedTime, UpdatedTime) VALUES (@BiomatricLogId, @Hand, @FingerType, @PositionOfFingerprint, @FingerprintImagePath, @CreatedTime, @UpdatedTime)";

                        cmd.Parameters.AddWithValue("@BiomatricLogId", data.BiomatricLogId);
                        cmd.Parameters.AddWithValue("@Hand", data.Hand);
                        cmd.Parameters.AddWithValue("@FingerType", data.FingerType);
                        cmd.Parameters.AddWithValue("@PositionOfFingerprint", data.PositionOfFingerprint);
                        cmd.Parameters.AddWithValue("@FingerprintImagePath",  UploadImageBytes(data.FingerprintImage, data.BiomatricLogId, imagePath));
                        cmd.Parameters.AddWithValue("@CreatedTime", data.CreatedTime);
                        cmd.Parameters.AddWithValue("@UpdatedTime", data.UpdatedTime);

                        cmd.ExecuteNonQuery();
                        con.Close();
                        return  true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Sync Error: " + ex.Message);
                return false;
            }
        }


        public bool SaveUserDateToDatabase(UserModel data)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString;
                connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();

                        string imagePath = Convert.ToString(data.BiomatricLogId + ".jpg");
                        cmd.CommandText = "INSERT INTO ClientInformation (Biomatric, FristName, LastName, ParentsName,ClientPhoto, MobileNo, Gender, DOB,CreatedTime,UserProfileID) VALUES (@Biomatric,  @FristName, @LastName, @ParentsName,@ClientPhoto, @MobileNo, @Gender, @DOB, @CreatedTime,@UserProfileID)";

                        cmd.Parameters.AddWithValue("@Biomatric", data.BiomatricLogId);
                        cmd.Parameters.AddWithValue("@FristName", data.fname);
                        cmd.Parameters.AddWithValue("@LastName", data.lname);
                        cmd.Parameters.AddWithValue("@ParentsName", data.mname);
                        cmd.Parameters.AddWithValue("@ClientPhoto", UploadImageBytes(data.UserImage, data.BiomatricLogId, imagePath));
                        cmd.Parameters.AddWithValue("@CreatedTime", data.CreatedTime);
                        cmd.Parameters.AddWithValue("@MobileNo", data.mobile);
                        cmd.Parameters.AddWithValue("@Gender", data.gender);
                        cmd.Parameters.AddWithValue("@UserProfileID", Guid.NewGuid());

                        var cityValue = string.IsNullOrWhiteSpace(data.city) ? DBNull.Value : (object)data.city;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = cityValue;



                        cmd.Parameters.AddWithValue("@DOB", data.dob);

                        cmd.ExecuteNonQuery();
                        con.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Sync Error: " + ex.Message);
                return false;
            }
        }


        // 🔹 Add New testinfo
        public bool AddUserProfile(UserModel data)
        {

            string connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO [userprofile]
            (
                [UserProfileID], [PID], [FirstName], [LastName], [ParentName], [ethnicity], 
                [ugroup], [Sex], [Blood], [Birthday], [HTel], [CellPhone], [Email], 
                [reference], [city], [zipcode], [state], [Addr], [Photo], [TestUnit], 
                [HandinessLeft], [HandinessRight], [Language], [Userid], [id], [UniqID], 
                [CreateDate], [EditDate]
            )
            VALUES
            (
                @UserProfileID, @PID, @FirstName, @LastName, @ParentName, @ethnicity, 
                @ugroup, @Sex, @Blood, @Birthday, @HTel, @CellPhone, @Email, 
                @reference, @city, @zipcode, @state, @Addr, @Photo, @TestUnit, 
                @HandinessLeft, @HandinessRight, @Language, @Userid, @id, @UniqID, 
                @CreateDate, @EditDate
            )", conn);

                // Set parameters
                cmd.Parameters.AddWithValue("@UserProfileID", Guid.NewGuid());
                cmd.Parameters.AddWithValue("@PID", data.BiomatricLogId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FirstName", data.fname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", data.lname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentName", data.mname ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ethnicity", "");
                cmd.Parameters.AddWithValue("@ugroup", "");
                cmd.Parameters.AddWithValue("@Sex", data.gender ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Blood", "");
                cmd.Parameters.AddWithValue("@Birthday", data.dob == default ? (object)DBNull.Value : data.dob);
                cmd.Parameters.AddWithValue("@HTel", data.mobile ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CellPhone", data.mobile ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", "");
                cmd.Parameters.AddWithValue("@reference", "");
                cmd.Parameters.AddWithValue("@city", data.city ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@zipcode", "");
                cmd.Parameters.AddWithValue("@state", "");
                cmd.Parameters.AddWithValue("@Addr", "");
                cmd.Parameters.AddWithValue("@Photo", "");
                cmd.Parameters.AddWithValue("@TestUnit", "");
                cmd.Parameters.AddWithValue("@HandinessLeft", "");
                cmd.Parameters.AddWithValue("@HandinessRight", "");
                cmd.Parameters.AddWithValue("@Language", "");
                cmd.Parameters.AddWithValue("@Userid", "IMI");
                cmd.Parameters.AddWithValue("@id", "");
                cmd.Parameters.AddWithValue("@UniqID", "111111");
                cmd.Parameters.AddWithValue("@CreateDate", data.CreatedTime == default ? DateTime.Now : data.CreatedTime);
                cmd.Parameters.AddWithValue("@EditDate", data.CreatedTime == default ? DateTime.Now : data.CreatedTime);

                return cmd.ExecuteNonQuery() > 0;
            }

            //            using (MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString))
            //            {
            //                conn.Open();
            //                MySqlCommand cmd = new MySqlCommand(@"INSERT INTO `inmuin`.`userprofile`
            //(
            //    `UserProfileID`, `PID`, `FirstName`, `LastName`, `ParentName`, `ethnicity`, 
            //    `ugroup`, `Sex`, `Blood`, `Birthday`, `HTel`, `CellPhone`, `Email`, 
            //    `reference`, `city`, `zipcode`, `state`, `Addr`, `Photo`, `TestUnit`, 
            //    `HandinessLeft`, `HandinessRight`, `Language`, `Userid`, `id`, `UniqID`, 
            //    `CreateDate`, `EditDate`
            //)
            //VALUES
            //(
            //    @UserProfileID, @PID, @FirstName, @LastName, @ParentName, @ethnicity, 
            //    @ugroup, @Sex, @Blood, @Birthday, @HTel, @CellPhone, @Email, 
            //    @reference, @city, @zipcode, @state, @Addr, @Photo, @TestUnit, 
            //    @HandinessLeft, @HandinessRight, @Language, @Userid, @id, @UniqID, 
            //    @CreateDate, @EditDate
            //)", conn);

            //                // Set parameters
            //                cmd.Parameters.AddWithValue("@UserProfileID", Guid.NewGuid());
            //                cmd.Parameters.AddWithValue("@PID", data.BiomatricLogId);
            //                cmd.Parameters.AddWithValue("@FirstName", data.fname);
            //                cmd.Parameters.AddWithValue("@LastName", data.lname);
            //                cmd.Parameters.AddWithValue("@ParentName", data.mname);
            //                cmd.Parameters.AddWithValue("@ethnicity", "");
            //                cmd.Parameters.AddWithValue("@ugroup", ""); // need to discusss
            //                cmd.Parameters.AddWithValue("@Sex", data.gender);
            //                cmd.Parameters.AddWithValue("@Blood", "");
            //                cmd.Parameters.AddWithValue("@Birthday", data.dob);
            //                cmd.Parameters.AddWithValue("@HTel", data.mobile);
            //                cmd.Parameters.AddWithValue("@CellPhone", data.mobile);
            //                cmd.Parameters.AddWithValue("@Email", "");
            //                cmd.Parameters.AddWithValue("@reference", "");
            //                cmd.Parameters.AddWithValue("@city", data.city);
            //                cmd.Parameters.AddWithValue("@zipcode", "");
            //                cmd.Parameters.AddWithValue("@state", "");
            //                cmd.Parameters.AddWithValue("@Addr", "");
            //                cmd.Parameters.AddWithValue("@Photo", "");
            //                cmd.Parameters.AddWithValue("@TestUnit", "");
            //                cmd.Parameters.AddWithValue("@HandinessLeft", "");
            //                cmd.Parameters.AddWithValue("@HandinessRight", "");
            //                cmd.Parameters.AddWithValue("@Language", "");
            //                cmd.Parameters.AddWithValue("@Userid", "IMI");
            //                cmd.Parameters.AddWithValue("@id", "");
            //                cmd.Parameters.AddWithValue("@UniqID", "111111");
            //                cmd.Parameters.AddWithValue("@CreateDate", data.CreatedTime);
            //                cmd.Parameters.AddWithValue("@EditDate", data.CreatedTime);

            //                return cmd.ExecuteNonQuery() > 0;
            //            }
        }
        public bool SaveFingerprintToMySqlDatabase(fingureprintModel data)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString;
                connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();

                        string imagePath = Convert.ToString(data.Hand + "-" + data.FingerType + "-" + data.PositionOfFingerprint + ".jpg");
                        cmd.CommandText = CheckIfRecordExists(con, data) ?
                            "UPDATE BiomatricFingerprintMapping SET FingerprintImagePath = @FingerprintImagePath, UpdatedTime = @UpdatedTime WHERE Hand = @Hand AND FingerType = @FingerType AND PositionOfFingerprint = @PositionOfFingerprint and BiomatricLogId = @BiomatricLogId" :
                            "INSERT INTO BiomatricFingerprintMapping (BiomatricLogId, Hand, FingerType, PositionOfFingerprint, FingerprintImagePath, CreatedTime, UpdatedTime) VALUES (@BiomatricLogId, @Hand, @FingerType, @PositionOfFingerprint, @FingerprintImagePath, @CreatedTime, @UpdatedTime)";

                        cmd.Parameters.AddWithValue("@BiomatricLogId", data.BiomatricLogId);
                        cmd.Parameters.AddWithValue("@Hand", data.Hand);
                        cmd.Parameters.AddWithValue("@FingerType", data.FingerType);
                        cmd.Parameters.AddWithValue("@PositionOfFingerprint", data.PositionOfFingerprint);
                        cmd.Parameters.AddWithValue("@FingerprintImagePath", UploadImageBytes(data.FingerprintImage, data.BiomatricLogId, imagePath));
                        cmd.Parameters.AddWithValue("@CreatedTime", data.CreatedTime);
                        cmd.Parameters.AddWithValue("@UpdatedTime", data.UpdatedTime);

                        cmd.ExecuteNonQuery();
                        con.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Sync Error: " + ex.Message);
                return false;
            }
        }
        public bool SaveUserDateToMySqlDatabase(UserModel data)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString;
                connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();

                        string imagePath = Convert.ToString(data.BiomatricLogId + ".jpg");
                        cmd.CommandText = "INSERT INTO ClientInformation (Biomatric, FristName, LastName, ParentsName,ClientPhoto, MobileNo, Gender, DOB,CreatedTime) VALUES (@Biomatric,  @FristName, @LastName, @ParentsName,@ClientPhoto, @MobileNo, @Gender, @DOB, @CreatedTime)";

                        cmd.Parameters.AddWithValue("@Biomatric", data.BiomatricLogId);
                        cmd.Parameters.AddWithValue("@FristName", data.fname);
                        cmd.Parameters.AddWithValue("@LastName", data.lname);
                        cmd.Parameters.AddWithValue("@ParentsName", data.mname);
                        cmd.Parameters.AddWithValue("@ClientPhoto", UploadImageBytes(data.UserImage, data.BiomatricLogId, imagePath));
                        cmd.Parameters.AddWithValue("@CreatedTime", data.CreatedTime);
                        cmd.Parameters.AddWithValue("@MobileNo", data.mobile);
                        cmd.Parameters.AddWithValue("@Gender", data.gender);

                        var cityValue = string.IsNullOrWhiteSpace(data.city) ? DBNull.Value : (object)data.city;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = cityValue;



                        cmd.Parameters.AddWithValue("@DOB", data.dob);

                        cmd.ExecuteNonQuery();
                        con.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Sync Error: " + ex.Message);
                return false;
            }
        }

        private bool CheckIfRecordExists(SqlConnection con, fingureprintModel data)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM BiomatricFingerprintMapping WHERE Hand = @Hand AND FingerType = @FingerType AND PositionOfFingerprint = @PositionOfFingerprint AND BiomatricLogId = @BiomatricLogId", con))
            {
                cmd.Parameters.AddWithValue("@Hand", data.Hand);
                cmd.Parameters.AddWithValue("@FingerType", data.FingerType);
                cmd.Parameters.AddWithValue("@PositionOfFingerprint", data.PositionOfFingerprint);
                cmd.Parameters.AddWithValue("@BiomatricLogId", data.BiomatricLogId);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public async Task<bool> UploadImageToServer(byte[] imageBytes, string fileName, string biomatricLogId)
        {
            try
            {
                string base64Image = Convert.ToBase64String(imageBytes);

                var payload = new
                {
                    biomatricLogId = biomatricLogId,
                    fileName = fileName,
                    imageBytes = imageBytes
                };

                using (HttpClient client = new HttpClient())
                {
                    string serverUrl = "http://your-server-url/Fingerprint/UploadFingerprintImage";
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(serverUrl, content);
                    var result = await response.Content.ReadAsStringAsync();

                    if (result.Contains("Success"))
                        return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Image upload failed: " + ex.Message);
            }

            return false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {

            Registration form1 = new Registration();
            form1.Show();
        }
    }
}
