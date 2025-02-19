using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class userBLL
    {


        #region Login Method

        // Login Access to Software 
        public static User getLoginAccess(User ULL)
        {


            User Us = new User();
           
            SqlParameter[] ussp =
            {
                new SqlParameter("@UserName",Encryption.Encrypt(ULL.UserName,Encryption.key)),
                new SqlParameter("@PW",Encryption.Encrypt(ULL.UserPassword,Encryption.key)),




            };

            string qr = "select * from Users where UserName=@UserName AND UserPassword=@PW";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, ussp);

            if(ds.Tables[0].Rows.Count>0)
                {
                DataRow dr = ds.Tables[0].Rows[0];
                Us.UserID = Int64.Parse(dr["UserID"].ToString());
                Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                Us.UserFullName = dr["UserFullName"].ToString();
                Us.UserLogoPath = dr["UserLogoPath"].ToString();
                Us.UserPhoneNo = dr["UserFullName"].ToString();
               // Us.UserPhoto= dr["UserFullName"].ToString();
                Us.UserRemarks = dr["UserFullName"].ToString();
                Us.UserTypeID = dr["UserTypeID"].ToString();
                Us.UserAddress = dr["UserAddress"].ToString();
                Us.UserEmail = dr["UserEmail"].ToString();
                Us.Current_Session = dr["Current_Session"].ToString();
                Us.Activation = true;// Convert.ToBoolean(dr["Activation"].ToString());
             
                Us.LabIDFK = dr["LabIDFK"].ToString();
                Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
              //  Get MasterPageIDs &PageIDs of the User Assigned
               
                UserAccess UA = userBLL.getUserAccessData(dr["UserID"].ToString());
                Us.MasterIDs = UA.MasterIDs;
                Us.PageIDs = UA.PageIDs;

            }
            //else
            //{
            //    Us.UserID = 0;
            //}

            return Us;

        }
        #endregion
        public static UserAccess getUserAccessData(string UID)
        {
            UserAccess ua = new UserAccess();
            SqlParameter p = new SqlParameter("@UID",UID);
            string sql = "select * from UserAccess where UIDFK=@UID";
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql,p);
            if(ds.Tables[0].Rows.Count>0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                ua.MasterIDs = Encryption.Decrypt(dr["MasterIDs"].ToString(),Encryption.key);
                ua.PageIDs = Encryption.Decrypt(dr["PageIDs"].ToString(), Encryption.key);
                ua.UserName = dr["UserName"].ToString();
                ua.ID= dr["ID"].ToString();
            }
            else
            {
                ua.MasterIDs = "0";
                ua.PageIDs = "0";
                ua.ID = "0";
            }

            return ua;

        }
        public static User getUserOnUN(string UN)
        {


            User Us = new User();

            SqlParameter[] ussp =
            {
                new SqlParameter("@UserName",Encryption.Encrypt(UN,Encryption.key)),
               




            };

            string qr = "select * from Users where UserName=@UserName";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, ussp);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                Us.UserID = Int64.Parse(dr["UserID"].ToString());
                Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                Us.UserFullName = dr["UserFullName"].ToString();
                Us.UserLogoPath = dr["UserLogoPath"].ToString();
                Us.UserPhoneNo = dr["UserFullName"].ToString();
                // Us.UserPhoto= dr["UserFullName"].ToString();
                Us.UserRemarks = dr["UserFullName"].ToString();
                Us.UserTypeID = dr["UserTypeID"].ToString();
                Us.UserAddress = dr["UserAddress"].ToString();
                Us.UserEmail = dr["UserEmail"].ToString();
                Us.Current_Session = dr["Current_Session"].ToString();
                Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());
                Us.Control1Id = dr["Control1Id"].ToString();
                Us.ControlId = dr["ControlId"].ToString();
                Us.Dashboard = dr["Dashboard"].ToString();


            }
            //else
            //{
            //    Us.UserID = 0;
            //}

            return Us;

        }

        // Add New User

        public static Response addNewUSer(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };

            try
            {
                SqlParameter[] AdUPARA =
          {
                new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName.ToLower(),Encryption.key)),
                new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),
                new SqlParameter ("@Activation","True"),

                new SqlParameter ("@Current_Session",AdU.Current_Session),

                new SqlParameter ("@UserAddress",AdU.UserAddress),
                new SqlParameter ("@UserEmail",AdU.UserEmail),
                new SqlParameter ("@UserFullName",AdU.UserFullName),
                new SqlParameter ("@UserLogoPath",AdU.UserLogoPath),
                //new SqlParameter ("@UserName",AdU.UserName),
                //new SqlParameter ("@UserPassword",AdU.UserPassword),
                new SqlParameter ("@UserPhoneNo",AdU.UserPhoneNo),
                new SqlParameter ("@UserRemarks",AdU.UserRemarks),
                new SqlParameter ("@UserTypeID",AdU.UserTypeID),
                new SqlParameter ("@LabIDFK",AdU.LabIDFK),
                new SqlParameter ("@DoctorIDFK",AdU.DoctorIDFK)


            };
                string qr = "select count(UserID) as val from Users where UserName=@UserName";

                string qrInsert = "insert into Users (UserName,UserPassword,Activation,Current_Session,UserAddress,UserEmail,UserFullName,UserLogoPath,UserPhoneNo,UserRemarks,UserTypeID,LabIDFK,DoctorIDFK) values (@UserName,@PW,@Activation,@Current_Session,@UserAddress,@UserEmail,@UserFullName,@UserLogoPath,@UserPhoneNo,@UserRemarks,@UserTypeID,@LabIDFK,@DoctorIDFK)";

               int dup =(int) SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);
               
                if (dup == 0)
                {
                    int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (rt > 0)
                    {
                        rp.Message = "User added successfully";
                        rp.Status = 1;
                    }
                    else
                    {

                        rp.Message = "User not added!";
                        
                    }

                }
                else
                {
                    rp.Message = "User name already exists!";
                }

                return rp;
            }

            catch(Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Add New User ";
                el.PageName = "User BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }


            


            
        }

        public static Response GetUserTypes()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try 
            {
                List<UserTypes> ut = new List<UserTypes>();

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text, "select * from UserTypes where UserType!='NA' and UTID!=12"); // 12 is reserved for Inventory Part
                foreach(DataRow dr in ds.Tables[0].Rows)
                {
                    ut.Add(new UserTypes()
                    {
                        UTID=dr["UTID"].ToString(),
                        UserType = dr["UserType"].ToString()

                    }
                        
                        );
                }

                if(ut.Count>0)
                {
                    rp.Status = 1;
                    rp.ResponseData = ut;
                    rp.Message = "Data Found";
                }
                                        
                return rp;
            }
            catch(Exception er)
            {
                rp.Status = -1;
                rp.IsSuccess = false;
                rp.Message = "Error: "+ er.ToString();
                return rp;
            }
        }

        #region Update Users
        public static Response updateUserProfile(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "User profile not updated!" };
            try {


                SqlParameter[] AdUPARA =
             {
                new SqlParameter("@UserID",AdU.UserID),
               // new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName,Encryption.key)),
               // new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),
                //new SqlParameter ("@Activation",AdU.Activation),
                //new SqlParameter ("@Control1Id",AdU.Control1Id),
                //new SqlParameter ("@ControlId",AdU.ControlId),
                //new SqlParameter ("@Current_Session",AdU.Current_Session),
                //new SqlParameter ("@Dashboard",AdU.Dashboard),
                new SqlParameter ("@UserAddress",AdU.UserAddress),
                new SqlParameter ("@UserEmail",AdU.UserEmail),
                new SqlParameter ("@UserFullName",AdU.UserFullName),
                new SqlParameter ("@UserLogoPath",AdU.UserLogoPath),
                //new SqlParameter ("@UserName",AdU.UserName),
                //new SqlParameter ("@UserPassword",AdU.UserPassword),
                new SqlParameter ("@UserPhoneNo",AdU.UserPhoneNo),
                new SqlParameter ("@UserRemarks",AdU.UserRemarks),
                new SqlParameter ("@UserTypeID",AdU.UserTypeID),
                new SqlParameter ("@LabIDFK",AdU.LabIDFK),
                new SqlParameter ("@DoctorIDFK",AdU.DoctorIDFK)


            };
                

                string qrInsert = "update Users  set UserAddress=@UserAddress,UserEmail=@UserEmail,UserFullName=@UserFullName,UserPhoneNo=@UserPhoneNo where UserID=@UserID";

              
                    int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (rt > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "User account updated successfully";
                    }
                    else
                    {

                        rp.Message = "User account not updated!";
                    }

               
                return rp;

            }
            catch(Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "User Update Profile ";
                el.PageName = "UserBLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }
           



        }
        public static Response updateUserActivationToDeActivate(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "User profile not updated!" };
            try
            {
                if (string.IsNullOrEmpty(AdU.Activation.ToString()) || string.IsNullOrEmpty(AdU.Activation.ToString()))
                {
                    rp.Message = "Params missing!";
                    return rp;
                }

                SqlParameter[] AdUPARA =
             {
                new SqlParameter("@UserID",AdU.UserID),
               // new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName,Encryption.key)),
               // new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),
                //new SqlParameter ("@Activation",AdU.Activation),
                //new SqlParameter ("@Control1Id",AdU.Control1Id),
                //new SqlParameter ("@ControlId",AdU.ControlId),
                //new SqlParameter ("@Current_Session",AdU.Current_Session),
                //new SqlParameter ("@Dashboard",AdU.Dashboard),
                new SqlParameter ("@UserAddress",AdU.UserAddress),
                new SqlParameter ("@UserEmail",AdU.UserEmail),
                new SqlParameter ("@UserFullName",AdU.UserFullName),
                new SqlParameter ("@UserLogoPath",AdU.UserLogoPath),
                //new SqlParameter ("@UserName",AdU.UserName),
                //new SqlParameter ("@UserPassword",AdU.UserPassword),
                new SqlParameter ("@UserPhoneNo",AdU.UserPhoneNo),
                new SqlParameter ("@UserRemarks",AdU.UserRemarks),
                new SqlParameter ("@UserTypeID",AdU.UserTypeID),
                new SqlParameter ("@LabIDFK",AdU.LabIDFK),
                new SqlParameter ("@DoctorIDFK",AdU.DoctorIDFK)


            };


                string qrInsert = "update Users  set Activation='false' where UserID=@UserID";


                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "User account updated successfully";
                }
                else
                {

                    rp.Message = "User account not updated!";
                }


                return rp;

            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "User Update Profile DeActivate";
                el.PageName = "UserBLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }




        }
        public static Response updateUserActivationToActivate(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "User profile not updated!" };
            try
            {
                if(string.IsNullOrEmpty(AdU.UserID.ToString()) || string.IsNullOrEmpty(AdU.Activation.ToString()))
                {
                    rp.Message = "Params missing!";
                    return rp;
                }

                SqlParameter[] AdUPARA =
             {
                new SqlParameter("@UserID",SqlDbType.BigInt ) { Value=AdU.UserID},
               // new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName,Encryption.key)),
               // new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),
                //new SqlParameter ("@Activation",AdU.Activation),
                //new SqlParameter ("@Control1Id",AdU.Control1Id),
                //new SqlParameter ("@ControlId",AdU.ControlId),
                //new SqlParameter ("@Current_Session",AdU.Current_Session),
                //new SqlParameter ("@Dashboard",AdU.Dashboard),
                new SqlParameter ("@UserAddress",SqlDbType.NVarChar,50) { Value=AdU.UserAddress},
                new SqlParameter ("@UserEmail",AdU.UserEmail),
                new SqlParameter ("@UserFullName",AdU.UserFullName),
                new SqlParameter ("@UserLogoPath",AdU.UserLogoPath),
                //new SqlParameter ("@UserName",AdU.UserName),
                //new SqlParameter ("@UserPassword",AdU.UserPassword),
                new SqlParameter ("@UserPhoneNo",AdU.UserPhoneNo),
                new SqlParameter ("@UserRemarks",AdU.UserRemarks),
                new SqlParameter ("@UserTypeID",AdU.UserTypeID),
                new SqlParameter ("@LabIDFK",AdU.LabIDFK),
                new SqlParameter ("@DoctorIDFK",AdU.DoctorIDFK)


            };


                string qrInsert = "update Users  set Activation='True' where UserID=@UserID";


                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "User account updated successfully";
                }
                else
                {

                    rp.Message = "User account not updated!";
                }


                return rp;

            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "User Update Profile Activate";
                el.PageName = "UserBLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }




        }
        public static Response ReSetUsersPassword(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "User profile not updated!" };
            try
            {
                if (string.IsNullOrEmpty(AdU.UserID.ToString()) || string.IsNullOrEmpty(AdU.UserPassword.ToString()) || string.IsNullOrEmpty(AdU.UserName.ToString()))
                {
                    rp.Message = "Params missing!";
                    return rp;
                }

                SqlParameter[] AdUPARA =
             {
                new SqlParameter("@UserID",AdU.UserID),
                new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName,Encryption.key)),
                new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),
                //new SqlParameter ("@Activation",AdU.Activation),
                //new SqlParameter ("@Control1Id",AdU.Control1Id),
           


            };


                string qrInsert = "update Users  set UserPassword=@PW where UserID=@UserID and UserName=@UserName";


                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "User account updated successfully";
                }
                else
                {

                    rp.Message = "User account not updated!";
                }


                return rp;

            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "User Update Profile Activate";
                el.PageName = "UserBLL ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }




        }
        public static Response ChnageUserPassword(User AdU)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {


                if(string.IsNullOrEmpty(AdU.UserName) || string.IsNullOrEmpty(AdU.OldPassword) || string.IsNullOrEmpty(AdU.OldPassword))
                {
                    rp.Message = "Null Params!";
                    return rp;
                }

                SqlParameter[] AdUPARA =
             {

                new SqlParameter("@UserName",Encryption.Encrypt(AdU.UserName,Encryption.key)),
                new SqlParameter("@OldPW",Encryption.Encrypt(AdU.OldPassword,Encryption.key)),
                new SqlParameter("@PW",Encryption.Encrypt(AdU.UserPassword,Encryption.key)),

            };
                int log = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, "select count(UserID) from Users where UserName=@UserName and UserPassword=@OldPW", AdUPARA);


                if (log == 0)// Invalid Old PW
                {
                    rp.Message = "Old Password is invalid!";
                    return rp;
                }

                string qrInsert = "update Users  set UserPassword=@PW where UserName=@UserName";


                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "Password changed successfully";
                }
                else
                {

                    rp.Message = "Password not changed!";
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
        #endregion


        

        #region Get All Users Methods
        public static Response AllUsers()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {
                

                List<User> UList = new List<User>();
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID  where  UserTypeID!=12 order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }
              

                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if(UList.Count>0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        public static Response AllUsersOnUserType(string UserType)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {


                List<User> UList = new List<User>();
                SqlParameter param = new SqlParameter("@UserTypeID", UserType);
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where Users.UserTypeID=@UserTypeID and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr,param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        public static Response AllUsersOnWardNo(string WardNo) // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {


                List<User> UList = new List<User>();
                SqlParameter param = new SqlParameter("@WardNo", WardNo);
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where Users.LabIDFK=@WardNo and UserTypeID=7 and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        // This Method Used For Officer to Get Tax Staff List And CRO Users For Particular Ward
        public static Response AllUsersOnWardNoAndUserType(string WardNoUserType) // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {
                string[] values = WardNoUserType.Split(',');
                if(values.Length!=2)
                {
                    rp.Message = "Invalid Params!";
                    return rp;
                }

                List<User> UList = new List<User>();
                SqlParameter[] param = 
                    {
                          new SqlParameter("@WardNo", values[0]),
                          new SqlParameter("@UserTypeID", "11"),// User TypeID
                
                    };

                // Get All Tax Staff On Ward No. and All AROs For Ward Officer
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where Users.LabIDFK=@WardNo and Users.UserTypeID in (3,11) or Users.UserTypeID=3  and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        // This Method Used For ARO to Get Ward Office on Ward No. List And CRO Users 
        public static Response AllUsersOnWardNoAndUserTypeForARO(string WardNo) // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {
              

                List<User> UList = new List<User>();
                SqlParameter[] param =
                    {
                          new SqlParameter("@WardNo", WardNo)
                     
                
                    };
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where Users.LabIDFK=@WardNo and Users.UserTypeID in (2,7) or UserTypeID=2  and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        if (Convert.ToBoolean(dr["Activation"].ToString()) == true)
                        {


                            Us.UserID = Int64.Parse(dr["UserID"].ToString());
                            Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                            Us.UserFullName = dr["UserFullName"].ToString();
                            Us.UserLogoPath = dr["UserLogoPath"].ToString();
                            Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                            // Us.UserPhoto= dr["UserFullName"].ToString();
                            Us.UserRemarks = dr["UserFullName"].ToString();
                            Us.UserTypeID = dr["UserTypeID"].ToString();
                            Us.UserTypeName = dr["UserType"].ToString();
                            Us.UserAddress = dr["UserAddress"].ToString();
                            Us.UserEmail = dr["UserEmail"].ToString();
                            Us.Current_Session = dr["Current_Session"].ToString();
                            Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                            Us.LabIDFK = dr["LabIDFK"].ToString();
                            Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                            //  Get MasterPageIDs &PageIDs of the User Assigned

                            UList.Add(Us);
                        }
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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


       // This method is used by Tax Staff
        public static Response AllUsersOnWardNoForWardOfficersOnlyForParticularWard(string WardNo) // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {
                

                List<User> UList = new List<User>();
                SqlParameter[] param =
                    {
                          new SqlParameter("@WardNo", WardNo),
                          new SqlParameter("@UserTypeID", "7"),// Ward Officers Type
                
                    };
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where Users.LabIDFK=@WardNo and Users.UserTypeID=@UserTypeID and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        public static Response AllAROUsers() // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {


                List<User> UList = new List<User>();
              
                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where  Users.UserTypeID in (3)   and Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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

        public static Response AllUsersANPW(string key) // NOTE LabIDFK is Used For Ward No.
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };


            try
            {
                if(key!="sjhdgcuw378090923980kDDhsvvc")
                {
                    rp.Message ="Invalid Key!";
                    return rp;
                }
                List<User> UList = new List<User>();

                string qr = "select * from Users left join UserTypes on Users.UserTypeID=UserTypes.UTID where  Activation='True' order by UserTypeID,UserFullName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        User Us = new User();
                        Us.UserID = Int64.Parse(dr["UserID"].ToString());
                        Us.UserName = Encryption.Decrypt(dr["UserName"].ToString(), Encryption.key);
                        Us.UserPassword = Encryption.Decrypt(dr["UserPassword"].ToString(), Encryption.key);
                        Us.UserFullName = dr["UserFullName"].ToString();
                        Us.UserLogoPath = dr["UserLogoPath"].ToString();
                        Us.UserPhoneNo = dr["UserPhoneNo"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.UserRemarks = dr["UserFullName"].ToString();
                        Us.UserTypeID = dr["UserTypeID"].ToString();
                        Us.UserTypeName = dr["UserType"].ToString();
                        Us.UserAddress = dr["UserAddress"].ToString();
                        Us.UserEmail = dr["UserEmail"].ToString();
                        Us.Current_Session = dr["Current_Session"].ToString();
                        Us.Activation = Convert.ToBoolean(dr["Activation"].ToString());

                        Us.LabIDFK = dr["LabIDFK"].ToString();
                        Us.DoctorIDFK = dr["DoctorIDFK"].ToString();
                        //  Get MasterPageIDs &PageIDs of the User Assigned

                        UList.Add(Us);
                    }


                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (UList.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = UList;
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
        #endregion

        #region UserAccess
        public static string addToUserAccess(UserAccess AdU)
        {

            try
            {

                SqlParameter[] AdUPARA =
              {
                //new SqlParameter("@ID",AdU.ID)),
                new SqlParameter("@UIDFK",AdU.UIDFK),
                new SqlParameter ("@UserName",AdU.UserName),
                new SqlParameter ("@MasterIDs",Encryption.Encrypt( AdU.MasterIDs,Encryption.key)),
                new SqlParameter ("@PageIDs",Encryption.Encrypt( AdU.PageIDs,Encryption.key)),



            };
                string qr = "select count(*) as Val from UserAccess where UIDFK=@UIDFK";

                string qrInsert = "insert into UserAccess (UIDFK,UserName,MasterIDs,PageIDs) values (@UIDFK,@UserName,@MasterIDs,@PageIDs)";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (rt > 0)
                    {
                        return "1|Record Added Successfully|NA";
                    }
                    else
                    {

                        return "0";
                    }

                }
                else
                {
                    return "-1";
                }



            }
            catch (Exception ex) { return ex.ToString(); }
        }
        public static string updateUserAccess(UserAccess AdU)
        {

            try
            {

                SqlParameter[] AdUPARA =
              {
                new SqlParameter("@ID",AdU.ID),
                new SqlParameter("@UIDFK",AdU.UIDFK),
                new SqlParameter ("@UserName",AdU.UserName),
                new SqlParameter ("@MasterIDs",Encryption.Encrypt( AdU.MasterIDs,Encryption.key)),
                new SqlParameter ("@PageIDs",Encryption.Encrypt( AdU.PageIDs,Encryption.key)),



            };


                string qrInsert = "update  UserAccess set MasterIDs=@MasterIDs,PageIDs=@PageIDs where UIDFK=@UIDFK";

                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    return "1";
                }
                else
                {

                    return "0";
                }


            }
            catch (Exception ex) { return ex.ToString(); }
        }
        public static string deleteUserAccess(string UID)
        {

            try
            {

                SqlParameter[] AdUPARA =
              {

                new SqlParameter("@UIDFK",UID)

            };


                string qrInsert = "delete from UserAccess where UIDFK=@UIDFK";


                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                if (rt > 0)
                {
                    return "1";
                }
                else
                {

                    return "0";
                }




            }
            catch (Exception ex) { return ex.ToString(); }
        }
        #endregion
    }
}