using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
namespace EasioCore
{
    public class IPDBLL
    {

        #region ADD NEW OBS IPD PATIENT
        public static Response AddNewOBSIPDPatientPatient(IPDData ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "IPD Registration Failed!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.PatientName) || string.IsNullOrEmpty(ipd.MobileNo) || string.IsNullOrEmpty(ipd.Address) || string.IsNullOrEmpty(ipd.DOA) || string.IsNullOrEmpty(ipd.UserName) || string.IsNullOrEmpty(ipd.UnitIDFK) || string.IsNullOrEmpty(ipd.Parentage) || string.IsNullOrEmpty(ipd.District) || string.IsNullOrEmpty(ipd.DoctorID) || string.IsNullOrEmpty(ipd.PatientType) || string.IsNullOrEmpty(ipd.IsEmergency) || string.IsNullOrEmpty(ipd.OBSBookNo) || string.IsNullOrEmpty(ipd.IsMLC) || string.IsNullOrEmpty(ipd.TAmount) || string.IsNullOrEmpty(ipd.Age) || string.IsNullOrEmpty(ipd.AgeUnit))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }


                if (ipd.PatientType != "1") // 1 for OBS
                {
                    rp.Message = "Invalid Patient Type ";
                    return rp;
                }

                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@PatientName",ipd.PatientName),
                            new SqlParameter ("@Parentage",ipd.Parentage),
                            new SqlParameter ("@PatientType",ipd.PatientType),
                            new SqlParameter ("@Age",ipd.Age),
                            new SqlParameter ("@AgeUnit",ipd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",ipd.AadhaarNo),
                            new SqlParameter ("@Gender",ipd.Gender),
                            new SqlParameter ("@Address",ipd.Address),
                            new SqlParameter ("@MobileNo",ipd.MobileNo),
                            new SqlParameter ("@PhoneNo",ipd.PhoneNo),
                            new SqlParameter ("@DOA",DateTime.Now.ToString("yyyy-MM-dd")),
                            new SqlParameter ("@UserName",ipd.UserName),

                            new SqlParameter ("@UnitIDFK",ipd.UnitIDFK),
                            new SqlParameter ("@FYear",ipd.FYear),
                            new SqlParameter ("@SystemYear",ipd.SystemYear),
                            new SqlParameter ("@SystemMonth",ipd.SystemMonth),
                            new SqlParameter ("@DoctorID",ipd.DoctorID),
                            new SqlParameter ("@DOASystem",DateTime.Now),


                            new SqlParameter ("@ABHANo",ipd.ABHANo),
                            new SqlParameter ("@AdmissionTime",ipd.AdmissionTime), // Date & Time
                            new SqlParameter ("@BookNoFK",ipd.OBSBookNo),
                            new SqlParameter ("@District",ipd.District),
                            new SqlParameter ("@StayType","1"), // Full Stay 
                            new SqlParameter ("@IsDischarged","0"), // 
                            new SqlParameter ("@MRDNo","0"), //  GENERATED & UPDATED BELLOW
                            new SqlParameter ("@OPDIDFK",ipd.OPDIDFK), //  
                            new SqlParameter ("@TAmount",ipd.TAmount), //  






                  };
                string qr = "select isnull(count(IPDID),0) as val from IPDPatients where PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DOA=@DOA AND Address=@Address AND PatientType=@PatientType AND District=@District";

                string qrInsert = "insert into IPDPatients(PatientName,Age,AgeUnit,Gender,Address,MobileNo,DOA,DOASystem,AdmissionTime,UserName,UnitIDFK,FYear,SystemYear,SystemMonth,DoctorID,Parentage,AadhaarNo,ABHANo,BookNoFK,District,StayType,PatientType,IsDischarged,MRDNo,OPDIDFK,TAmount) values " +
                    "(@PatientName,@Age,@AgeUnit,@Gender,@Address,@MobileNo,@DOA,@DOASystem,@AdmissionTime,@UserName,@UnitIDFK,@FYear,@SystemYear,@SystemMonth,@DoctorID,@Parentage,@AadhaarNo,@ABHANo,@BookNoFK,@District,@StayType,@PatientType,@IsDischarged,@MRDNo,@OPDIDFK,@TAmount);" +
                    "SELECT isnull(max(IPDID),0) as IPDID FROM IPDPatients where  PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DOA=@DOA AND UnitIDFK=@UnitIDFK and UserName=@UserName";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds.Tables.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        if (!string.IsNullOrEmpty(dr["IPDID"].ToString()))
                        {
                            string IPDID = dr["IPDID"].ToString();
                            string MRDNo = "1";
                           
                            string UID = "1";

                            #region Generate Token 
                            //string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration";
                            //TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlToken, AdUPARA).Tables[0].Rows[0][0].ToString();
                            //if (string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                            //{
                            //    rp.Message = "Token No. not created!";
                            //    return rp;
                            //}
                            //int Tk = int.Parse(TokenNo);
                            //TokenNo = (++Tk).ToString();
                            #endregion

                            #region Generate MRD   [Different Series for Gyne & OBS]
                            string sqlMRDNo = "select isnull(max(MRDNo),0) as MRDNo from IPDPatients";
                            MRDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlMRDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                            if (string.IsNullOrWhiteSpace(MRDNo) || string.IsNullOrEmpty(MRDNo))
                            {
                                rp.Message = "MRD No. not created!";
                                return rp;
                            }
                            if (Int64.Parse(MRDNo) == 0)
                            {
                                // Assign First Time MRDNo
                                MRDNo = "100001";
                            }
                            else
                            {
                                // Increment By One
                                MRDNo = (Int64.Parse(MRDNo) + 1).ToString();
                            }


                            #endregion

                            #region Update MRDNo In the Cureent Registration

                            var OPDID = Guid.NewGuid();

                            SqlParameter[] OPDParams =
                                                      {

                                                                new SqlParameter ("@IPDID",IPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@MRDNo",MRDNo), // PK of Patient Table
                                                           
                                                      };
                            string MRDUpdate = "update IPDPatients set MRDNo=@MRDNo where IPDID=@IPDID";
                            int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, MRDUpdate, OPDParams);

                            if (x > 0)
                            {
                                ipd.UID = UID;
                                ipd.MRDNo = MRDNo;
                                // ipd.TokenNo = TokenNo;
                                ipd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(ipd.UnitIDFK); // GET UINT NAME AND DAY NAME FOR TICKET
                                ipd.DoctorID = DoctorBLL.GetDrNameOnDID(ipd.DoctorID); // GET Dr Title & Name

                                rp.Message = "Patient Registration successfully";
                                rp.Status = 1;
                                rp.ResponseData = ipd;
                            }
                            else
                            {
                                rp.Message = "IPD Entry Failed!";
                            }
                            #endregion





                        }

                    }
                    else
                    {

                        rp.Message = "Patient Registration Failed! ";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Patient Entry Not Allowed!";
                }

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "IPD OBS Patient Entry";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }


