using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyCollegeCA
{
    public partial class View : Form
    {
        public View()
        {
            InitializeComponent();
        }

        DAO dao = new DAO();
        SqlDataAdapter da;
        DataTable dt;

        private void View_Load(object sender, EventArgs e)
        {
            //all combo boxes being used
            cboGen.DataSource = Enum.GetValues(typeof(Gen));
            cboOpt.DataSource = Enum.GetValues(typeof(Opt));
            cboOptAge.DataSource = Enum.GetValues(typeof(Opt));
            cboOptCourse.DataSource = Enum.GetValues(typeof(Opt));
            cboCourse.DataSource = Enum.GetValues(typeof(Courses));





        }

        private void btnStu_Click(object sender, EventArgs e)
        {
            //button to show all students
            da = new SqlDataAdapter();
            dt = new DataTable();

            string select = "SELECT * FROM Student";
            SqlCommand cmd = new SqlCommand(select, dao.OpenCon());

            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;
            dao.CloseCon();
        }

        private void btnLec_Click(object sender, EventArgs e)
        {
            //button to show all lecturers
            da = new SqlDataAdapter();
            dt = new DataTable();

            string select = "SELECT * FROM Lecturer";
            SqlCommand cmd = new SqlCommand(select, dao.OpenCon());

            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;
            dao.CloseCon();
        }

        private void btnSel_Click(object sender, EventArgs e)
        { 

            //button to select gender for students and lecturers
            da = new SqlDataAdapter();
            dt = new DataTable();

            string ge = cboGen.SelectedItem.ToString();
            string op = cboOpt.SelectedItem.ToString();

            string genStudent = "SELECT * FROM Student WHERE Gender = @gen";
            string genLecturer = "SELECT * FROM Lecturer WHERE Gender = @gen";

            SqlCommand cmd;

            if (op == "Student")
            {
                cmd = new SqlCommand(genStudent, dao.OpenCon());
            }
            else if (op == "Lecturer")
            {
                cmd = new SqlCommand(genLecturer, dao.OpenCon());
            }
            else
            {
                return;
            }

            cmd.Parameters.AddWithValue("gen", ge);

            // Execute the command
            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;

            dao.CloseCon();




        }
        
        private void btnSelAge_Click(object sender, EventArgs e)
        {
            //button to select Age for students and lecturers
            //shows the students or lecturers over the age of the number you put in
            da = new SqlDataAdapter();
            dt = new DataTable();

            //here you put in the age 
            int age = int.Parse(txtAge.Text);
            string ageStudent = "SELECT * FROM Student WHERE Age > @age";
            string ageLecturer = "SELECT * FROM Lecturer WHERE Age > @age";
            string ge = cboGen.SelectedItem.ToString();
            string op = cboOptAge.SelectedItem.ToString();


            SqlCommand cmd;

            if (op == "Student")
            {
                cmd = new SqlCommand(ageStudent, dao.OpenCon());
            }
            else if (op == "Lecturer")
            {
                cmd = new SqlCommand(ageLecturer, dao.OpenCon());
            }
            else
            {
                return;
            }

            cmd.Parameters.AddWithValue("age", age);

            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;
            dao.CloseCon();
        }

        private void btnSelCourse_Click(object sender, EventArgs e)
        {
            //button for the course for the lecturers and students
            da = new SqlDataAdapter();
            dt = new DataTable();

            string co = cboCourse.SelectedItem.ToString();
            string op = cboOptCourse.SelectedItem.ToString();

            string coStudent = "SELECT * FROM Student WHERE Course = @co";
            string coLecturer = "SELECT * FROM Lecturer WHERE Course = @co";

            SqlCommand cmd;

            if (op == "Student")
            {
                cmd = new SqlCommand(coStudent, dao.OpenCon());
            }
            else if (op == "Lecturer")
            {
                cmd = new SqlCommand(coLecturer, dao.OpenCon());
            }
            else
            {
                return;
            }

            cmd.Parameters.AddWithValue("co", co);

            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;

            dao.CloseCon();

        }

        private void btnSelSal_Click(object sender, EventArgs e)
        {
            //button for the salary of lecturers over the amount that you input 

            da = new SqlDataAdapter();
            dt = new DataTable();

            //here you input the salary amount and it displays the lecturers that 
            //have a salary greater than the input
            decimal sal = decimal.Parse(txtSal.Text);
            string select = "Select * from Lecturer where Salary > @sal";
            SqlCommand cmd = new SqlCommand(select, dao.OpenCon());
            cmd.Parameters.AddWithValue("@sal", sal);

            da.SelectCommand = cmd;
            da.Fill(dt);
            dgv.DataSource = dt;
            dao.CloseCon();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
