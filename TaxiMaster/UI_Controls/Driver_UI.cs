using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaxiMaster.UI_Controls
{
    public partial class Driver_UI : UserControl
    {
        public Driver_UI()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Driver_UI_Load(object sender, EventArgs e)
        {

        }

        public void In_Dat_UI(Models.Driver driver)
        {
            label_FIO.Text = driver.FIO;
            label_DOB.Text = driver.DOB.Date.ToString("dd.MM.yyyy");
            label_VUaD.Text = $"{driver.LicenseNum} / {driver.LicenseED.Date.ToString("dd.MM.yyyy")}";
            label_Adress.Text = driver.Adress;
            label_Tel.Text = driver.PhoneNum;
            label_email.Text = driver.Email;
            label_percent.Text = $"{driver.Percent.ToString()}%";
        }
    }
}
