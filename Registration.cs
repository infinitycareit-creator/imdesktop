using AForge.Video;
using AForge.Video.DirectShow;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Pipelines;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMIDesktopApp
{
    public partial class Registration : Form
    {
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private Bitmap currentFrame;
        public byte[] UserImageBytes;
        private bool isRestarting = false;

        //private MonthCalendar monthCalendar;

        //private void InitializeCalendar()
        //{
        //    monthCalendar1 = new MonthCalendar();
        //    monthCalendar1.Name = "monthCalendar1";
        //    monthCalendar1.MaxSelectionCount = 1;
        //    monthCalendar1.Visible = false;
        //    monthCalendar1.DateChanged += monthCalendar1_DateChanged;
        //    monthCalendar1.Location = new Point(300, 200); // Adjust as needed
        //    this.Controls.Add(monthCalendar1);
        //}

        public Registration()
        {
            InitializeComponent();
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;
            this.FormClosing += Registration_FormClosing; // Subscribe to the FormClosing event

            // Add gender options to the ComboBox
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
            comboBox1.Items.Add("Other");
            comboBox1.SelectedIndex = 0; // Optional: default to Male

            //InitializeCalendar();
        }
        // Event handler for the FormClosing event
        private void Registration_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isRestarting)
            {
                // Prevent the dialog and double-execution during restart
                return;
            }
            // Add any actions you want to perform before the form closes
            // For example, you can display a confirmation dialog or clean up resources

            DialogResult result = MessageBox.Show("Are you sure you want to close?", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question);



            //if (result == DialogResult.No)
            //{
            //    e.Cancel = true;
            //    return;
            //}

            // Mark that restart is in progress
            isRestarting = true;

            // Clear session and restart app
            Session.Clear();

            // Restart the app cleanly
            System.Diagnostics.Process.Start(Application.ExecutablePath); 
          //  Application.Restart();
            Environment.Exit(0);  // Hard exit current process


            // If the user clicks 'No', cancel the form closing
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }

            else
            {// Find and close any open instance of Login form
             //   e.Cancel = true;
             //   this.Close();
                foreach (Form form in Application.OpenForms)
                {
                    if (form is Login)
                    {
                        form.Invoke((MethodInvoker)(() => form.Close()));
                        break;
                    }
                }
                Session.Clear(); // Clean up if needed
                Application.Restart(); // Relaunch the app from Program.cs
                Application.Exit();

                // Close current form (e.g., dashboard)

                //    Application.Exit();  // Ensures all forms and session data are cleared
                // Perform any necessary cleanup or actions here before the form closes
                // For example, saving data or releasing resources
            }
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count == 0)
            {
                MessageBox.Show("No webcam found.");
                return;
            }

            videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += VideoSource_NewFrame;
            videoSource.Start();
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            picCamera.Image = frame;
            currentFrame = frame;
        }
        public byte[] ConvertBitmapToBytes(Bitmap bitmap)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (currentFrame != null)
            {
                UserImageBytes = ConvertBitmapToBytes(currentFrame);
                picCamera.Image = (Bitmap)currentFrame.Clone();
                MessageBox.Show("Image captured!");
            }
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {

            string folderPath1 = Path.Combine(Application.StartupPath, "OfflineData");
            Directory.CreateDirectory(folderPath1);

            if (picCamera.Image != null)
            {
                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "CapturedImages");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"Image_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                string imagePath = Path.Combine(folderPath, fileName);

                picCamera.Image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                MessageBox.Show("Image saved at: " + imagePath);

                // Store or use imagePath as needed
                string savedImagePath = imagePath;
            }
            else
            {
                MessageBox.Show("No image to save.");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "OfflineUserData");
                Directory.CreateDirectory(folderPath);
                string fileName = $"{txtFname.Text.ToString()}_{txtLname.Text.ToString()}_{txtMobile.Text.ToString()}.json";
                string filePath = Path.Combine(folderPath, fileName);
                int usergender;
                if (comboBox1.SelectedItem?.ToString() == "Male")
                {
                    usergender = 1;
                }
                else
                {
                    usergender = 2;
                }
            


                Session.BiometricID = GenerateUniqueId(txtCity.Text.ToString(), txtFname.Text.ToString(), txtLname.Text.ToString());
                UserModel data = new UserModel
                {
                    BiomatricLogId = Session.BiometricID,
                    fname = txtFname.Text.ToString(),
                    mname = txtMname.Text.ToString(),
                    lname = txtLname.Text.ToString(),
                    mobile = txtMobile.Text.ToString(),
                    //gender = txtGender.Text.ToString(),
                    gender = usergender.ToString(),
                    UserImage = UserImageBytes,
                    CreatedTime = DateTime.Now,
                    city = txtCity.Text.ToString(),
                    //dob = Convert.ToDateTime(txtDob.Text.ToString())
                    dob = monthCalendar1.SelectionStart
                };
            
            

                string json = JsonConvert.SerializeObject(data);
                File.WriteAllText(filePath, json);

                dashboard form1 = new dashboard(Session.BiometricID, 0);
                form1.Show();
                //    MessageBox.Show("Data saved locally for sync later.", "Offline Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving offline: " + ex.Message);
            }

        }


        public static string GenerateUniqueId(string City = "", string FirstName = "", string LastName = "")
        {

            string cityCode = City.Length >= 3 ? City.Substring(0, 3).ToUpper() : City.ToUpper();
            string firstInitial = !string.IsNullOrEmpty(FirstName) ? FirstName.Substring(0, 1).ToUpper() : "";
            string lastInitial = !string.IsNullOrEmpty(LastName) ? LastName.Substring(0, 1).ToUpper() : "";


            string uniqueId;

            string timePart = DateTime.Now.ToString("yyyyMMddHHmmssfff");

                    uniqueId = $"IMI-{cityCode}-{firstInitial}{lastInitial}-{timePart}";


            return uniqueId;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
           // monthCalendar1.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select an Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picCamera.Image = Image.FromFile(ofd.FileName);
                }
                UserImageBytes = ConvertBitmapToBytes((Bitmap)picCamera.Image);
            }
        }
    }
}
