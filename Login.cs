using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMIDesktopApp
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string biometricId = txtBiometricid.Text;

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["IMIDatabaseEntities1"].ConnectionString))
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

    }
}
