using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyCollegeCA
{
    public partial class Lecturer : Form
    {
        public Lecturer()
        {
            InitializeComponent();
        }

        private void grpAddLec_Enter(object sender, EventArgs e)
        {

        }

        private void Lecturer_Load(object sender, EventArgs e)
        {
            cboCy.DataSource = Enum.GetValues(typeof(Counties));
            cboCourse.DataSource = Enum.GetValues(typeof(Courses));
        }

        Person p = new Person();

        private void btnAddLec_Click(object sender, EventArgs e)
        {

            string fn = txtFn.Text;
            string sn = txtSn.Text;
            string ad = txtAd.Text;
            string dob = dtpDob.Text;
            string age = txtAge.Text;
            string cy = cboCy.SelectedItem.ToString();
            string ge = "Male";
            if (rdoFemale.Checked)
            {
                ge = "Female";
            }
            string ph = txtPh.Text;
            string em = txtEm.Text;
            string co = cboCourse.SelectedItem.ToString();
            decimal hr = decimal.Parse(txtHr.Text);
            decimal pay = decimal.Parse(txtPay.Text);
            decimal sal;

            sal = hr * pay;

            lblSalary.Text = "€" + sal;
            p.AddLecturer(fn, sn, ad, dob, age, cy, ge, ph, em, co, hr, pay, sal);

            MessageBox.Show("Data Added");

            txtFn.Clear();
            txtSn.Clear();
            txtAd.Clear();
            txtAge.Clear();
            txtEm.Clear();
            txtPh.Clear();
            txtPay.Clear();
            txtHr.Clear();
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
