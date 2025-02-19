using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class HTBLL
    {

        public static HT getHT()
        {
            HT ht = new HT();
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,"select * from HT");
            if(ds.Tables[0].Rows.Count>0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                ht.HID = Int64.Parse(dr["HID"].ToString());
                ht.Name =  Encryption.Decrypt( dr["Name"].ToString(),Encryption.key);
                ht.LiveSession= dr["LiveSession"].ToString();
                ht.LiveYear= dr["LiveYear"].ToString();
                ht.FYear= dr["FYear"].ToString();
                ht.Address= Encryption.Decrypt(dr["Address"].ToString(),Encryption.key);
                ht.PhoneNo= Encryption.Decrypt(dr["PhoneNo"].ToString(), Encryption.key);
                ht.Email = Encryption.Decrypt(dr["Email"].ToString(), Encryption.key);

            }
            return ht;

        }

        public static string updateHT(HT ht)
        {
            SqlParameter[] para = { 
            
                new SqlParameter("@HID",ht.HID),
                new SqlParameter("@Name",Encryption.Encrypt( ht.Name,Encryption.key)),
                new SqlParameter("@Address",Encryption.Encrypt( ht.Address,Encryption.key)),
                new SqlParameter("@PhoneNo",Encryption.Encrypt( ht.PhoneNo,Encryption.key)),
                new SqlParameter("@Email",Encryption.Encrypt( ht.Email,Encryption.key)),
                new SqlParameter("@Website",Encryption.Encrypt( ht.Website,Encryption.key)),
                new SqlParameter("@FYear",ht.FYear),
                new SqlParameter("@DFrom",String.IsNullOrEmpty( ht.DFrom.ToString())?DateTime.Now.Date:ht.DFrom),
                new SqlParameter("@DTo",String.IsNullOrEmpty( ht.DTo.ToString())?DateTime.Now.Date:ht.DTo),
                new SqlParameter("@UserName",ht.UserName),
                //new SqlParameter("@web",Encryption.Encrypt( ht.web,Encryption.key)),
                //new SqlParameter("@web2",Encryption.Encrypt( ht.web2,Encryption.key)),
                new SqlParameter("@LiveSession",ht.LiveSession),
                new SqlParameter("@LiveYear",ht.LiveYear)
               

            };
            try {
                string qry = "update HT set Name=@Name,Address=@Address,PhoneNo=@PhoneNo,Email=@Email,FYear=@FYear,LiveSession=@LiveSession,LiveYear=@LiveYear where HID=@HID";

                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,qry,para);
                if(rt>0)
                {
                    return "Updated Successfully";
                }
                else
                {
                    return "Failed!";
                }
            }
            catch(Exception ex) 
            {
                return "Error: "+ ex.ToString();

            }

            return "";
        }

        public static string FYearOfCurrentDate(DateTime date)
        {
            string FYear = "NA";
          
            try
            {
                if(date.Month >= 4)
                {
                    string NextYear = (date.Year + 1).ToString();
                     NextYear = NextYear.Substring(2, 2);

                    FYear = date.Year.ToString() + "-" + NextYear;
                }
                else
                {
                    string PreYear = (date.Year -1).ToString();
                   string CurrentYear = date.Year.ToString().Substring(2, 2);

                    FYear = PreYear+ "-" + CurrentYear;
                }
               
               return FYear;
            }
            catch (Exception ex)
            {
                return ex.ToString();

            }

          
        }
    }

  
}