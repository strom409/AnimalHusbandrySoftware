using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class getUTCBLL
    {
        public static Response getUTCDateddMMyyyy()
        {
          
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "UTC Date not found" };
            try
            {
                rp.ResponseData = DateTime.Now.ToString("dd-MM-yyyy");

                string sql = "dECLARE @UTCTime As DATETIME;SET @UTCTime = GETUTCDATE(); SELECT DATEADD(MI, 330, @UTCTime) AS dat";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql);

                if(!string.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData =Convert.ToDateTime( ds.Tables[0].Rows[0][0].ToString()).ToString("dd-MM-yyyy");
                   // rp.ResponseData =Convert.ToDateTime( ds.Tables[0].Rows[0][0].ToString()).ToString("MM-dd-yyyy");
                   // rp.ResponseData =Convert.ToDateTime( ds.Tables[0].Rows[0][0].ToString()).ToString("h:mm tt");
                }
                else
                {
                    rp.ResponseData = DateTime.Now.ToString("dd-MM-yyyy");
                   // rp.ResponseData = DateTime.Now.ToString("MM-dd-yyyy");
                    //rp.ResponseData = DateTime.Now.ToString("h:mm tt");
                }

                return rp;
            }
            catch (Exception er)
            {

                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                return rp;
            }
        }
    }
}