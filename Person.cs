using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace MyCollegeCA
{
    internal class Person : DAO
    {
        
        public void AddStudent(string fn, string sn, string ad, string dob, string age, string cy, string ge, string ph, string em, string co)
        {
            SqlCommand cmd = OpenCon().CreateCommand();
            cmd.CommandText = "uspStudent";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@fn", fn);
            cmd.Parameters.AddWithValue("@sn", sn);
            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@dob", dob);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@cy", cy);
            cmd.Parameters.AddWithValue("@ge", ge);
            cmd.Parameters.AddWithValue("@ph", ph);
            cmd.Parameters.AddWithValue("@em", em);
            cmd.Parameters.AddWithValue("@co", co);
            

            cmd.ExecuteNonQuery();
            CloseCon();
        }

        public void AddLecturer(string fn, string sn, string ad, string dob, string age, string cy, string ge, string ph, string em, string co, decimal hr, decimal pay, decimal sal)
        {
            SqlCommand cmd = OpenCon().CreateCommand();
            cmd.CommandText = "uspLecturer";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@fn", fn);
            cmd.Parameters.AddWithValue("@sn", sn);
            cmd.Parameters.AddWithValue("@ad", ad);
            cmd.Parameters.AddWithValue("@dob", dob);
            cmd.Parameters.AddWithValue("@age", age);
            cmd.Parameters.AddWithValue("@cy", cy);
            cmd.Parameters.AddWithValue("@ge", ge);
            cmd.Parameters.AddWithValue("@ph", ph);
            cmd.Parameters.AddWithValue("@em", em);
            cmd.Parameters.AddWithValue("@co", co);
            cmd.Parameters.AddWithValue("@hr", hr);
            cmd.Parameters.AddWithValue("@pay", pay);
            cmd.Parameters.AddWithValue("@sal", sal);


            cmd.ExecuteNonQuery();
            CloseCon();
        }

    }
}

