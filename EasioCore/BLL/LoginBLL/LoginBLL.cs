using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace EasioCore
{
    public class LoginBLL
    {
        public static Response LoginToGetAccess(User ULL)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid UserID / Password or Account is disabled!" };
            try
            {
                string SecurityKey = ConfigurationManager.AppSettings["APIKey"].ToString();
                User Us = new User();

                if(ULL.Token!= SecurityKey)
                    {
                    rp.Message = "Invalid Token/Security Key!";
                    return rp;
                    }

                SqlParameter[] ussp =
                {
                new SqlParameter("@UserName",Encryption.Encrypt(ULL.UserName,Encryption.key)),
                new SqlParameter("@PW",Encryption.Encrypt(ULL.UserPassword,Encryption.key)),




            };
                int cout = 0;
                string qr = "select * from Users where UserName=@UserName AND UserPassword=@PW and Activation='True'";

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    Us.UserID = Int64.Parse(dr["UserID"].ToString());
                    Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                    Us.UserPassword = Encryption.Decrypt(dr["UserPassword"].ToString(), Encryption.key);
                    Us.UserFullName = dr["UserFullName"].ToString();
                    Us.UserLogoPath = dr["UserLogoPath"].ToString();
                    Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                    // Us.UserPhoto= dr["UserFullName"].ToString();
                    Us.UserRemarks = dr["UserFullName"].ToString();
                    Us.UserTypeID = dr["UserTypeID"].ToString();
                    Us.UserAddress = dr["UserAddress"].ToString();
                    Us.UserEmail = dr["UserEmail"].ToString();
                    Us.Current_Session = dr["Current_Session"].ToString();
                    Us.Activation = true;// Convert.ToBoolean(dr["Activation"].ToString());

                    Us.LabIDFK = dr["LabIDFK"].ToString(); // Used For Ward No for Ward Officer
                    Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                    //  Get MasterPageIDs &PageIDs of the User Assigned

                    UserAccess UA = userBLL.getUserAccessData(dr["UserID"].ToString());
                    Us.MasterIDs = UA.MasterIDs;
                    Us.PageIDs = UA.PageIDs;

                    #region API Token CREATION
                    // Get Token ID
                    Us.Token = TokenBLL.GenerateToken(ULL.UserName);
                  
                    cout++;
                    #endregion
                }

                if (cout > 0)
                {
                    // Incase Token ID not created
                    if(string.IsNullOrEmpty(Us.Token) || Us.Token=="NA")
                    {
                        rp.Message = "Token ID not created";
                        rp.ResponseData = Us;
                        return rp;
                    }

                    rp.Status = 1;
                    rp.Message = "Ok";

                    string TokenData = Us.UserName + ":" + Us.UserPassword + ":" + Us.UserTypeID + ":" + Us.Token;

                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(TokenData);
                    Us.Token = System.Convert.ToBase64String(plainTextBytes);
                    Us.UserPassword = ""; // Remove Password

                    rp.ResponseData = Us;
                }

                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = "API : " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = " LoginToGetAccess  ";
                el.PageName = "Login BLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }
    }
}