using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
namespace EasioCore
{
    public class AnimalTreatmentBLL
    {
        #region Animal Treatemnt Logic
        public static async Task<Response> AnimalTreatmentAsync(AnimalRegistration ipd)
        {
            return await Task.Run(async () =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Treatment Note Falied!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(ipd.AID) ||
                        string.IsNullOrEmpty(ipd.UID) ||
                        string.IsNullOrEmpty(ipd.Diagnosis) ||
                        string.IsNullOrEmpty(ipd.Treatment) ||
                        string.IsNullOrEmpty(ipd.TreatmentBy) )
                    {
                        rp.Message = "Some Params missing! " ;

                        return rp;
                    }



                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                new SqlParameter("@AID", ipd.AID),
                new SqlParameter("@Diagnosis", ipd.Diagnosis),
                new SqlParameter("@TreatmentDone", ipd.TreatmentDone),
                new SqlParameter("@Treatment", ipd.Treatment),
                new SqlParameter("@TreatmentBy", ipd.TreatmentBy),
                new SqlParameter("@MobileNumber", ipd.MobileNumber),
                new SqlParameter("@Age", ipd.Age),
                new SqlParameter("@AgeUnit", ipd.AgeUnit),
                new SqlParameter("@Address", ipd.Address),
                new SqlParameter("@District", ipd.District),
                new SqlParameter("@RDate", DateTime.Now.ToString("yyyy-MM-dd")),
                new SqlParameter("@SDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                new SqlParameter("@RTime", DateTime.Now.ToString("hh:mm: tt")),
                new SqlParameter("@UserName", ipd.UserName),
                new SqlParameter("@Amount", ipd.Amount),
                new SqlParameter("@Gender", ipd.Gender),
                new SqlParameter("@UID", ipd.UID),
                new SqlParameter("@CreatedOn", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            };




                    // DUPLICATE CHECK
                    string qrCheck = @"SELECT ISNULL(COUNT(AID),0) 
                               FROM AnimalRegistration 
                               WHERE AID=@AID 
                               AND TreatmentDone=@TreatmentDone";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      para));
                    dup = 0; // Set 0 for current situation
                    if (dup == 0)
                    {
                        // INSERT QUERY
                        string qrInsert = @"UPDATE AnimalRegistration SET Diagnosis=@Diagnosis, Treatment=@Treatment, TreatmentBy=@TreatmentBy,TreatmentDone=1 WHERE AID=@AID";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                          Response rrp=await  AnimalBLL.GetDataonOPDNo(ipd.UID);
                            rp.Message = "Registration Done";
                            ipd.RDate = DateTime.Now.ToString("dd-MM-yyyy");
                            ipd.RTime = DateTime.Now.ToString("hh:mm: tt");
                            rp.Status = 1;

                            rp.ResponseData = rrp.ResponseData;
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
                    el.Title = "Animal Treatement";
                    el.PageName = "AnimaTreatement BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
    }
}