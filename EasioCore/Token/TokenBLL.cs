using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace EasioCore
{
    public class TokenBLL
    {
        public static string GenerateToken(string userId)
        {
            try
            {

                string TokenKey = "0";
                TokenEntity te = new TokenEntity();
                string token = Guid.NewGuid().ToString();
                string issuedOn = DateTime.Now.ToString("MM-dd-yyyy");
                string deleteDate = DateTime.Now.AddDays(-3).ToString("MM-dd-yyyy"); // Delete all Tokens Created Before Three Days

                // Create Expiry Date & Time For Newly Token Created
                DateTime expiredOn = DateTime.Now.AddSeconds(
         Convert.ToDouble(ConfigurationManager.AppSettings["AuthTokenExpiry"])); // from web.config , time in seconds

                SqlParameter[] param =
                    {
                 new SqlParameter("@TokenID",token),
                 new SqlParameter("@UserName",userId),
                 new SqlParameter("@IssuedOn",issuedOn),
                 new SqlParameter("@ExpiresOn",expiredOn),
                 new SqlParameter("@deleteDate",deleteDate),
                 new SqlParameter("@IsExpired","0"),
            };


                // Deletes Tokens Created before 3 days
                // Creates New Token for Current Successfull login
                string sql = "delete from tokens where  IssuedOn<=@deleteDate;" +
                    "insert into tokens (TokenID,UserName,IssuedOn,ExpiresOn,IsExpired) values (@TokenID,@UserName,@IssuedOn,@ExpiresOn,@IsExpired)";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);
                if (rt > 0)
                {
                    // var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(token);
                    // TokenKey =System.Convert.ToBase64String(plainTextBytes);

                    TokenKey =  token;
                }
                return TokenKey;
            }
            catch(Exception er)
            {
                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = " Token Creation  ";
                el.PageName = "Token BLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return "NA";
            }
        }

        public static bool ValidateTokenExpiry(string tokenId)
        {

            SqlParameter param = new SqlParameter("@TokenNo", tokenId);

            string sql = "select ExpiresOn from tokens where TokenID=@TokenNo";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql,param);

            var tokenExpTimeDate = ds.Tables[0].Rows[0][0];

          
            // IF TOKEN TIME IS STILL ACTIVE
            if(Convert.ToDateTime(tokenExpTimeDate)>DateTime.Now  )
            {
                return true;
            }
            else
            {
                return false;
            }
            //if (token != null && !(DateTime.Now > token.ExpiresOn))
            //{
            //    token.ExpiresOn = token.ExpiresOn.AddSeconds(
            //                                  Convert.ToDouble(ConfigurationManager.AppSettings["AuthTokenExpiry"]));
            //    _unitOfWork.TokenRepository.Update(token);
            //    _unitOfWork.Save();
            //    return true;
            //}
           
        }


    }
}