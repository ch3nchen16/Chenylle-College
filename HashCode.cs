using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace MyCollegeCA
{
    class HashCode
    {
        //create a method
        public string Passhash(string data)//has to take in a parameter
        {
            SHA1 sha = SHA1.Create();
            byte[] hashdata = sha.ComputeHash(Encoding.Default.GetBytes(data));

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hashdata.Length; i++)
            {
                sb.Append(hashdata[i].ToString()); //to string because it is treating it as an object
            }
            return sb.ToString();

        }


    }
}
