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
    public partial class Option : Form
    {
        public Option()
        {
            InitializeComponent();
        }

        private void btnAddStu_Click(object sender, EventArgs e)
        {
            Student stu = new Student();
            stu.ShowDialog();
        }

        private void btnAddLec_Click(object sender, EventArgs e)
        {
            Lecturer l = new Lecturer();
            l.ShowDialog();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            View v = new View();
            v.ShowDialog(); 
        }
    }
}
