using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class LiveSessionBLL
    {
        public static string getLiveSession()
        {

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from HT");
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                //ht.HID = Int64.Parse(dr["HID"].ToString());
                //ht.Name = Encryption.Decrypt(dr["Name"].ToString(), Encryption.key);
                //ht.LiveSession = dr["LiveSession"].ToString();
                //ht.LiveYear = dr["LiveYear"].ToString();
                return  dr["FYear"].ToString();
                //ht.Address = Encryption.Decrypt(dr["Address"].ToString(), Encryption.key);
                //ht.PhoneNo = Encryption.Decrypt(dr["PhoneNo"].ToString(), Encryption.key);
                //ht.Email = Encryption.Decrypt(dr["Email"].ToString(), Encryption.key);

            }
            else
                {
                return DateTime.Now.Year.ToString();

            }
           

        }
    }
}