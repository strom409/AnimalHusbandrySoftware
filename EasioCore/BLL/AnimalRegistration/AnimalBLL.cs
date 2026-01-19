using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
namespace EasioCore
{
    public class AnimalBLL
    {
        #region Animal Registration OPD
        public static Response AddAnimalRegistration(AnimalRegistration ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Not Added!" };

            try
            {
                // REQUIRED FIELD VALIDATION
                if (string.IsNullOrEmpty(ipd.ACIDFK) ||
                    string.IsNullOrEmpty(ipd.ABIDFK) ||
                    string.IsNullOrEmpty(ipd.ASIDFK) ||
                    string.IsNullOrEmpty(ipd.AnimalName) ||
                    string.IsNullOrEmpty(ipd.OwnerName) ||
                    string.IsNullOrEmpty(ipd.MobileNumber)||
                    string.IsNullOrEmpty(ipd.UserName))
                {
                    rp.Message = "Some Params missing! " +
                                 ipd.ACIDFK + "," +
                                 ipd.AnimalName + "," +
                                 ipd.OwnerName + "," +
                                 ipd.MobileNumber;

                    return rp;
                }

                #region // REQUIRED FIELD VALIDATION (same as before)

                // Generate UID
                string getUidQr = "SELECT ISNULL(MAX(UID), 0) + 1 FROM AnimalRegistration";
                int newUID = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, getUidQr);
                ipd.UID = newUID.ToString();
                #endregion

                // SQL PARAMETERS
                SqlParameter[] para =
                {
            new SqlParameter("@ACIDFK",  ipd.ACIDFK),
            new SqlParameter("@ASIDFK",  ipd.ASIDFK),
            new SqlParameter("@ABIDFK",  ipd.ABIDFK),
            new SqlParameter("@AnimalName", ipd.AnimalName),
            new SqlParameter("@OwnerName", ipd.OwnerName),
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

                // DUPLICATE CHECK (example: same AnimalName + Owner + Mobile)
                string qrCheck = @"SELECT ISNULL(COUNT(AID),0) 
                           FROM AnimalRegistration 
                           WHERE OwnerName=@OwnerName 
                           AND MobileNumber=@MobileNumber and  AnimalName=@AnimalName and  SDate=@SDate";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                       CommandType.Text,
                                                       qrCheck,
                                                       para);

                if (dup == 0)
                {
                    // INSERT QUERY
                    string qrInsert = @"
                INSERT INTO AnimalRegistration
                (ACIDFK,ASIDFK,ABIDFK,AnimalName,OwnerName,MobileNumber,
                 Age,AgeUnit,Address,District,RDate,SDate,RTime,UserName,
                 Amount,Gender,UID)
                VALUES
                (@ACIDFK,@ASIDFK,@ABIDFK,@AnimalName,@OwnerName,@MobileNumber,
                 @Age,@AgeUnit,@Address,@District,@RDate,@SDate,@RTime,
                 @UserName,@Amount,@Gender,@UID)";

                    int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                        CommandType.Text,
                                                        qrInsert,
                                                        para);

                    if (ins > 0)
                    {
                        rp.Message = "Registration Done";
                        rp.Status = 1;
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

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Add Animal Registration";
                el.PageName = "AnimalRegistration BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                #endregion

                return rp;
            }
        }

        public static async Task<Response> AddAnimalRegistrationAsync(AnimalRegistration ipd)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Registration Falied!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(ipd.ACIDFK) ||
                        string.IsNullOrEmpty(ipd.ABIDFK) ||
                        string.IsNullOrEmpty(ipd.ASIDFK) ||
                        string.IsNullOrEmpty(ipd.AnimalName) ||
                        string.IsNullOrEmpty(ipd.OwnerName) ||
                        string.IsNullOrEmpty(ipd.MobileNumber) ||
                        string.IsNullOrEmpty(ipd.UserName))
                    {
                        rp.Message = "Some Params missing! " +
                                     ipd.ACIDFK + "," +
                                     ipd.AnimalName + "," +
                                     ipd.OwnerName + "," +
                                     ipd.MobileNumber;

                        return rp;
                    }

