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
        public Registration()
        {
            InitializeComponent();
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;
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

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (currentFrame != null)
            {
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
                string folderPath = Path.Combine(Application.StartupPath, "OfflineData");
                Directory.CreateDirectory(folderPath);
                string fileName = $"{txtFname.Text.ToString()}_{txtLname.Text.ToString()}_{txtMobile.Text.ToString()}.json";
                string filePath = Path.Combine(folderPath, fileName);

                UserModel data = new UserModel
                {
                    BiomatricLogId = biometricid,
                    fname = txtFname.Text.ToString(),
                    mname = txtMname.Text.ToString(),
                    lname = txtLname.Text.ToString(),
                    mobile = txtMobile.Text.ToString(),
                    gender = txtGender.Text.ToString(),
                    CreatedTime = DateTime.Now,
                    dob = Convert.ToDateTime( txtDob.Text.ToString())

                };

                string json = JsonConvert.SerializeObject(data);
                File.WriteAllText(filePath, json);

                //    MessageBox.Show("Data saved locally for sync later.", "Offline Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving offline: " + ex.Message);
            }

        }
    }
}