        #endregion

        #region Correction In IPDpatient OBS
        public static Response CorrectionOBSIPDPatient(IPDCorrectionData ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "IPD Patient Correction Failed!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.ChangeRemarks) ||  string.IsNullOrEmpty(ipd.IPDIDFK) ||  string.IsNullOrEmpty(ipd.PatientName) || string.IsNullOrEmpty(ipd.MobileNo) || string.IsNullOrEmpty(ipd.Address) ||  string.IsNullOrEmpty(ipd.ChangedBy)  || string.IsNullOrEmpty(ipd.Parentage) || string.IsNullOrEmpty(ipd.District) || string.IsNullOrEmpty(ipd.ChangeType)   || string.IsNullOrEmpty(ipd.MobileNo) || string.IsNullOrEmpty(ipd.District) || string.IsNullOrEmpty(ipd.Age) || string.IsNullOrEmpty(ipd.AgeUnit) || string.IsNullOrEmpty(ipd.FilePath) || string.IsNullOrEmpty(ipd.MRDNoK))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }


                if (ipd.PatientType != "1") // 1 for OBS
                {
                    rp.Message = "Invalid Patient Type ";
                    return rp;
                }


                #region Get A copy of Data From IPDPatient Table and Add In IPDPAtientCorrection Table

                SqlParameter[] pp = { 
                                        new SqlParameter("@IPDID",ipd.IPDIDFK),
                                        new SqlParameter("@MRDNo",ipd.MRDNoK),
                                     }; 

                string qrGet = "select IPDID, PatientName, Age, AgeUnit, Gender, Address, Parentage, MobileNo, DOA, DOASystem, AdmissionTime, DOD, DODSystem, DODTime, UnitIDFK, PatientType, IsDischarged, DischargeRemarks, DischargedBy, CauseOfDeath, DischargedType, DateOfDeath, TimeOfDeath, DeliveryDate, DeliveryTime, IsMLC, StayType, BookNoFK, BabyGender, UserName, AadhaarNo, ABHANo, MRDNo, OPDIDFK, District, FYear, SystemYear, SystemMonth, DoctorID,TAmount,MLCRemarks,IsEmergency from IPDPATIENTS where IPDID=@IPDID and MRDNo=@MRDNo";


                DataSet dsCopy = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrGet, pp);
                int tr = 0;
                if (dsCopy.Tables[0].Rows.Count > 0 && dsCopy!=null )
                {
                    DataRow dr = dsCopy.Tables[0].Rows[0];

                       
                    SqlParameter[] ppAddInCoreectionTble = {

                                        new SqlParameter("@IPDIDFK",dr["IPDID"].ToString()),
                                        new SqlParameter("@MRDNoFK",dr["MRDNo"].ToString()),
                                        new SqlParameter("@PatientName",dr["PatientName"].ToString()),
                                        new SqlParameter("@Age",dr["Age"].ToString()),
                                        new SqlParameter("@AgeUnit",dr["AgeUnit"].ToString()),
                                        new SqlParameter("@Address",dr["Address"].ToString()),
                                        new SqlParameter("@Parentage",dr["Parentage"].ToString()),
                                        new SqlParameter("@MobileNo",dr["MobileNo"].ToString()),
                                        new SqlParameter("@District",dr["District"].ToString()),
                                        new SqlParameter("@BabyGender",dr["BabyGender"].ToString()),
                                        new SqlParameter("@PatientType",dr["PatientType"].ToString()),

                                        // Bellow Params From UI
                                        new SqlParameter("@ChangedBy",ipd.ChangedBy),
                                        new SqlParameter("@ChangedOn",DateTime.Now.ToString("MM-dd-yyyy")),
                                        new SqlParameter("@ChangeTime",DateTime.Now.ToString("hh:mm tt")),
                                        new SqlParameter("@ChangeRemarks",ipd.ChangeRemarks),
                                        new SqlParameter("@ChangeType",ipd.ChangeType),
                                        new SqlParameter("@FilePath",ipd.FilePath),
                                                           };


                    string qrInsertCorrect = "insert into IPDPatientCorrection(PatientName,Age,AgeUnit,Address,MobileNo,Parentage,District,IPDIDFK,MRDNoFK,BabyGender,ChangedBy,ChangedOn,ChangeTime,ChangeRemarks,ChangeType,FilePath) values " + "(@PatientName,@Age,@AgeUnit,@Address,@MobileNo,@Parentage,@District,@IPDIDFK,@MRDNoFK,@BabyGender,@ChangedBy,@ChangedOn,@ChangeTime,@ChangeRemarks,@ChangeType,@FilePath);";

                     tr = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,qrInsertCorrect,ppAddInCoreectionTble);



                }

                #endregion

                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@IPDID",ipd.IPDIDFK),
                            new SqlParameter ("@MRDNo",ipd.MRDNoK),
                            new SqlParameter ("@PatientName",ipd.PatientName),
                            new SqlParameter ("@Parentage",ipd.Parentage),
                            
                            new SqlParameter ("@Age",ipd.Age),
                            new SqlParameter ("@AgeUnit",ipd.AgeUnit),
                            
                            new SqlParameter ("@Address",ipd.Address),
                            new SqlParameter ("@MobileNo",ipd.MobileNo),
                            new SqlParameter ("@District",ipd.District),
                        





                  };
                string qr = "update IPDPatients  set PatientName=@PatientName , MobileNo=@MobileNo , Parentage=@Parentage ,Address=@Address , District=@District , AgeUnit =@AgeUnit ,Age=@Age where IPDID=@IPDID";

                int dup = (int)SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

               
                   
                    if (dup>0)
                    {

                            rp.Status = 1;
                            if(tr>0)
                            {
                                rp.Message = "Patient Record Updated Sucessfully ";
                            }
                           else
                            {
                        rp.Message = "Patient Record Updated Sucessfully Partialy!";
                            }
                    }
                    else
                    {

                        rp.Message = "Patient Not Updated! ";

                    }

               

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "IPD Patient Correction";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        #endregion

        #region ADD NEW GYNAE IPD PATIENT
        public static Response AddNewGynaeIPDPatientPatient(IPDData ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "IPD Registration Failed!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.PatientName) || string.IsNullOrEmpty(ipd.MobileNo) || string.IsNullOrEmpty(ipd.Address) || string.IsNullOrEmpty(ipd.DOA) || string.IsNullOrEmpty(ipd.UserName) || string.IsNullOrEmpty(ipd.UnitIDFK) || string.IsNullOrEmpty(ipd.Parentage) || string.IsNullOrEmpty(ipd.District) || string.IsNullOrEmpty(ipd.DoctorID) || string.IsNullOrEmpty(ipd.PatientType) || string.IsNullOrEmpty(ipd.IsEmergency) || string.IsNullOrEmpty(ipd.IsMLC) || string.IsNullOrEmpty(ipd.TAmount) || string.IsNullOrEmpty(ipd.Age) || string.IsNullOrEmpty(ipd.AgeUnit))
                {
                    rp.Message = "Some Params missing!";
                    return rp;
                }

                if (ipd.PatientType != "2") // Two for Gynea
                {
                    rp.Message = "Invalid Patient Type";
                    return rp;
                }

                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@PatientName",ipd.PatientName),
                            new SqlParameter ("@Parentage",ipd.Parentage),
                            new SqlParameter ("@PatientType",ipd.PatientType),
                            new SqlParameter ("@Age",ipd.Age),
                            new SqlParameter ("@AgeUnit",ipd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",ipd.AadhaarNo),
                            new SqlParameter ("@Gender",ipd.Gender),
                            new SqlParameter ("@Address",ipd.Address),
                            new SqlParameter ("@MobileNo",ipd.MobileNo),
                            new SqlParameter ("@PhoneNo",ipd.PhoneNo),
                            new SqlParameter ("@DOA",ipd.DOA),
                            new SqlParameter ("@UserName",ipd.UserName),

                            new SqlParameter ("@UnitIDFK",ipd.UnitIDFK),
                            new SqlParameter ("@FYear",ipd.FYear),
                            new SqlParameter ("@SystemYear",ipd.SystemYear),
                            new SqlParameter ("@SystemMonth",ipd.SystemMonth),
                            new SqlParameter ("@DoctorID",ipd.DoctorID),
                            new SqlParameter ("@DOASystem",DateTime.Now),


                            new SqlParameter ("@ABHANo",ipd.ABHANo),
                            new SqlParameter ("@AdmissionTime",ipd.AdmissionTime), // Time  (String)
                            new SqlParameter ("@BookNoFK","0"), // Not Required
                            new SqlParameter ("@District",ipd.District),
                            new SqlParameter ("@StayType","1"), // Full Stay 
                            new SqlParameter ("@IsDischarged","0"), // 
                            new SqlParameter ("@MRDNo","0"), //  GENERATED & UPDATED BELLOW
                            new SqlParameter ("@OPDIDFK",ipd.OPDIDFK), 
                            new SqlParameter ("@TAmount",ipd.TAmount)






                  };
                string qr = "select isnull(count(IPDID),0) as val from IPDPatients where PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DOA=@DOA AND Address=@Address AND PatientType=@PatientType AND District=@District";

                string qrInsert = "insert into IPDPatients(PatientName,Age,AgeUnit,Gender,Address,MobileNo,DOA,DOASystem,AdmissionTime,UserName,UnitIDFK,FYear,SystemYear,SystemMonth,DoctorID,Parentage,AadhaarNo,ABHANo,BookNoFK,District,StayType,PatientType,IsDischarged,MRDNo,OPDIDFK,TAmount) values " +
                    "(@PatientName,@Age,@AgeUnit,@Gender,@Address,@MobileNo,@DOA,@DOASystem,@AdmissionTime,@UserName,@UnitIDFK,@FYear,@SystemYear,@SystemMonth,@DoctorID,@Parentage,@AadhaarNo,@ABHANo,@BookNoFK,@District,@StayType,@PatientType,@IsDischarged,@MRDNo,@OPDIDFK,@TAmount);" +
                    "SELECT isnull(max(IPDID),0) as IPDID FROM IPDPatients where  PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DOA=@DOA AND UnitIDFK=@UnitIDFK and UserName=@UserName";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds.Tables.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        if (!string.IsNullOrEmpty(dr["IPDID"].ToString()))
                        {
                            string IPDID = dr["IPDID"].ToString();
                            string MRDNo = "1";

                            string UID = "1";

                            #region Generate Token 
                            //string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration";
                            //TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlToken, AdUPARA).Tables[0].Rows[0][0].ToString();
                            //if (string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                            //{
                            //    rp.Message = "Token No. not created!";
                            //    return rp;
                            //}
                            //int Tk = int.Parse(TokenNo);
                            //TokenNo = (++Tk).ToString();
                            #endregion

                            #region Generate MRD No
                            string sqlMRDNo = "select isnull(max(MRDNo),0) as MRDNo from IPDPatients";
                            MRDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlMRDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                            if (string.IsNullOrWhiteSpace(MRDNo) || string.IsNullOrEmpty(MRDNo))
                            {
                                rp.Message = "OPD No. not created!";
                                return rp;
                            }
                            if (Int64.Parse(MRDNo) == 0)
                            {
                                // Assign First Time MRDNo
                                MRDNo = (Int64.Parse(MRDNo) + 1).ToString();
                            }
                            else
                            {
                                // Increment By One
                                MRDNo = (Int64.Parse(MRDNo) + 1).ToString();
                            }


                            #endregion

                            #region Update MRDNo In the Cureent Registration

                            var OPDID = Guid.NewGuid();

                            SqlParameter[] OPDParams =
                                                      {

                                                                new SqlParameter ("@IPDID",IPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@MRDNo",MRDNo), // PK of Patient Table
                                                           
                                                      };
                            string MRDUpdate = "update IPDPatients set MRDNo=@MRDNo where IPDID=@IPDID";
                            int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, MRDUpdate, OPDParams);

                            if (x > 0)
                            {
                                ipd.UID = UID;
                                ipd.MRDNo = MRDNo;
                                // ipd.TokenNo = TokenNo;
                                ipd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(ipd.UnitIDFK); // GET UINT NAME AND DAY NAME FOR TICKET
                                ipd.DoctorID = DoctorBLL.GetDrNameOnDID(ipd.DoctorID); // GET Dr Title & Name

                                rp.Message = "Patient Registration successfully";
                                rp.Status = 1;
                                rp.ResponseData = ipd;
                            }
                            else
                            {
                                rp.Message = "IPD Entry Failed!";
                            }
                            #endregion





                        }

                    }
                    else
                    {

                        rp.Message = "Patient Registration Failed!";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Patient Entry Not Allowed!";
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
                el.Title = "IPD Ganea Patient Entry";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        #endregion

        #region Reports Related to IPD

        public static Response UserWiseListOfIPDPatientsOnDateANDtimeRange(IPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                if(string.IsNullOrEmpty(UserName_Dates.UserName) || string.IsNullOrEmpty(UserName_Dates.DOA) || string.IsNullOrEmpty(UserName_Dates.DOASystem))
                {
                    rp.Message = "Some Params Missing Check: UserName, DOA & DOASystem";
                    return rp;
                }


                List<IPDData> UList = new List<IPDData>();
                SqlParameter[] param = {
                                            new SqlParameter("@UserName", UserName_Dates.UserName),
                                            new SqlParameter("@dFrom", UserName_Dates.DOA),
                                            new SqlParameter("@dTo", UserName_Dates.DOASystem)

                                       };
                string qr = "select IPDID, PatientName, Age, AgeUnit, Gender, Address, Parentage, MobileNo, DOA, DOASystem, AdmissionTime, DOD, DODSystem, DODTime, UnitIDFK, PatientType, IsDischarged, DischargeRemarks, DischargedBy, CauseOfDeath, DischargedType, DateOfDeath, TimeOfDeath, DeliveryDate, DeliveryTime, IsMLC, StayType, BookNoFK, BabyGender, UserName, AadhaarNo, ABHANo, MRDNo, OPDIDFK, District, FYear, SystemYear, SystemMonth, DoctorID,TAmount,MLCRemarks,IsEmergency from IPDPATIENTS where DOASystem between @dFrom and @dTo and PatientType in (1,2)   order by MRDNo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        IPDData Us = new IPDData();
                        Us.IPDID = dr["IPDID"].ToString();
                        Us.MRDNo = dr["MRDNo"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                      
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.AdmissionTime = dr["AdmissionTime"].ToString();
                        Us.OPDIDFK = dr["OPDIDFK"].ToString();
                       
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.PatientType = dr["PatientType"].ToString(); // OBS Or Gynae
                        Us.StayType = dr["StayType"].ToString(); // Full Stay,Short Stay
                        Us.DoctorID = dr["DoctorID"].ToString();
                        Us.OBSBookNo = dr["BookNoFK"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        #region Dates
                        if (!string.IsNullOrEmpty(dr["DOA"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DOA"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["DOASystem"].ToString()))
                            Us.DOASystem = Convert.ToDateTime(dr["DOASystem"].ToString()).ToString("dd-MM-yyyy");

                        #endregion 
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
                el.Title = "IPD Patient List On Date & UserName";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }
        public static Response DateAndTimeWiseListOfIPDPatients(IPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                if ( string.IsNullOrEmpty(UserName_Dates.DOA) || string.IsNullOrEmpty(UserName_Dates.DOASystem))
                {
                    rp.Message = "Some Params Missing Check:  DOA & DOASystem";
                    return rp;
                }


                List<IPDData> UList = new List<IPDData>();
                SqlParameter[] param = {
                                            
                                            new SqlParameter("@dFrom", UserName_Dates.DOA),
                                            new SqlParameter("@dTo", UserName_Dates.DOASystem)

                                       };
                // Both Gynea & BBS
                string qr = "select IPDID, PatientName, Age, AgeUnit, Gender, Address, Parentage, MobileNo, DOA, DOASystem, AdmissionTime, DOD, DODSystem, DODTime, UnitIDFK, PatientType, IsDischarged, DischargeRemarks, DischargedBy, CauseOfDeath, DischargedType, DateOfDeath, TimeOfDeath, DeliveryDate, DeliveryTime, IsMLC, StayType, BookNoFK, BabyGender, UserName, AadhaarNo, ABHANo, MRDNo, OPDIDFK, District, FYear, SystemYear, SystemMonth, DoctorID,TAmount,MLCRemarks,IsEmergency from IPDPATIENTS where DOASystem between @dFrom and @dTo and PatientType in (1,2)   order by MRDNo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        IPDData Us = new IPDData();
                        Us.IPDID = dr["IPDID"].ToString();
                        Us.MRDNo = dr["MRDNo"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();

                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.AdmissionTime = dr["AdmissionTime"].ToString();
                        Us.OPDIDFK = dr["OPDIDFK"].ToString();

                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.PatientType = dr["PatientType"].ToString(); // OBS Or Gynae
                        Us.StayType = dr["StayType"].ToString(); // Full Stay,Short Stay
                        Us.DoctorID = dr["DoctorID"].ToString();
                        Us.OBSBookNo = dr["BookNoFK"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        #region Dates
                        if (!string.IsNullOrEmpty(dr["DOA"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DOA"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["DOASystem"].ToString()))
                            Us.DOASystem = Convert.ToDateTime(dr["DOASystem"].ToString()).ToString("dd-MM-yyyy");

                        #endregion 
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
                el.Title = "IPD Patient List On Date & UserName";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response DischargeListOnDateAndTimeWiseListOfIPDPatients(IPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                if (string.IsNullOrEmpty(UserName_Dates.DOA) || string.IsNullOrEmpty(UserName_Dates.DOASystem))
                {
                    rp.Message = "Some Params Missing Check:  DOA & DOASystem";
                    return rp;
                }


                List<IPDData> UList = new List<IPDData>();
                SqlParameter[] param = {

                                            new SqlParameter("@dFrom", UserName_Dates.DOA),
                                            new SqlParameter("@dTo", UserName_Dates.DOASystem)

                                       };
                // Both Gynea & BBS
                string qr = "select IPDID, PatientName, Age, AgeUnit, Gender, Address, Parentage, MobileNo, DOA, DOASystem, AdmissionTime, DOD, DODSystem, DODTime, UnitIDFK, PatientType, IsDischarged, DischargeRemarks, DischargedBy, CauseOfDeath, DischargedType, DateOfDeath, TimeOfDeath, DeliveryDate, DeliveryTime, IsMLC, StayType, BookNoFK, BabyGender, UserName, AadhaarNo, ABHANo, MRDNo, OPDIDFK, District, FYear, SystemYear, SystemMonth, DoctorID,TAmount,MLCRemarks,IsEmergency from IPDPATIENTS where DOD between @dFrom and @dTo and PatientType in (1,2) and IsDischarged=1  order by MRDNo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        IPDData Us = new IPDData();
                        Us.IPDID = dr["IPDID"].ToString();
                        Us.MRDNo = dr["MRDNo"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();

                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.AdmissionTime = dr["AdmissionTime"].ToString();
                        Us.OPDIDFK = dr["OPDIDFK"].ToString();

                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.PatientType = dr["PatientType"].ToString(); // OBS Or Gynae
                        Us.StayType = dr["StayType"].ToString(); // Full Stay,Short Stay
                        Us.DoctorID = dr["DoctorID"].ToString();
                        Us.OBSBookNo = dr["BookNoFK"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();
                        Us.DischargeRemarks = dr["DischargeRemarks"].ToString();


                        #region Dates
                        if (!string.IsNullOrEmpty(dr["DOA"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DOA"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["DOD"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DOD"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["DeliveryDate"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DeliveryDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["DOASystem"].ToString()))
                            Us.DOASystem = Convert.ToDateTime(dr["DOASystem"].ToString()).ToString("dd-MM-yyyy");

                        #endregion 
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
                el.Title = "IPD Patient List On Date & UserName";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }
        public static Response SearchPatientOnMRDNo(string MRDNo)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                if (string.IsNullOrEmpty(MRDNo) || MRDNo.Length>99999999 || MRDNo.Length<1)
                {
                    rp.Message = "Invalid MRD No. !";
                    return rp;
                }


                List<IPDData> UList = new List<IPDData>();
                IPDData Us = new IPDData();
                SqlParameter[] param = {
                                            new SqlParameter("@MRDNo", MRDNo)
                                            

                                       };
                string qr = "select IPDID, PatientName, Age, AgeUnit, Gender, Address, Parentage, MobileNo, DOA, DOASystem, AdmissionTime, DOD, DODSystem, DODTime, UnitIDFK, PatientType, IsDischarged, DischargeRemarks, DischargedBy, CauseOfDeath, DischargedType, DateOfDeath, TimeOfDeath, DeliveryDate, DeliveryTime,DeliveryType,DischargedType,BabyGender,DischargedBy, IsMLC, StayType, BookNoFK, BabyGender, UserName, AadhaarNo, ABHANo, MRDNo, OPDIDFK, District, FYear, SystemYear, SystemMonth, DoctorID,TAmount,MLCRemarks,IsEmergency from IPDPATIENTS where MRDNo=@MRDNo ";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    
                        
                        Us.IPDID = dr["IPDID"].ToString();
                        Us.MRDNo = dr["MRDNo"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();

                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.AdmissionTime = dr["AdmissionTime"].ToString();
                        Us.OPDIDFK = dr["OPDIDFK"].ToString();

                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.DeliveryTime = dr["DeliveryTime"].ToString();
                        Us.DeliveryType = dr["DeliveryType"].ToString();
                        Us.DischargedType = dr["DischargedType"].ToString();
                        Us.BabyGender = dr["BabyGender"].ToString();
                        Us.DischargedBy = dr["DischargedBy"].ToString();

                        Us.DODTime = dr["DODTime"].ToString();

                    if (dr["PatientType"].ToString() == "1")
                    {
                        Us.PatientType = "OBS/ANC"; // OBS 
                    }
                    else
                    { Us.PatientType = "Gynae"; }

                    if (dr["IsDischarged"].ToString() == "1")
                    {
                        Us.IsDischarged = "Yes"; 
                    }
                    else
                    { Us.IsDischarged = "No"; }

                    Us.StayType = dr["StayType"].ToString(); // Full Stay,Short Stay
                        Us.DoctorID = dr["DoctorID"].ToString();
                        Us.OBSBookNo = dr["BookNoFK"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        #region Dates
                        if (!string.IsNullOrEmpty(dr["DOA"].ToString()))
                            Us.DOA = Convert.ToDateTime(dr["DOA"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["DOD"].ToString()))
                        Us.DOD = Convert.ToDateTime(dr["DOD"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["DOD"].ToString()))
                        Us.DOD = Convert.ToDateTime(dr["DOD"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["DOASystem"].ToString()))
                            Us.DOASystem = Convert.ToDateTime(dr["DOASystem"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["DeliveryDate"].ToString()))
                        Us.DeliveryDate = Convert.ToDateTime(dr["DeliveryDate"].ToString()).ToString("dd-MM-yyyy");

                    #endregion
                    //  Get MasterPageIDs &PageIDs of the User Assigned




                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (!string.IsNullOrEmpty(Us.IPDID))
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = Us;
                }
                else
                {
                    rp.Message = "No Data Found! Please check the MRD No.";
                    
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
                el.Title = "Search By MRD No";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }
        #endregion

        #region DISCHARGE OBS(ANC)/Gaynea PATIENT
        public static Response DISCHARGE_OBSIPDPatientPatient(IPDData ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Action Failed!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.MRDNo) || string.IsNullOrEmpty(ipd.IPDID) || string.IsNullOrEmpty(ipd.DischargedBy) || string.IsNullOrEmpty(ipd.DischargeRemarks) || string.IsNullOrEmpty(ipd.DischargedType) || string.IsNullOrEmpty(ipd.BabyGender) || string.IsNullOrEmpty(ipd.DeliveryDate) || string.IsNullOrEmpty(ipd.DeliveryTime) || string.IsNullOrEmpty(ipd.DOD))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }



                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@IPDID",ipd.IPDID),
                            new SqlParameter ("@MRDNo",ipd.MRDNo),
                            new SqlParameter ("@DischargedBy",ipd.DischargedBy),
                            new SqlParameter ("@DischargeRemarks",ipd.DischargeRemarks),
                            
                            new SqlParameter ("@BabyGender",ipd.BabyGender),
                            new SqlParameter ("@DeliveryDate",ipd.DeliveryDate),
                            new SqlParameter ("@DeliveryTime",ipd.DeliveryTime),
                            new SqlParameter ("@DeliveryType",ipd.DeliveryType),

                            new SqlParameter ("@IsDischarged","1"),
                            new SqlParameter ("@DischargedType",ipd.DischargedType),
                            new SqlParameter ("@DOD",ipd.DOD),
                            new SqlParameter ("@DODSystem",DateTime.Now),// Date & Time
                            
                       
                            // Incase death
                            new SqlParameter ("@IsDeath",ipd.IsDeath),
                            new SqlParameter ("@CauseOfDeath",ipd.CauseOfDeath),
                            new SqlParameter ("@DateOfDeath",ipd.DateOfDeath), 
                            new SqlParameter ("@TimeOfDeath",ipd.TimeOfDeath),
                          
                          






                  };
                 string qrupdate = "update IPDPatients set DischargedBy=@DischargedBy ,DischargeRemarks=@DischargeRemarks,BabyGender=@BabyGender,DeliveryDate=@DeliveryDate,DeliveryTime=@DeliveryTime,IsDischarged=@IsDischarged,DischargedType=@DischargedType,DOD=@DOD,DODSystem=@DODSystem where IPDID=@IPDID and MRDNo=@MRDNo" ;

                if(ipd.IsDeath=="1")
                {
                    qrupdate = "update IPDPatients set DischargedBy=@DischargedBy ,DischargeRemarks=@DischargeRemarks,BabyGender=@BabyGender,DeliveryDate=@DeliveryDate,DeliveryTime=@DeliveryTime,IsDischarged=@IsDischarged,DischargedType=@DischargedType,DeliveryType=@DeliveryType,DOD=@DOD,DODSystem=@DODSystem,IsDeath=@IsDeath,CauseOfDeath=@CauseOfDeath,DateOfDeath=@DateOfDeath ,TimeOfDeath=@TimeOfDeath where IPDID=@IPDID and MRDNo=@MRDNo";
                }
              

                
                    int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrupdate, AdUPARA);
                    if (ds > 0)
                    {
                    rp.Message = "Patient Discharged Successfully";
                    rp.Status = 1;

                    }
                    else
                    {

                    rp.Message = "Patient Aleary Discharged! Or Invalid Data";
                    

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
                el.Title = "IPD OBS Discharge";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        public static Response DISCHARGE_GyneIPDPatientPatient(IPDData ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Action Failed!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.MRDNo) || string.IsNullOrEmpty(ipd.IPDID) || string.IsNullOrEmpty(ipd.DischargedBy) || string.IsNullOrEmpty(ipd.DischargeRemarks) || string.IsNullOrEmpty(ipd.DischargedType)  || string.IsNullOrEmpty(ipd.DOD))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }



                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@IPDID",ipd.IPDID),
                            new SqlParameter ("@MRDNo",ipd.MRDNo),
                            new SqlParameter ("@DischargedBy",ipd.DischargedBy),
                            new SqlParameter ("@DischargeRemarks",ipd.DischargeRemarks),

                          

                            new SqlParameter ("@IsDischarged","1"),
                            new SqlParameter ("@DischargedType",ipd.DischargedType),
                            new SqlParameter ("@DOD",ipd.DOD),
                            new SqlParameter ("@DODSystem",DateTime.Now),// Date & Time
                            
                       
                            // Incase death
                            new SqlParameter ("@IsDeath",ipd.IsDeath),
                            new SqlParameter ("@CauseOfDeath",ipd.CauseOfDeath),
                            new SqlParameter ("@DateOfDeath",ipd.DateOfDeath),
                            new SqlParameter ("@TimeOfDeath",ipd.TimeOfDeath),








                  };
                string qrupdate = "update IPDPatients set DischargedBy=@DischargedBy ,DischargeRemarks=@DischargeRemarks,IsDischarged=@IsDischarged,DischargedType=@DischargedType,DOD=@DOD,DODSystem=@DODSystem where IPDID=@IPDID and MRDNo=@MRDNo";

                if (ipd.IsDeath == "1")
                {
                    qrupdate = "update IPDPatients set DischargedBy=@DischargedBy ,DischargeRemarks=@DischargeRemarks,IsDischarged=@IsDischarged,DischargedType=@DischargedType,DOD=@DOD,DODSystem=@DODSystem,IsDeath=@IsDeath,CauseOfDeath=@CauseOfDeath,DateOfDeath=@DateOfDeath ,TimeOfDeath=@TimeOfDeath where IPDID=@IPDID and MRDNo=@MRDNo";
                }



                int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrupdate, AdUPARA);
                if (ds > 0)
                {
                    rp.Message = "Patient Discharged Successfully";
                    rp.Status = 1;

                }
                else
                {

                    rp.Message = "Patient Aleary Discharged! Or Invalid Data";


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
                el.Title = "IPD Gyne Discharge";
                el.PageName = "IPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        #endregion
    }
}
