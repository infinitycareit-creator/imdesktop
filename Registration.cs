using AForge.Video;
using AForge.Video.DirectShow;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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

            // Add gender options to the ComboBox
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");
            comboBox1.Items.Add("Other");
            comboBox1.SelectedIndex = 0; // Optional: default to Male

            //InitializeCalendar();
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

           // string folderPath = Path.Combine(Application.StartupPath, "OfflineData");
           // Directory.CreateDirectory(folderPath);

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
    }
}
