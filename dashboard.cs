//using PatternRecognition.FingerprintRecognition.Applications;
//using PatternRecognition.FingerprintRecognition.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace IMIDesktopApp
{
    public partial class dashboard : Form, DPFP.Capture.EventHandler
    {
        public DPFP.Capture.Capture Capturer;
        string biometricid = Session.BiometricID;
        private int lineCount;
        int largeimageHeight = 463;
        int largeimagewidth = 312;
        int largeImageHeight = 73;
        int largeImagewidth = 100;
        private bool isRestarting = false;


        public dashboard(string Biometricid, int lineCount)
        {
            InitializeComponent();
            this.FormClosing += dashboard_FormClosing; // Subscribe to the FormClosing event
            biometricid = Session.BiometricID; //Biometricid;
            //this.lineCount = lineCount; // Store the line count
            this.Load += dashboard_Load;
            //this.Load += Form1_Load;
            if (biometricid.Length < 4)
            {
                this.Close();
                Login login = new Login();
                login.Show();
            }

        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            OpenPopupWindow();
        }
        // Event handler for the FormClosing event
        private void dashboard_FormClosing(object sender, FormClosingEventArgs e)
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

        private void OpenPopupWindow()
        {

        }
        public void MakeReport(string message)
        {
            this.Invoke(new Action(delegate ()
            {
                StatusText.Text = message;
            }));
        }
        private void dashboard_Load(object sender, EventArgs e)
        {
            txtBiometricid.Text = biometricid;
            try
            {
                Capturer = new DPFP.Capture.Capture();
                if (Capturer != null)
                {
                    Capturer.EventHandler = this;
                    MakeReport("Press start capture to scanning");
                }
                else
                {
                    MakeReport("Can not initiate capture operation.");
                }
            }
            catch
            {
                MessageBox.Show("Cant initiate capture operation", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void OnReaderConnect(object Capture, string ReadSerialNumber)
        {
            MakeReport("the fingerprint reader was connected");
        }
        public void OnReaderDisconnect(object Capture, string ReadSerialNumber)
        {
            MakeReport("the fingerprint reader was disconnected");
        }
        public void OnFingerGone(object Capture, string ReadSerialNumber)
        {
            MakeReport("the finger was remove from fingerprint reader");
        }
        public void OnFingerTouch(object Capture, string ReadSerialNumber)
        {
            MakeReport("the fingerprint reader was Touch");
        }
        public void OnComplete(object Capture, string ReadSerialNumber, DPFP.Sample Sample)
        {
            MakeReport("the fingerprint sample was captured");
            Process(Sample);

            //FMExperimenterForm form = new FMExperimenterForm();
            //form.Show();

        }
        public void OnSampleQuality(object Capture, string ReadSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback)
        {
            if (CaptureFeedback == DPFP.Capture.CaptureFeedback.Good)
                MakeReport("The Quality of fingerprint is good");
            else
                MakeReport("The quality of fingerprint is poor");
        }
        public Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            DPFP.Capture.SampleConversion Convertor = new DPFP.Capture.SampleConversion();
            Bitmap bitmap = null;
            Convertor.ConvertToPicture(Sample, ref bitmap);
            return bitmap;
        }
        public fingureprintModel DrawPicture(Bitmap bitmap)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            if (Session.elementID == "btnLHThumbLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLthumbL.Image = new Bitmap(bitmap, picLthumbL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });

                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHThumbCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLthumbC.Image = new Bitmap(bitmap, picLthumbC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHThumbRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLthumbR.Image = new Bitmap(bitmap, picLthumbR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHIndexLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLindexL.Image = new Bitmap(bitmap, picLindexL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHIndexCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLindexC.Image = new Bitmap(bitmap, picLindexC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHIndexRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLindexR.Image = new Bitmap(bitmap, picLindexR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHMiddleLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLmiddleL.Image = new Bitmap(bitmap, picLmiddleL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHMiddleCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLmiddleC.Image = new Bitmap(bitmap, picLmiddleC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHTMiddleRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLmiddleR.Image = new Bitmap(bitmap, picLmiddleR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHRingLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLringL.Image = new Bitmap(bitmap, picLringL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHRingCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLringC.Image = new Bitmap(bitmap, picLringC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHRingRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLringR.Image = new Bitmap(bitmap, picLringR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHLittleLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLlittleL.Image = new Bitmap(bitmap, picLlittleL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHLittleCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLlittleC.Image = new Bitmap(bitmap, picLlittleC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnLHLittleRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 2;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picLlittleR.Image = new Bitmap(bitmap, picLlittleR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHThumbLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRthumbL.Image = new Bitmap(bitmap, picRthumbL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHThumbCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRthumbC.Image = new Bitmap(bitmap, picRthumbC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHThumbRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 1;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRthumbR.Image = new Bitmap(bitmap, picRthumbR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHIndexLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRindexL.Image = new Bitmap(bitmap, picRindexL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHIndexCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRindexC.Image = new Bitmap(bitmap, picRindexC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHIndexRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 2;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRindexR.Image = new Bitmap(bitmap, picRindexR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHMiddleLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRmiddleL.Image = new Bitmap(bitmap, picRmiddleL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHMiddleCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRmiddleC.Image = new Bitmap(bitmap, picRmiddleC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHMiddleRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 3;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRmiddleR.Image = new Bitmap(bitmap, picRmiddleR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHRingLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRringL.Image = new Bitmap(bitmap, picRringL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHRingCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRringC.Image = new Bitmap(bitmap, picRringC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHRingRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 4;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRringR.Image = new Bitmap(bitmap, picRringR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHLittleLS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 1;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRlittleL.Image = new Bitmap(bitmap, picRlittleL.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHLittleCS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 2;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRlittleC.Image = new Bitmap(bitmap, picRlittleC.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            else if (Session.elementID == "btnRHLittleRS")
            {
               bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone);
                fingureprintModel.CreatedTime = System.DateTime.Now;
                fingureprintModel.Hand = 1;
                fingureprintModel.FingerType = 5;
                fingureprintModel.PositionOfFingerprint = 3;
                fingureprintModel.FingerprintImage = ConvertBitmapToBytes(bitmap);
                picRlittleR.Image = new Bitmap(bitmap, picRlittleR.Size);
                picAllscan.Invoke((MethodInvoker)delegate { picAllscan.Image = new Bitmap(bitmap, largeimagewidth, largeimageHeight); });
                return fingureprintModel;
            }
            return fingureprintModel;
        }
        public void loadCapture()
        {
            try
            {
                Capturer = new DPFP.Capture.Capture();
                if (Capturer != null)
                {
                    Capturer.EventHandler = this;
                    MakeReport("Press start capture to scanning");
                }
                else
                {
                    MakeReport("Can not initiate capture operation.");
                }
            }
            catch
            {
                MessageBox.Show("Cant initiate capture operation", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void checkCapture()
        {

            if (Capturer != null)
            {
                try
                {
                    Capturer.StartCapture();
                    MakeReport("Using the fingerprint reader, scan your fingerprint.");
                }
                catch
                {
                    MakeReport("can't initiate Capture!");
                }
            }
        }
        private void btnLHThumbLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHThumbLS";
            loadCapture();
            checkCapture();
        }
        private void btnLHThumbCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHThumbCS";
            loadCapture();
            checkCapture();
        }
        private void btnLHThumbRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHThumbRS";
            loadCapture();
            checkCapture();
        }
        private void btnLHIndexLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHIndexLS";
            loadCapture();
            checkCapture();
        }
        private void btnLHIndexCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHIndexCS";
            loadCapture();
            checkCapture();
        }
        private void btnLHIndexRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHIndexRS";
            loadCapture();
            checkCapture();
        }
        private void btnLHMiddleLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHMiddleLS";
            loadCapture();
            checkCapture();
        }
        private void btnLHMiddleCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHMiddleCS";
            loadCapture();
            checkCapture();
        }
        private void btnLHTMiddleRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHTMiddleRS";
            loadCapture();
            checkCapture();
        }
        private void btnLHRingLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHRingLS";
            loadCapture();
            checkCapture();
        }
        private void btnLHRingCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHRingCS";
            loadCapture();
            checkCapture();
        }
        private void btnLHRingRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHRingRS";
            loadCapture();
            checkCapture();
        }
        private void btnLHLittleLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHLittleLS";
            loadCapture();
            checkCapture();
        }
        private void btnLHLittleCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHLittleCS";
            loadCapture();
            checkCapture();
        }
        private void btnLHLittleRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnLHLittleRS";
            loadCapture();
            checkCapture();
        }
        private void btnRHThumbLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHThumbLS";
            loadCapture();
            checkCapture();
        }
        private void btnRHThumbCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHThumbCS";
            loadCapture();
            checkCapture();
        }
        private void btnRHThumbRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHThumbRS";
            loadCapture();
            checkCapture();
        }
        private void btnRHIndexLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHIndexLS";
            loadCapture();
            checkCapture();
        }
        private void btnRHIndexCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHIndexCS";
            loadCapture();
            checkCapture();
        }
        private void btnRHIndexRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHIndexRS";
            loadCapture();
            checkCapture();
        }
        private void btnRHMiddleLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHMiddleLS";
            loadCapture();
            checkCapture();
        }
        private void btnRHMiddleCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHMiddleCS";
            loadCapture();
            checkCapture();
        }
        private void btnRHMiddleRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHMiddleRS";
            loadCapture();
            checkCapture();
        }
        private void btnRHRingLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHRingLS";
            loadCapture();
            checkCapture();
        }
        private void btnRHRingCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHRingCS";
            loadCapture();
            checkCapture();
        }
        private void btnRHRingRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHRingRS";
            loadCapture();
            checkCapture();
        }
        private void btnRHLittleLS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHLittleLS";
            loadCapture();
            checkCapture();
        }
        private void btnRHLittleCS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHLittleCS";
            loadCapture();
            checkCapture();
        }
        private void btnRHLittleRS_Click(object sender, EventArgs e)
        {
            Session.elementID = "btnRHLittleRS";
            loadCapture();
            checkCapture();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //FMExperimenterForm form = new FMExperimenterForm();
            //form.Show();
            //FMExperimenterForm form = new FMExperimenterForm();
            //form.ShowInTaskbar = false; // Optional: Hide from taskbar
            //form.Visible = false;       // Hide form
            //form.Show();
        }
        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    bool isInstalled = CheckIfApplicationInstalled("FR.FMExperimenter.application");

        //    if (!isInstalled)
        //    {
        //        InstallApplication();
        //    }
        //    else
        //    {
        //        StartApplicationInBackground();
        //    }
        //}

        //private bool CheckIfApplicationInstalled(string applicationName)
        //{
        //    string pathToExecutable = @"C:\EXECompare\FR.FMExperimenter.application";
        //    return File.Exists(pathToExecutable);
        //}

        //private void InstallApplication()
        //{
        //    RunInstallerAndWait();
        //    StartApplicationInBackground();
        //}

        //private void RunInstallerAndWait()
        //{
        //    ProcessStartInfo startInfo = new ProcessStartInfo();
        //    startInfo.FileName = "FR.FMExperimenterSetup.exe"; // Example installer name
        //    using (System.Diagnostics.Process installProcess = System.Diagnostics.Process.Start(startInfo))
        //    {
        //        installProcess.WaitForExit(); // Wait for installation to complete
        //    }
        //}

        //private void StartApplicationInBackground()
        //{
        //    ProcessStartInfo startInfo = new ProcessStartInfo();
        //    startInfo.FileName = @"C:\EXECompare\FR.FMExperimenter.application"; // Example path
        //    startInfo.WindowStyle = ProcessWindowStyle.Hidden; // Start hidden
        //    System.Diagnostics.Process.Start(startInfo);
        //}

        private static async Task<string> UploadImageBytesAsync(byte[] imageBytes, string folderName, string fileName)
        {
            string baseUrl = "https://localhost:44309"; // replace with your MVC project's running URL
            string requestUrl = $"{baseUrl}/FileUpload/UploadImage?folderName={Uri.EscapeDataString(folderName)}";

            using (var client = new HttpClient())
            using (var content = new MultipartFormDataContent())
            {
                var stream = new MemoryStream(imageBytes);
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

                content.Add(fileContent, "file", fileName);

                var response = await client.PostAsync(requestUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    return result.path;
                }
                else
                {
                    throw new Exception($"Upload failed: {response.StatusCode}");
                }
            }
        }


        public void Process(DPFP.Sample Sample)
        {
            try
            {
                Bitmap fingerprintBitmap = ConvertSampleToBitmap(Sample);
                byte[] fingerprintBytes = ConvertBitmapToBytes(fingerprintBitmap);
                fingureprintModel fingureprintModel = DrawPicture(fingerprintBitmap);
                fingureprintModel.BiomatricLogId = biometricid;
                SaveFingerprintOffline( fingerprintBytes, fingureprintModel );
                //SaveFingerprintToDatabase(fingerprintBytes, fingureprintModel);
                datastore();
                MakeReport("Fingerprint image saved to the database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while processing fingerprint: " + ex.Message);
            }
        }
        public void datastore()
        {
            MakeReport(Session.elementID);
        }

        public byte[] ConvertBitmapToBytes(Bitmap bitmap)
        {
          
            using (MemoryStream stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }
        public void SaveFingerprintOffline(byte[] fingerprintImage, fingureprintModel model)
        {
            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "OfflineData");
                Directory.CreateDirectory(folderPath);

                string fileName = $"{model.BiomatricLogId}_{model.Hand}_{model.FingerType}_{model.PositionOfFingerprint}.json";
                string filePath = Path.Combine(folderPath, fileName);

                fingureprintModel data = new fingureprintModel
                {
                    BiomatricLogId = biometricid,
                    Hand = model.Hand,
                    FingerType = model.FingerType,
                    PositionOfFingerprint = model.PositionOfFingerprint,
                    FingerprintImage = fingerprintImage,
                    CreatedTime = model.CreatedTime,
                    UpdatedTime = DateTime.Now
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

        public void SaveFingerprintToDatabase(byte[] FingerprintImage, fingureprintModel fingureprintModel)
        {
            try
            {

                string connectionString = ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString;
                connectionString = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        con.Open();
                        bool recordExists = CheckIfRecordExists(con, fingureprintModel);
                        if (recordExists)
                        {
                            cmd.CommandText = "UPDATE BiomatricFingerprintMapping SET FingerprintImage = @FingerprintImage, UpdatedTime = @UpdatedTime WHERE Hand = @Hand AND FingerType = @FingerType AND PositionOfFingerprint = @PositionOfFingerprint and BiomatricLogId = @BiomatricLogId";
                        }
                        else
                        {
                            cmd.CommandText = "INSERT INTO BiomatricFingerprintMapping (BiomatricLogId, Hand, FingerType, PositionOfFingerprint, FingerprintImage, CreatedTime, UpdatedTime) VALUES (@BiomatricLogId, @Hand, @FingerType, @PositionOfFingerprint, @FingerprintImage, @CreatedTime, @UpdatedTime)";
                        }
                        string imagePath =  Convert.ToString(fingureprintModel.Hand +"-" + fingureprintModel.FingerType + "-" + fingureprintModel.PositionOfFingerprint + ".jpg");
                        //string biometricid = fingureprintModel.BiomatricLogId;
                        cmd.Parameters.AddWithValue("@BiomatricLogId", biometricid);
                        cmd.Parameters.AddWithValue("@Hand", fingureprintModel.Hand);
                        cmd.Parameters.AddWithValue("@FingerType", fingureprintModel.FingerType);
                        cmd.Parameters.AddWithValue("@PositionOfFingerprint", fingureprintModel.PositionOfFingerprint);
                        cmd.Parameters.AddWithValue("@FingerprintImage", UploadImageBytesAsync(FingerprintImage, Session.BiometricID,imagePath ));
                        cmd.Parameters.AddWithValue("@CreatedTime", fingureprintModel.CreatedTime);
                        cmd.Parameters.AddWithValue("@UpdatedTime", fingureprintModel.CreatedTime);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MakeReport("Fingerprint image saved to the database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while saving fingerprint image to the database: " + ex.Message);
            }
            MakeReport("Fingerprint image saved to the database.");
            // Save the fingerprint image to the folder
            string fileName = ConstructFingerprintFileName(fingureprintModel, biometricid);
            SaveFingerprintToFolder(FingerprintImage, fileName);
        }
        //save image in desktop database and get name 
        private string ConstructFingerprintFileName(fingureprintModel fingureprintModel, string biometricid)
        {
            // static part of the file name
            string user = "user";
            string hand, fingerType, positionOfFingerprint;
            string connectionString = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Fetch Hand
                using (SqlCommand cmd = new SqlCommand("SELECT Hand FROM BiomatricHand WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", fingureprintModel.Hand);
                    hand = cmd.ExecuteScalar().ToString();
                }

                // Fetch Finger Type
                using (SqlCommand cmd = new SqlCommand("SELECT NumberOfFinger FROM NumberOfFinger WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", fingureprintModel.FingerType);
                    fingerType = cmd.ExecuteScalar().ToString();
                }

                // Fetch Position of Fingerprint
                using (SqlCommand cmd = new SqlCommand("SELECT PositionOfFingerprint FROM PositionOfFingerprint WHERE ID = @ID", con))
                {
                    cmd.Parameters.AddWithValue("@ID", fingureprintModel.PositionOfFingerprint);
                    positionOfFingerprint = cmd.ExecuteScalar().ToString();
                }

                con.Close();
            }

            string fileName = $"{user}_{biometricid}_{hand}_{fingerType}_{positionOfFingerprint}.tif";
            return fileName;
        }
        //save fingerprint in the folder
        private void SaveFingerprintToFolder(byte[] fingerprintImage, string fileName)
        {
            try
            {
                //local pc path
                //string folderPath = @"D:\DB_1";
                // server path
                string folderPath = @"C:\DB_1";
                //string folderPath = @"C: \Users\Administrator\Desktop\DB_1";
                string filePath = Path.Combine(folderPath, fileName);

                using (MemoryStream ms = new MemoryStream(fingerprintImage))
                {
                    using (Bitmap bitmap = new Bitmap(ms))
                    {
                        bitmap.Save(filePath, ImageFormat.Tiff);
                    }
                }

                MakeReport($"Fingerprint image saved to folder: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while saving fingerprint image to folder: " + ex.Message);
            }
        }

        private bool CheckIfRecordExists(SqlConnection con, fingureprintModel fingureprintModel)
        {
            using (SqlCommand cmd = new SqlCommand("CheckRecordExists", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BiomatricLogId", biometricid);
                cmd.Parameters.AddWithValue("@Hand", fingureprintModel.Hand);
                cmd.Parameters.AddWithValue("@FingerType", fingureprintModel.FingerType);
                cmd.Parameters.AddWithValue("@PositionOfFingerprint", fingureprintModel.PositionOfFingerprint);
                object result = cmd.ExecuteScalar();
                int count = (int)result;
                return count > 0;
            }
        }
        public Image ResizeImage(Image imgToResize, int width, int height)
        {
            Bitmap b = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage((Image)b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(imgToResize, 0, 0, width, height);
            }
            return (Image)b;
        }
        public Image ResizeimageII(Image imgToResize, int width, int height)
        {
            Bitmap b = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage((Image)b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(imgToResize, 0, 0, width, height);
            }
            return (Image)b;
        }
        private byte[] GetFingerPrintImage(int? hand, int? fingerType, int? positionOfFingerprint)
        {
            byte[] imageData = null;
            string connStr = "Data Source=13.204.16.75;Initial Catalog=imiMappingDb;User ID=infinitycare;Password=Vishal@p$M12;MultipleActiveResultSets=True;";
            string connectionString = connStr;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("ViewFingerPrintImageScan", con))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BiomatricLogId", biometricid);
                    command.Parameters.AddWithValue("@Hand", hand.HasValue ? (object)hand.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@FingerType", fingerType.HasValue ? (object)fingerType.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@PositionOfFingerprint", positionOfFingerprint.HasValue ? (object)positionOfFingerprint.Value : DBNull.Value);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                imageData = (byte[])reader["FingerprintImage"];
                            }
                            else
                            {
                                MakeReport("Fingerprint image not found.");
                            }
                        }
                        else
                        {
                            MakeReport("No fingerprint record found for the specified conditions.");
                        }
                    }
                }
            }
            return imageData;
        }
        private void SetImages(byte[] imageData)
        {
            using (MemoryStream ms = new MemoryStream(imageData))
            {
                Image fingerprintImage = Image.FromStream(ms);
                Image ResizeimageII = ResizeImage(fingerprintImage, largeImagewidth, largeImageHeight);
                Image ResizedImage = ResizeImage(fingerprintImage, largeimagewidth, largeimageHeight);
                picAllscan.Image = ResizedImage;
            }
        }

        private void picLthumbL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLthumbC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLthumbR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLindexL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLindexC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLindexR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLmiddleL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLmiddleC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLmiddleR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLringL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLringC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLringR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLlittleL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLlittleC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picLlittleR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 2;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRthumbL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRthumbC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRthumbR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 1;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRindexL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRindexC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRindexR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 2;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRmiddleL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRmiddleC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRmiddleR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 3;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRringL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRringC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRringR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 4;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRlittleL_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 2;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRlittleC_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 1;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
        private void picRlittleR_Click(object sender, EventArgs e)
        {
            fingureprintModel fingureprintModel = new fingureprintModel();
            fingureprintModel.Hand = 1;
            fingureprintModel.FingerType = 11;
            fingureprintModel.PositionOfFingerprint = 3;
            byte[] largeimage = GetFingerPrintImage(fingureprintModel.Hand, fingureprintModel.FingerType, fingureprintModel.PositionOfFingerprint);
            SetImages(largeimage);
        }
    }
    public static class Session
    {
        public static string elementID { get; set; }
        public static string BiometricID { get; set; }
        public static void Clear()
        {
            elementID = null;
            BiometricID = null;
        }
    }
}