                    // Generate UID (sync)
                    string getUidQr = "SELECT ISNULL(MAX(UID), 0) + 1 FROM AnimalRegistration";
                    int newUID = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, getUidQr));
                    ipd.UID = newUID.ToString();

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                new SqlParameter("@ACIDFK", ipd.ACIDFK),
                new SqlParameter("@ASIDFK", ipd.ASIDFK),
                new SqlParameter("@ABIDFK", ipd.ABIDFK),
                new SqlParameter("@AnimalName", ipd.AnimalName),
                new SqlParameter("@OwnerName", ipd.OwnerName),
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
                               WHERE OwnerName=@OwnerName 
                               AND MobileNumber=@MobileNumber 
                               AND AnimalName=@AnimalName 
                               AND RDate=@RDate";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      para));

                    if (dup == 0)
                    {
                        // INSERT QUERY
                        string qrInsert = @"
                INSERT INTO AnimalRegistration
                (ACIDFK,ASIDFK,ABIDFK,AnimalName,OwnerName,MobileNumber,
                Age,AgeUnit,Address,District,RDate,SDate,RTime,UserName,
                Amount,Gender,UID)
                VALUES
                (@ACIDFK,@ASIDFK,@ABIDFK,@AnimalName,@OwnerName,@MobileNumber,
                @Age,@AgeUnit,@Address,@District,@RDate,@SDate,@RTime,
                @UserName,@Amount,@Gender,@UID)";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                            rp.Message = "Registration Done";
                            ipd.RDate = DateTime.Now.ToString("dd-MM-yyyy");
                            ipd.RTime = DateTime.Now.ToString("hh:mm: tt");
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
                    el.Title = "Add Animal Registration";
                    el.PageName = "AnimalRegistration BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }


        #endregion

        #region Animal Registration Reports
        public static async Task<Response> GetDataonOPDNo(string UID)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    if (string.IsNullOrEmpty(UID.Trim()) || UID.Length > 999)
                    {
                        rp.Message = "Invalid UID/Null Value!";

                    }
                    SqlParameter para = new SqlParameter("@UID", UID);
                    // SQL QUERY
                    string qr = @"select AID,UID,ASIDFK,ABIDFK,AnimalRegistration.ACIDFK,ACName,BreedName,Species,Age,AgeUnit,Gender,AnimalName,OwnerName,Address,MobileNumber,District, CONVERT(VARCHAR(10), RDate, 105) AS RDate,RTime,UserName,TreatmentDone,Treatment,TreatmentBy,Diagnosis from AnimalRegistration inner join AnimalCategory on ACID=ACIDFK inner join AnimalSpecies on ASID=ASIDFK inner join Breeds on ABID=ABIDFK where UID=@UID";
                    List<AnimalRegistration> md = new List<AnimalRegistration>();



                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, para);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        int TrementStatus = 0;
                        if(string.IsNullOrEmpty(dr["TreatmentDone"].ToString().Trim()) || dr["TreatmentDone"].ToString()=="0")
                        {
                            TrementStatus = 0;
                        }
                        else
                        {
                            TrementStatus = 1;
                        }
                        md.Add(new AnimalRegistration()
                        {

                            AID = dr["AID"].ToString(),
                            UID = dr["UID"].ToString(),
                            AnimalName = dr["AnimalName"].ToString(),
                            OwnerName = dr["OwnerName"].ToString(),
                            Address = dr["Address"].ToString(),
                            MobileNumber = dr["MobileNumber"].ToString(),
                            Age = dr["Age"].ToString(),
                            AgeUnit = dr["AgeUnit"].ToString(),
                            ACIDFK = dr["ACName"].ToString(),
                            ASIDFK = dr["Species"].ToString(),
                            ABIDFK = dr["BreedName"].ToString(),
                            Gender = dr["Gender"].ToString(),
                            District = dr["District"].ToString(),
                            RDate = dr["RDate"].ToString(),
                            RTime = dr["RTime"].ToString(),
                            Treatment = dr["Treatment"].ToString(),
                            TreatmentBy = dr["TreatmentBy"].ToString(),
                            Diagnosis = dr["Diagnosis"].ToString(),
                            TreatmentDone = TrementStatus,
                            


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
                    el.Title = "Get On OPDNo";
                    el.PageName = "AnimalRegistration BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
    }
}