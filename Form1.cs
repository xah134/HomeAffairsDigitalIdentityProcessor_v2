using System;
using System.Windows.Forms;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidateID_Click(object sender, EventArgs e)
        {
            CitizenProfile profile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizenship.Text);
            lblValidationResult.Text = profile.ValidateID();
        }

        private void btnGenerateProfile_Click(object sender, EventArgs e)
        {
            CitizenProfile profile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizenship.Text);
            string validation = profile.ValidateID();
            txtSummary.Text = $"==== DIGITAL CITIZEN SUMMARY ====\r\n" +
                             $"Name: {profile.FullName}\r\n" +
                             $"ID Number: {profile.IDNumber}\r\n" +
                             $"Age: {profile.Age}\r\n" +
                             $"Citizenship: {profile.CitizenshipStatus}\r\n" +
                             $"Validation: {validation}\r\n" +
                             $"Processed at: Home Affairs Digital Desk\r\n" +
                             $"Timestamp: {DateTime.Now:yyyy/MM/dd HH:mm:ss}";
        }
    }
}
