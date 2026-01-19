using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace EasioCore
{
    public class SurgeryBLL
    {

        #region SG TYPES
        public static async Task<Response> ListOfSeurgerTypes()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                   
                   
                    // SQL QUERY
                    string qr = @"select * from SurgeryTypes order by SurgeryTypeName";
                    List<SGTypes> md = new List<SGTypes>();



                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                       
                        md.Add(new SGTypes()
                        {

                            StypeID = dr["STypeID"].ToString(),
                            SurgeryTypeName = dr["SurgeryTypeName"].ToString()
                           



                        });

                    }
                    if (md.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "ok";
                        rp.ResponseData = md;
                    }
                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "SG Types";
                    el.PageName = "Surgery BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
        #region Surgery Appointment Dates
        public static async Task<Response> AddNewSurgeryDateAsync(SurgeryData ipd)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Registration Falied!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(ipd.OPDNo) ||
                        string.IsNullOrEmpty(ipd.SurgeryDate) ||
                        string.IsNullOrEmpty(ipd.SurgeryTypeIDFK) ||
                        string.IsNullOrEmpty(ipd.UserName) )
                       
                       
                    {
                        rp.Message = "Some Params missing! ";
                                    

                        return rp;
                    }

                   
                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                new SqlParameter("@UIDFK", ipd.OPDNo),
                new SqlParameter("@SurgeryDate", ipd.SurgeryDate),
                new SqlParameter("@UpdatedOn", DateTime.Now.Date.ToString("yyyy-MM-dd")),
                new SqlParameter("@UserName", ipd.UserName),
                new SqlParameter("@SurgeryTypeIDFK", ipd.SurgeryTypeIDFK),
                new SqlParameter("@SurgeryDone","0"),
                new SqlParameter("@SNoteIssued","0"),
                new SqlParameter("@IsCancelled","0"),
                new SqlParameter("@SRemarks",ipd.SRemarks),

                new SqlParameter("@RDate", DateTime.Now.ToString("yyyy-MM-dd")),
              
            };

                    // DUPLICATE CHECK
                    string qrCheck = @"SELECT ISNULL(COUNT(SAID),0) 
                               FROM SurgeryAppointments 
                               WHERE UIDFK=@UIDFK 
                               AND SurgeryDate=@SurgeryDate 
                               AND IsCancelled=0 ";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      para));

                    if (dup == 0)
                    {
                        // INSERT QUERY
                        string qrInsert = @"
                INSERT INTO SurgeryAppointments
                (UIDFK,SurgeryDate,RDate,SurgeryTypeIDFK,SurgeryDone,SNoteIssued,
                IsCancelled,UserName,SRemarks,UpdatedOn)
                VALUES
                (@UIDFK,@SurgeryDate,@RDate,@SurgeryTypeIDFK,@SurgeryDone,@SNoteIssued,
                @IsCancelled,@UserName,@SRemarks,@UpdatedOn)";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                            rp.Message = "Registration Done";
                            ipd.RDate = DateTime.Now.ToString("dd-MM-yyyy");
                           // ipd.RTime = DateTime.Now.ToString("hh:mm: tt");
                            rp.Status = 1;

                            rp.ResponseData = ipd;
                        }
                        else
                        {
                            rp.Message = "Registration Failed!";
                        }
                    }
                    else
                    {
                        rp.Message = "Duplicate Entry Not Allowed!";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Add Surgery Aoopintment Registration";
                    el.PageName = "Surgery BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> ChangeSurgeryDate(SurgeryData ipd)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Registration Falied!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(ipd.SAID) ||
                        string.IsNullOrEmpty(ipd.OPDNo) ||
                        string.IsNullOrEmpty(ipd.SRemarks) ||
                        string.IsNullOrEmpty(ipd.SurgeryDate) ||
                        string.IsNullOrEmpty(ipd.SurgeryTypeIDFK) ||
                        string.IsNullOrEmpty(ipd.UpdatedBy))


                    {
                        rp.Message = "Some Params missing! ";


                        return rp;
                    }


                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                new SqlParameter("@SAID", ipd.SAID),
                new SqlParameter("@UIDFK", ipd.OPDNo),
                new SqlParameter("@SRemarks", ipd.SRemarks),
                new SqlParameter("@UpdatedBy", ipd.UpdatedBy),
                new SqlParameter("@SurgeryDate", ipd.SurgeryDate),
                new SqlParameter("@UpdatedOn", DateTime.Now.Date.ToString("yyyy-MM-dd")),
               
                new SqlParameter("@SurgeryTypeIDFK", ipd.SurgeryTypeIDFK),
               
               
                new SqlParameter("@IsCancelled","0"),

               

            };

                    // DUPLICATE CHECK
                    string qrCheck = @"SELECT ISNULL(COUNT(SAID),0) 
                               FROM SurgeryAppointments 
                               WHERE UIDFK=@UIDFK 
                               AND SurgeryDate=@SurgeryDate and SurgeryTypeIDFK=@SurgeryTypeIDFK
                               AND IsCancelled=0 ";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      para));

                    if (dup == 0)
                    {
                        // INSERT QUERY
                        string qrInsert = @"
             update SurgeryAppointments set
                SurgeryDate=SurgeryDate,UpdatedOn=@UpdatedOn,UpdatedBy=@UpdatedBy,SurgeryTypeIDFK=@SurgeryTypeIDFK,SRemarks=@SRemarks where SAID=@SAID ";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                            rp.Message = "Registration Done";
                            ipd.RDate = DateTime.Now.ToString("dd-MM-yyyy");
                            // ipd.RTime = DateTime.Now.ToString("hh:mm: tt");
                            rp.Status = 1;

                            rp.ResponseData = ipd;
                        }
                        else
                        {
                            rp.Message = "Registration Failed!";
                        }
                    }
                    else
                    {
                        rp.Message = "Duplicate Entry Not Allowed!";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Update Surgery Aoopintment";
                    el.PageName = "Surgery BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        public static async Task<Response> CancelSurgeryAppointment(SurgeryData ipd)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Registration Falied!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(ipd.SAID) ||

                        string.IsNullOrEmpty(ipd.SRemarks) ||
                        
                        string.IsNullOrEmpty(ipd.UpdatedBy))


                    {
                        rp.Message = "Some Params missing! ";


                        return rp;
                    }


                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                new SqlParameter("@SAID", ipd.SAID),
                new SqlParameter("@UIDFK", ipd.OPDNo),
                new SqlParameter("@SRemarks", ipd.SRemarks),
                new SqlParameter("@UpdatedBy", ipd.UpdatedBy),
                new SqlParameter("@SurgeryDate", ipd.SurgeryDate),
                new SqlParameter("@UpdatedOn", DateTime.Now.Date.ToString("yyyy-MM-dd")),

                new SqlParameter("@SurgeryTypeIDFK", ipd.SurgeryTypeIDFK),


                new SqlParameter("@IsCancelled","0"),



            };

                  

                    
                        // INSERT QUERY
                        string qrInsert = @"
             update SurgeryAppointments set
                IsCancelled=1,UpdatedOn=@UpdatedOn,UpdatedBy=@UpdatedBy,SRemarks=@SRemarks where SAID=@SAID ";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                            rp.Message = "Appointment Cancelled";
                            ipd.RDate = DateTime.Now.ToString("dd-MM-yyyy");
                            // ipd.RTime = DateTime.Now.ToString("hh:mm: tt");
                            rp.Status = 1;

                            rp.ResponseData = ipd;
                        }
                        else
                        {
                            rp.Message = "Registration Failed!";
                        }


                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Update Surgery Aoopintment";
                    el.PageName = "Surgery BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        public static async Task<Response> SurgeryAppointOnOPDNo(string OPDNo)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    if(string.IsNullOrEmpty(OPDNo.Trim()) )
                    {
                        rp.Message = "Invalid UID/OPDNo.";
                        return rp;
                    }
                    // SQL QUERY
                    SqlParameter param=new SqlParameter("@UID",OPDNo);
                    string qr = @"select SAID,UIDFK,SurgeryDate,RDate,UpdatedOn,UserName,UpdatedBy,SurgeryTypeName,SRemarks from SurgeryAppointments inner join SurgeryTypes on STypeID=SurgeryTypeIDFK where UIDFK=@UID and IsCancelled=0";
                    List<SurgeryData> md = new List<SurgeryData>();



                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr,param);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        md.Add(new SurgeryData()
                        {

                            SAID = dr["SAID"].ToString(),
                            SurgeryTypeName = dr["SurgeryTypeName"].ToString(),
                            OPDNo = dr["UIDFK"].ToString(),
                            SurgeryDate =Convert.ToDateTime( dr["SurgeryDate"].ToString()).ToString("dd-MM-yyyy"),
                            RDate =Convert.ToDateTime( dr["RDate"].ToString()).ToString("dd-MM-yyyy"),
                            UpdatedOn =Convert.ToDateTime( dr["UpdatedOn"].ToString()).ToString("dd-MM-yyyy"),

                            UpdatedBy = dr["UpdatedBy"].ToString(),
                            UserName = dr["UserName"].ToString(),
                            SRemarks = dr["SRemarks"].ToString(),




                        });

                    }
                    if (md.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "ok";
                        rp.ResponseData = md;
                    }
                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "SG Appointments";
                    el.PageName = "Surgery BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion

    }
}