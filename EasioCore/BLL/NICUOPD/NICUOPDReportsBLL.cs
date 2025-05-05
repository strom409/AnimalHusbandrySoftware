using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class NICUOPDReportsBLL
    {
        public static Response UserWiseListOfPatientsOnDateANDtimeRange(NICUOPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'



                List<NICUOPDData> UList = new List<NICUOPDData>();
                SqlParameter[] param = {
                                            new SqlParameter("@UserName", UserName_Dates.UserName),
                                            new SqlParameter("@dFrom", UserName_Dates.RDate),
                                            new SqlParameter("@dTo", UserName_Dates.STime)

                                       };
                string qr = "select ID,PName,OPDNo,Gender,PAddress,MobileNo,RDate,UnitNo,Parentage,District,RDate,RTime TAmount from NICUOPD where   STime between @dFrom and @dTo and USerName=@UserName";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        NICUOPDData Us = new NICUOPDData();
                        Us.ID = dr["ID"].ToString();

                        Us.PName = dr["PName"].ToString();
                      
                        Us.Gender = dr["Gender"].ToString();
                        Us.PAddress = dr["PAddress"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitNo = dr["UnitNo"].ToString();
                      
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RDate = dr["RDate"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                      
                       


                        if (!string.IsNullOrEmpty(dr["RDate"].ToString()))
                            Us.RDate = Convert.ToDateTime(dr["RDate"].ToString()).ToString("dd-MM-yyyy");

                       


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

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "NICU OPD_BLL";
                el.PageName = "NICU OPD_BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response DateWiseListOfPatientsOnDateANDtimeRange(NICUOPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'



                List<NICUOPDData> UList = new List<NICUOPDData>();
                SqlParameter[] param = {
                                            
                                            new SqlParameter("@dFrom", UserName_Dates.RDate),
                                            new SqlParameter("@dTo", UserName_Dates.STime)

                                       };
                string qr = "select ID,PName,OPDNo,Gender,PAddress,MobileNo,RDate,UnitNo,Parentage,District,RDate,RTime TAmount from NICUOPD where   STime between @dFrom and @dTo ";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        NICUOPDData Us = new NICUOPDData();
                        Us.ID = dr["ID"].ToString();

                        Us.PName = dr["PName"].ToString();

                        Us.Gender = dr["Gender"].ToString();
                        Us.PAddress = dr["PAddress"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitNo = dr["UnitNo"].ToString();

                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RDate = dr["RDate"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();




                        if (!string.IsNullOrEmpty(dr["RDate"].ToString()))
                            Us.RDate = Convert.ToDateTime(dr["RDate"].ToString()).ToString("dd-MM-yyyy");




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

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "DateWiseListOfPatientsOnDateANDtimeRange";
                el.PageName = "NICU OPDReports_BLL";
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