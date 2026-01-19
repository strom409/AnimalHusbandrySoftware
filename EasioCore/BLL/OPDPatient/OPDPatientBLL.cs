using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using Microsoft.Ajax.Utilities;

namespace EasioCore
{
    public class OPDPatientBLL
    {
        #region Add New OPD Patient 
        public static Response AddNewOPDPatient(OPDData opd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "OPD Registration Failed!" };

            try
            {
               if(string.IsNullOrEmpty(opd.PatientName) || string.IsNullOrEmpty(opd.MobileNo) || string.IsNullOrEmpty(opd.Address) || string.IsNullOrEmpty(opd.DateOfRegistration) || string.IsNullOrEmpty(opd.UserName) || string.IsNullOrEmpty(opd.UnitID) || string.IsNullOrEmpty(opd.Parentage) || string.IsNullOrEmpty(opd.District) || string.IsNullOrEmpty(opd.DoctorID) || string.IsNullOrEmpty(opd.OPDTypeIDFK) || string.IsNullOrEmpty(opd.IsEmergency) || string.IsNullOrEmpty(opd.IsFollowup) || string.IsNullOrEmpty(opd.IsMLC) || string.IsNullOrEmpty(opd.TAmount))
                {
                    rp.Message = "Some Params missing!";
                    return rp;
                }

                
                SqlParameter[] AdUPARA =
                  {
                                  
                            

                            new SqlParameter ("@PatientName",opd.PatientName),
                            new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK),
                            new SqlParameter ("@Age",opd.Age),
                            new SqlParameter ("@AgeUnit",opd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                            new SqlParameter ("@Gender",opd.Gender),
                            new SqlParameter ("@Address",opd.Address),
                            new SqlParameter ("@MobileNo",opd.MobileNo),
                            new SqlParameter ("@PhoneNo",opd.PhoneNo),
                            new SqlParameter ("@DateOfRegistration",opd.DateOfRegistration),
                            new SqlParameter ("@UserName",opd.UserName),
                            new SqlParameter ("@PatientCategory",opd.PatientCategory),
                            new SqlParameter ("@UnitID",opd.UnitID),
                            new SqlParameter ("@FYear",opd.FYear),
                            new SqlParameter ("@SystemYear",opd.SystemYear),
                            new SqlParameter ("@SystemMonth",opd.SystemMonth),
                            new SqlParameter ("@DoctorID",opd.DoctorID),
                            new SqlParameter ("@RegTime",opd.RegTime),
                            new SqlParameter ("@Parentage",opd.Parentage),
                            
                            new SqlParameter ("@ABHANo",opd.ABHANo),
                            new SqlParameter ("@SystemTime",DateTime.Now), // Date & Time
                            new SqlParameter ("@OBSBookNo",opd.OBSBookNo),
                            new SqlParameter ("@District",opd.District)
                            
                           
                            
                            


                  };
                string qrdup = "select count(PatientID) as val from Patients where PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DateOfRegistration=@DateOfRegistration AND UnitID=@UnitID"; 

                string qrInsert = "insert into Patients(PatientName,Age,Gender,Address,MobileNo,PhoneNo,DateOfRegistration,UserName,PatientCategory,UnitID,FYear,SystemYear,SystemMonth,AgeUnit,DoctorID,RegTime,Parentage,AadhaarNo,ABHANo,SystemTime,OBSBookNo,District) values (@PatientName,@Age,@Gender,@Address,@MobileNo,@PhoneNo,@DateOfRegistration,@UserName,@PatientCategory,@UnitID,@FYear,@SystemYear,@SystemMonth,@AgeUnit,@DoctorID,@RegTime,@Parentage,@AadhaarNo,@ABHANo,@SystemTime,@OBSBookNo,@District);" +
                    "SELECT isnull(max(PatientID),0) as PatientID FROM Patients where  PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DateOfRegistration=@DateOfRegistration AND UnitID=@UnitID and UserName=@UserName";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qrdup, AdUPARA);

                if (dup == 0)
                {
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds.Tables.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        if (!string.IsNullOrEmpty( dr["PatientID"].ToString()))
                        {
                            string PIDFK = dr["PatientID"].ToString();
                            string OPDNo  ="1";
                            string TokenNo = "1";
                            string UID = "1";

                            #region Generate Token 
                            string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration";
                            TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sqlToken,AdUPARA).Tables[0].Rows[0][0].ToString();
                            if(string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                            {
                                rp.Message = "Token No. not created!";
                                return rp;
                            }
                            int Tk = int.Parse(TokenNo);
                            TokenNo = (++Tk).ToString();
                            #endregion

                            #region Generate OPD  as per OPDType [Different Series for Gyne & OBS]
                            string sqlOPDNo = "select isnull (MAX(OPDNo),0) as OPDNo from OPDPatients where   OPDTypeIDFK=@OPDTypeIDFK";
                            OPDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlOPDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                            if (string.IsNullOrWhiteSpace(OPDNo) || string.IsNullOrEmpty(OPDNo))
                            {
                                rp.Message = "OPD No. not created!";
                                return rp;
                            }
                            Int64 OPDNUMBER = Int64.Parse(OPDNo);
                            OPDNo = (++OPDNUMBER).ToString();
                            #endregion

                            #region PARAMS

                            var OPDID = Guid.NewGuid();

                            SqlParameter[] OPDParams =
                                                      {

                                                                new SqlParameter ("@OPDID",OPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@PIDFK",PIDFK), // PK of Patient Table
                                                                new SqlParameter ("@OPDNo",OPDNo), // OPD No As per OPD Types
                                                                new SqlParameter ("@UID",UID), // UID
                                                                new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK), // UID

                                                                new SqlParameter ("@PatientName",opd.PatientName),
                                                                new SqlParameter ("@Age",opd.Age),
                                                                new SqlParameter ("@AgeUnit",opd.AgeUnit),
                                                                new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                                                                new SqlParameter ("@Gender",opd.Gender),
                                                                new SqlParameter ("@Address",opd.Address),
                                                                new SqlParameter ("@MobileNo",opd.MobileNo),
                                                                new SqlParameter ("@PhoneNo",opd.PhoneNo),
                                                                new SqlParameter ("@RDate",opd.DateOfRegistration),
                                                                new SqlParameter ("@UserName",opd.UserName),
                                                                new SqlParameter ("@PatientCategory",opd.PatientCategory),
                                                                new SqlParameter ("@UnitIDFK",opd.UnitID),
                                                                new SqlParameter ("@FYear",opd.FYear),
                                                                new SqlParameter ("@SystemYear",opd.SystemYear),
                                                                new SqlParameter ("@SystemMonth",opd.SystemMonth),
                                                                new SqlParameter ("@DoctorID",opd.DoctorID),
                                                                new SqlParameter ("@RTime",opd.RegTime),
                                                                new SqlParameter ("@Parentage",opd.Parentage),

                                                                new SqlParameter ("@ABHANo",opd.ABHANo),
                                                                new SqlParameter ("@STime",DateTime.Now),
                                                                new SqlParameter ("@OBSBookNo",opd.OBSBookNo),

                                                                new SqlParameter ("@IsMLC",opd.IsMLC),
                                                                new SqlParameter ("@MLCRemarks",opd.MLCRemarks),
                                                                
                                                                new SqlParameter ("@TokenNo",TokenNo),
                                                                new SqlParameter ("@CabinNo",opd.CabinNo),
                                                                new SqlParameter ("@IsFollowup",opd.IsFollowup),
                                                                new SqlParameter ("@RefferedFrom",opd.RefferedFrom),
                                                                new SqlParameter ("@IsEmergency",opd.IsEmergency),
                                                                new SqlParameter ("@TSNo",opd.TSNo),
                                                                new SqlParameter ("@TAmount",opd.TAmount)


                                                      };
                            #endregion



                            string OPDPatient = "insert into OPDPatients (OPDID,PIDFK,UID,OPDNo,IsFollowup,UnitIDFK,OPDTypeIDFK,IsMLC,MLCRemarks,CabinNo,RefferedFrom,RDate,RTime,STime,IsDeleted,UserName,TokenNo,DrIDFK,IsEmergency,TSNo,TAmount) values (@OPDID,@PIDFK,@UID,@OPDNo,@IsFollowup,@UnitIDFK,@OPDTypeIDFK,@IsMLC,@MLCRemarks,@CabinNo,@RefferedFrom,@RDate,@RTime,@STime,0,@UserName,@TokenNo,@DoctorID,@IsEmergency,@TSNo,@TAmount)";
                            int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,OPDPatient,OPDParams);

                            if(x > 0)
                            {
                                opd.UID = UID;
                                opd.OPDNo = OPDNo;
                                opd.TokenNo= TokenNo;
                                opd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(opd.UnitID); // GET UINT NAME AND DAY NAME FOR TICKET
                                opd.DoctorID = DoctorBLL.GetDrNameOnDID(opd.DoctorID); // GET Dr Title & Name
                                
                                rp.Message = "Patient Registration successfully";
                                rp.Status = 1;
                                rp.ResponseData= opd;
                            }
                           else
                            {
                                rp.Message = "OPD Entry Failed!";
                            }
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
                rp.Message = "Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "OPD Patient Entry";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }

        public static Response AddNewOBSOPDPatient(OPDData opd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "OBS OPD Registration Failed!" };

            try
            {
                if (string.IsNullOrEmpty(opd.PatientName) || string.IsNullOrEmpty(opd.MobileNo) || string.IsNullOrEmpty(opd.Address) || string.IsNullOrEmpty(opd.DateOfRegistration) || string.IsNullOrEmpty(opd.UserName) || string.IsNullOrEmpty(opd.UnitID) || string.IsNullOrEmpty(opd.Parentage) || string.IsNullOrEmpty(opd.District) || string.IsNullOrEmpty(opd.DoctorID) || string.IsNullOrEmpty(opd.OPDTypeIDFK)  || string.IsNullOrEmpty(opd.IsEmergency) || string.IsNullOrEmpty(opd.IsFollowup) || string.IsNullOrEmpty(opd.IsMLC))
                {
                    rp.Message = "Some Params missing!";
                    return rp;
                }

                if(opd.OBSBookNo.Length<2 && opd.IsEmergency=="0")
                {
                    rp.Message = "Invalid Book Number!";
                    rp.Error = opd.OBSBookNo;
                    return rp;
                }

                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@PatientName",opd.PatientName.Trim()),
                            new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK),
                            new SqlParameter ("@Age",opd.Age),
                            new SqlParameter ("@AgeUnit",opd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                            new SqlParameter ("@Gender",opd.Gender),
                            new SqlParameter ("@Address",opd.Address),
                            new SqlParameter ("@MobileNo",opd.MobileNo),
                            new SqlParameter ("@PhoneNo",opd.PhoneNo),
                            new SqlParameter ("@DateOfRegistration",opd.DateOfRegistration),
                            new SqlParameter ("@UserName",opd.UserName),
                            new SqlParameter ("@PatientCategory",opd.PatientCategory),
                            new SqlParameter ("@UnitID",opd.UnitID),
                            new SqlParameter ("@FYear",opd.FYear),
                            new SqlParameter ("@SystemYear",opd.SystemYear),
                            new SqlParameter ("@SystemMonth",opd.SystemMonth),
                            new SqlParameter ("@DoctorID",opd.DoctorID),
                            new SqlParameter ("@RegTime",opd.RegTime),
                            new SqlParameter ("@Parentage",opd.Parentage),

                            new SqlParameter ("@ABHANo",opd.ABHANo),
                            new SqlParameter ("@SystemTime",DateTime.Now),
                            new SqlParameter ("@OBSBookNo",opd.OBSBookNo),
                            new SqlParameter ("@District",opd.District)
                           
                            



                  };
                string qrdup = "select count(PatientID) as val from Patients where PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DateOfRegistration=@DateOfRegistration AND UnitID=@UnitID  ";

                string qrInsert = "insert into Patients(PatientName,Age,Gender,Address,MobileNo,PhoneNo,DateOfRegistration,UserName,PatientCategory,UnitID,FYear,SystemYear,SystemMonth,AgeUnit,DoctorID,RegTime,Parentage,AadhaarNo,ABHANo,SystemTime,OBSBookNo,District) values (@PatientName,@Age,@Gender,@Address,@MobileNo,@PhoneNo,@DateOfRegistration,@UserName,@PatientCategory,@UnitID,@FYear,@SystemYear,@SystemMonth,@AgeUnit,@DoctorID,@RegTime,@Parentage,@AadhaarNo,@ABHANo,@SystemTime,@OBSBookNo,@District);" +
                    "SELECT isnull(max(PatientID),0) as PatientID FROM Patients where  PatientName=@PatientName and MobileNo=@MobileNo and Parentage=@Parentage and DateOfRegistration=@DateOfRegistration AND UnitID=@UnitID and UserName=@UserName";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qrdup, AdUPARA);

                if (dup == 0)
                {
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds.Tables.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        if (!string.IsNullOrEmpty(dr["PatientID"].ToString()))
                        {
                            string PIDFK = dr["PatientID"].ToString();
                            string OPDNo = "1";
                            string TokenNo = "1";
                            string UID = "1";

                            #region Generate Token 
                            string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration";
                            TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlToken, AdUPARA).Tables[0].Rows[0][0].ToString();
                            if (string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                            {
                                rp.Message = "Token No. not created!";
                                return rp;
                            }
                            int Tk = int.Parse(TokenNo);
                            TokenNo = (++Tk).ToString();
                            #endregion

                            #region Generate OPD  as per OPDType [Different Series for Gyne & OBS]
                            string sqlOPDNo = "select isnull (MAX(OPDNo),0) as OPDNo from OPDPatients where   OPDTypeIDFK=@OPDTypeIDFK";
                            OPDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlOPDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                            if (string.IsNullOrWhiteSpace(OPDNo) || string.IsNullOrEmpty(OPDNo))
                            {
                                rp.Message = "OPD No. not created!";
                                return rp;
                            }
                            Int64 OPDNUMBER = Int64.Parse(OPDNo);
                            OPDNo = (++OPDNUMBER).ToString();
                            #endregion

                            #region PARAMS

                            var OPDID = Guid.NewGuid();

                            SqlParameter[] OPDParams =
                                                      {

                                                                new SqlParameter ("@OPDID",OPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@PIDFK",PIDFK), // PK of Patient Table
                                                                new SqlParameter ("@OPDNo",OPDNo), // OPD No As per OPD Types
                                                                new SqlParameter ("@UID",UID), // UID
                                                                new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK), // UID

                                                                new SqlParameter ("@PatientName",opd.PatientName),
                                                                new SqlParameter ("@Age",opd.Age),
                                                                new SqlParameter ("@AgeUnit",opd.AgeUnit),
                                                                new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                                                                new SqlParameter ("@Gender",opd.Gender),
                                                                new SqlParameter ("@Address",opd.Address),
                                                                new SqlParameter ("@MobileNo",opd.MobileNo),
                                                                new SqlParameter ("@PhoneNo",opd.PhoneNo),
                                                                new SqlParameter ("@RDate",opd.DateOfRegistration),
                                                                new SqlParameter ("@UserName",opd.UserName),
                                                                new SqlParameter ("@PatientCategory",opd.PatientCategory),
                                                                new SqlParameter ("@UnitIDFK",opd.UnitID),
                                                                new SqlParameter ("@FYear",opd.FYear),
                                                                new SqlParameter ("@SystemYear",opd.SystemYear),
                                                                new SqlParameter ("@SystemMonth",opd.SystemMonth),
                                                                new SqlParameter ("@DoctorID",opd.DoctorID),
                                                                new SqlParameter ("@RTime",opd.RegTime),
                                                                new SqlParameter ("@Parentage",opd.Parentage),

                                                                new SqlParameter ("@ABHANo",opd.ABHANo),
                                                                new SqlParameter ("@STime",DateTime.Now),
                                                                new SqlParameter ("@OBSBookNo",opd.OBSBookNo),

                                                                new SqlParameter ("@IsMLC",opd.IsMLC),
                                                                new SqlParameter ("@MLCRemarks",opd.MLCRemarks),

                                                                new SqlParameter ("@TokenNo",TokenNo),
                                                                new SqlParameter ("@CabinNo",opd.CabinNo),
                                                                new SqlParameter ("@IsFollowup",opd.IsFollowup),
                                                                new SqlParameter ("@RefferedFrom",opd.RefferedFrom),
                                                                new SqlParameter ("@IsEmergency",opd.IsEmergency),
                                                                new SqlParameter ("@TSNo",opd.TSNo),



                                                      };
                            #endregion



                            string OPDPatient = "insert into OPDPatients (OPDID,PIDFK,UID,OPDNo,IsFollowup,UnitIDFK,OPDTypeIDFK,IsMLC,MLCRemarks,CabinNo,RefferedFrom,RDate,RTime,STime,IsDeleted,UserName,TokenNo,DrIDFK,IsEmergency,TSNo) values (@OPDID,@PIDFK,@UID,@OPDNo,@IsFollowup,@UnitIDFK,@OPDTypeIDFK,@IsMLC,@MLCRemarks,@CabinNo,@RefferedFrom,@RDate,@RTime,@STime,0,@UserName,@TokenNo,@DoctorID,@IsEmergency,@TSNo)";
                            int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, OPDPatient, OPDParams);

                            if (x > 0)
                            {
                                opd.UID = UID;
                                opd.OPDNo = OPDNo;
                                opd.TokenNo = TokenNo;
                                opd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(opd.UnitID); // GET UINT NAME AND DAY NAME FOR TICKET
                                opd.DoctorID = DoctorBLL.GetDrNameOnDID(opd.DoctorID); // GET Dr Title & Name
                                rp.Message = "Patient Registration successfully";
                                rp.Status = 1;
                                rp.ResponseData = opd;
                            }
                            else
                            {
                                rp.Message = "OPD Entry Failed!";
                            }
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
                rp.Message = "Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "OBS OPD Patient Entry";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }

        public static Response AddFollowUPOBSOPDPatient(OPDData opd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "OBS OPD Registration Failed!" };

            try
            {
                if (string.IsNullOrEmpty(opd.PatientID) || string.IsNullOrEmpty(opd.DateOfRegistration) || string.IsNullOrEmpty(opd.UserName) || string.IsNullOrEmpty(opd.UnitID) ||  string.IsNullOrEmpty(opd.DoctorID) || string.IsNullOrEmpty(opd.OPDTypeIDFK) || string.IsNullOrEmpty(opd.OBSBookNo) || string.IsNullOrEmpty(opd.IsEmergency) || string.IsNullOrEmpty(opd.IsFollowup) || string.IsNullOrEmpty(opd.IsMLC)
                    || string.IsNullOrEmpty(opd.TSNo))
                {
                    rp.Message = "Some Params missing!";
                    return rp;
                }


                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@PatientName",opd.PatientName),
                            new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK),
                            new SqlParameter ("@Age",opd.Age),
                            new SqlParameter ("@AgeUnit",opd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                            new SqlParameter ("@Gender",opd.Gender),
                            new SqlParameter ("@Address",opd.Address),
                            new SqlParameter ("@MobileNo",opd.MobileNo),
                            new SqlParameter ("@PhoneNo",opd.PhoneNo),
                            new SqlParameter ("@DateOfRegistration",opd.DateOfRegistration),
                            new SqlParameter ("@UserName",opd.UserName),
                            new SqlParameter ("@PatientCategory",opd.PatientCategory),
                            new SqlParameter ("@UnitID",opd.UnitID),
                            new SqlParameter ("@FYear",opd.FYear),
                            new SqlParameter ("@SystemYear",opd.SystemYear),
                            new SqlParameter ("@SystemMonth",opd.SystemMonth),
                            new SqlParameter ("@DoctorID",opd.DoctorID),
                            new SqlParameter ("@RegTime",opd.RegTime),
                            new SqlParameter ("@Parentage",opd.Parentage),

                            new SqlParameter ("@ABHANo",opd.ABHANo),
                            new SqlParameter ("@SystemTime",DateTime.Now),
                            new SqlParameter ("@OBSBookNo",opd.OBSBookNo),
                            new SqlParameter ("@District",opd.District),
                            new SqlParameter ("@PIDFK",opd.PatientID),
                          





                  };

                // Compulsory to check Duplicate Entry in OPDPatients Table 
                string qrdup = "select count(OPDID) as val from OPDPatients where PIDFK=@PIDFK and RDate=@DateOfRegistration and OPDTypeIDFK=@OPDTypeIDFK";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qrdup, AdUPARA);
                if (dup > 0) 
                {
                    rp.Message = "Duplicate Patient Entry Not Allowed!";
                    return rp;
                }

                string PIDFK = opd.PatientID;
                string OPDNo = "1";
                string TokenNo = "1";
                string UID = "1";

                #region Generate Token 
                string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration and OPDTypeIDFK=@OPDTypeIDFK";
                TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlToken, AdUPARA).Tables[0].Rows[0][0].ToString();
                if (string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                {
                    rp.Message = "Token No. not created!";
                    return rp;
                }
                int Tk = int.Parse(TokenNo);
                TokenNo = (++Tk).ToString();
                #endregion

                #region Generate OPD  as per OPDType [Different Series for Gyne & OBS]
                string sqlOPDNo = "select isnull (MAX(OPDNo),0) as OPDNo from OPDPatients where   OPDTypeIDFK=@OPDTypeIDFK";
                OPDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlOPDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                if (string.IsNullOrWhiteSpace(OPDNo) || string.IsNullOrEmpty(OPDNo))
                {
                    rp.Message = "OPD No. not created!";
                    return rp;
                }
                Int64 OPDNUMBER = Int64.Parse(OPDNo);
                OPDNo = (++OPDNUMBER).ToString();
                #endregion

                #region PARAMS

                var OPDID = Guid.NewGuid();

                SqlParameter[] OPDParams =
                                          {

                                                                new SqlParameter ("@OPDID",OPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@PIDFK",PIDFK), // PK of Patient Table
                                                                new SqlParameter ("@OPDNo",OPDNo), // OPD No As per OPD Types
                                                                new SqlParameter ("@UID",UID), // UID
                                                                new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK), // UID

                                                                new SqlParameter ("@PatientName",opd.PatientName),
                                                                new SqlParameter ("@Age",opd.Age),
                                                                new SqlParameter ("@AgeUnit",opd.AgeUnit),
                                                                new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                                                                new SqlParameter ("@Gender",opd.Gender),
                                                                new SqlParameter ("@Address",opd.Address),
                                                                new SqlParameter ("@MobileNo",opd.MobileNo),
                                                                new SqlParameter ("@PhoneNo",opd.PhoneNo),
                                                                new SqlParameter ("@RDate",opd.DateOfRegistration),
                                                                new SqlParameter ("@UserName",opd.UserName),
                                                                new SqlParameter ("@PatientCategory",opd.PatientCategory),
                                                                new SqlParameter ("@UnitIDFK",opd.UnitID),
                                                                new SqlParameter ("@FYear",opd.FYear),
                                                                new SqlParameter ("@SystemYear",opd.SystemYear),
                                                                new SqlParameter ("@SystemMonth",opd.SystemMonth),
                                                                new SqlParameter ("@DoctorID",opd.DoctorID),
                                                                new SqlParameter ("@RTime",opd.RegTime),
                                                                new SqlParameter ("@Parentage",opd.Parentage),

                                                                new SqlParameter ("@ABHANo",opd.ABHANo),
                                                                new SqlParameter ("@STime",DateTime.Now),
                                                                new SqlParameter ("@OBSBookNo",opd.OBSBookNo),

                                                                new SqlParameter ("@IsMLC",opd.IsMLC),
                                                                new SqlParameter ("@MLCRemarks",opd.MLCRemarks),

                                                                new SqlParameter ("@TokenNo",TokenNo),
                                                                new SqlParameter ("@CabinNo",opd.CabinNo),
                                                                new SqlParameter ("@IsFollowup",opd.IsFollowup),
                                                                new SqlParameter ("@RefferedFrom",opd.RefferedFrom),
                                                                new SqlParameter ("@IsEmergency",opd.IsEmergency),
                                                                new SqlParameter ("@TSNo",opd.TSNo),



                                                      };
                #endregion



                string OPDPatient = "insert into OPDPatients (OPDID,PIDFK,UID,OPDNo,IsFollowup,UnitIDFK,OPDTypeIDFK,IsMLC,MLCRemarks,CabinNo,RefferedFrom,RDate,RTime,STime,IsDeleted,UserName,TokenNo,DrIDFK,IsEmergency,TSNo) values (@OPDID,@PIDFK,@UID,@OPDNo,@IsFollowup,@UnitIDFK,@OPDTypeIDFK,@IsMLC,@MLCRemarks,@CabinNo,@RefferedFrom,@RDate,@RTime,@STime,0,@UserName,@TokenNo,@DoctorID,@IsEmergency,@TSNo)";
                int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, OPDPatient, OPDParams);

                if (x > 0)
                {
                    opd.UID = UID;
                    opd.OPDNo = OPDNo;
                    opd.TokenNo = TokenNo;
                    opd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(opd.UnitID); // GET UINT NAME AND DAY NAME FOR TICKET
                    opd.DoctorID = DoctorBLL.GetDrNameOnDID(opd.DoctorID); // GET Dr Title & Name
                    rp.Message = "Patient Registration successfully";
                    rp.Status = 1;
                    rp.ResponseData = opd;
                }
                else
                {
                    rp.Message = "OPD Entry Failed!";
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
                el.Title = "FollowUP OBS OPD Patient Entry";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }

        public static Response AddFollowUpGyneOPDPatient(OPDData opd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Gynea OPD Registration Failed!" };

            try
            {
                if (string.IsNullOrEmpty(opd.PatientID) || string.IsNullOrEmpty(opd.DateOfRegistration) || string.IsNullOrEmpty(opd.UserName) || string.IsNullOrEmpty(opd.UnitID) || string.IsNullOrEmpty(opd.DoctorID) || string.IsNullOrEmpty(opd.OPDTypeIDFK) || string.IsNullOrEmpty(opd.IsEmergency) || string.IsNullOrEmpty(opd.IsFollowup) || string.IsNullOrEmpty(opd.IsMLC)
                    || string.IsNullOrEmpty(opd.TSNo))
                {
                    rp.Message = "Some Params missing!";
                    return rp;
                }


                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@PatientName",opd.PatientName),
                            new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK),
                            new SqlParameter ("@Age",opd.Age),
                            new SqlParameter ("@AgeUnit",opd.AgeUnit),
                            new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                            new SqlParameter ("@Gender",opd.Gender),
                            new SqlParameter ("@Address",opd.Address),
                            new SqlParameter ("@MobileNo",opd.MobileNo),
                            new SqlParameter ("@PhoneNo",opd.PhoneNo),
                            new SqlParameter ("@DateOfRegistration",opd.DateOfRegistration),
                            new SqlParameter ("@UserName",opd.UserName),
                            new SqlParameter ("@PatientCategory",opd.PatientCategory),
                            new SqlParameter ("@UnitID",opd.UnitID),
                            new SqlParameter ("@FYear",opd.FYear),
                            new SqlParameter ("@SystemYear",opd.SystemYear),
                            new SqlParameter ("@SystemMonth",opd.SystemMonth),
                            new SqlParameter ("@DoctorID",opd.DoctorID),
                            new SqlParameter ("@RegTime",opd.RegTime),
                            new SqlParameter ("@Parentage",opd.Parentage),

                            new SqlParameter ("@ABHANo",opd.ABHANo),
                            new SqlParameter ("@SystemTime",DateTime.Now),
                            new SqlParameter ("@OBSBookNo",opd.OBSBookNo),
                            new SqlParameter ("@District",opd.District),
                            new SqlParameter ("@TAmount",opd.TAmount),
                            new SqlParameter ("@PIDFK",opd.PatientID),






                  };
                // Compulsory to check Duplicate Entry in OPDPatients Table 
                string qrdup = "select count(OPDID) as val from OPDPatients where PIDFK=@PIDFK and RDate=@DateOfRegistration and OPDTypeIDFK=@OPDTypeIDFK";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qrdup, AdUPARA);
                if (dup > 0)
                {
                    rp.Message = "Duplicate Patient Entry Not Allowed!";
                    return rp;
                }

                string PIDFK = opd.PatientID;
                string OPDNo = "1";
                string TokenNo = "1";
                string UID = "1";

                #region Generate Token 
                string sqlToken = "select isnull (MAX(TokenNo),0) as TokenNo from OPDPatients where UnitIDFK=@UnitID and RDate=@DateOfRegistration and OPDTypeIDFK=@OPDTypeIDFK";
                TokenNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlToken, AdUPARA).Tables[0].Rows[0][0].ToString();
                if (string.IsNullOrWhiteSpace(sqlToken) || string.IsNullOrEmpty(sqlToken))
                {
                    rp.Message = "Token No. not created!";
                    return rp;
                }
                int Tk = int.Parse(TokenNo);
                TokenNo = (++Tk).ToString();
                #endregion

                #region Generate OPD  as per OPDType [Different Series for Gyne & OBS]
                string sqlOPDNo = "select isnull (MAX(OPDNo),0) as OPDNo from OPDPatients where   OPDTypeIDFK=@OPDTypeIDFK";
                OPDNo = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sqlOPDNo, AdUPARA).Tables[0].Rows[0][0].ToString();
                if (string.IsNullOrWhiteSpace(OPDNo) || string.IsNullOrEmpty(OPDNo))
                {
                    rp.Message = "OPD No. not created!";
                    return rp;
                }
                Int64 OPDNUMBER = Int64.Parse(OPDNo);
                OPDNo = (++OPDNUMBER).ToString();
                #endregion

                #region PARAMS

                var OPDID = Guid.NewGuid();

                SqlParameter[] OPDParams =
                                          {

                                                                new SqlParameter ("@OPDID",OPDID), // Required for OPDPatient Table [PK]
                                                                new SqlParameter ("@PIDFK",PIDFK), // PK of Patient Table
                                                                new SqlParameter ("@OPDNo",OPDNo), // OPD No As per OPD Types
                                                                new SqlParameter ("@UID",UID), // UID
                                                                new SqlParameter ("@OPDTypeIDFK",opd.OPDTypeIDFK), // UID

                                                                new SqlParameter ("@PatientName",opd.PatientName),
                                                                new SqlParameter ("@Age",opd.Age),
                                                                new SqlParameter ("@AgeUnit",opd.AgeUnit),
                                                                new SqlParameter ("@AadhaarNo",opd.AadhaarNo),
                                                                new SqlParameter ("@Gender",opd.Gender),
                                                                new SqlParameter ("@Address",opd.Address),
                                                                new SqlParameter ("@MobileNo",opd.MobileNo),
                                                                new SqlParameter ("@PhoneNo",opd.PhoneNo),
                                                                new SqlParameter ("@RDate",opd.DateOfRegistration),
                                                                new SqlParameter ("@UserName",opd.UserName),
                                                                new SqlParameter ("@PatientCategory",opd.PatientCategory),
                                                                new SqlParameter ("@UnitIDFK",opd.UnitID),
                                                                new SqlParameter ("@FYear",opd.FYear),
                                                                new SqlParameter ("@SystemYear",opd.SystemYear),
                                                                new SqlParameter ("@SystemMonth",opd.SystemMonth),
                                                                new SqlParameter ("@DoctorID",opd.DoctorID),
                                                                new SqlParameter ("@RTime",opd.RegTime),
                                                                new SqlParameter ("@Parentage",opd.Parentage),

                                                                new SqlParameter ("@ABHANo",opd.ABHANo),
                                                                new SqlParameter ("@STime",DateTime.Now),
                                                                new SqlParameter ("@OBSBookNo",opd.OBSBookNo),

                                                                new SqlParameter ("@IsMLC",opd.IsMLC),
                                                                new SqlParameter ("@MLCRemarks",opd.MLCRemarks),

                                                                new SqlParameter ("@TokenNo",TokenNo),
                                                                new SqlParameter ("@CabinNo",opd.CabinNo),
                                                                new SqlParameter ("@IsFollowup",opd.IsFollowup),
                                                                new SqlParameter ("@RefferedFrom",opd.RefferedFrom),
                                                                new SqlParameter ("@IsEmergency",opd.IsEmergency),
                                                                new SqlParameter ("@TSNo",opd.TSNo),
                                                                new SqlParameter ("@TAmount",opd.TAmount),



                                                      };
                #endregion



                string OPDPatient = "insert into OPDPatients (OPDID,PIDFK,UID,OPDNo,IsFollowup,UnitIDFK,OPDTypeIDFK,IsMLC,MLCRemarks,CabinNo,RefferedFrom,RDate,RTime,STime,IsDeleted,UserName,TokenNo,DrIDFK,IsEmergency,TSNo,TAmount) values (@OPDID,@PIDFK,@UID,@OPDNo,@IsFollowup,@UnitIDFK,@OPDTypeIDFK,@IsMLC,@MLCRemarks,@CabinNo,@RefferedFrom,@RDate,@RTime,@STime,0,@UserName,@TokenNo,@DoctorID,@IsEmergency,@TSNo,@TAmount)";
                int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, OPDPatient, OPDParams);

                if (x > 0)
                {
                    opd.UID = UID;
                    opd.OPDNo = OPDNo;
                    opd.TokenNo = TokenNo;
                    opd.UnitIDFK = DrUnitBLL.GetUnitNameAndDayOnUinitNo(opd.UnitID); // GET UINT NAME AND DAY NAME FOR TICKET
                    opd.DoctorID = DoctorBLL.GetDrNameOnDID(opd.DoctorID); // GET Dr Title & Name
                    rp.Message = "Patient Registration successfully";
                    rp.Status = 1;
                    rp.ResponseData = opd;
                }
                else
                {
                    rp.Message = "OPD Entry Failed!";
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
                el.Title = "FollowUP OBS OPD Patient Entry";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        #endregion

        #region SEARCH  & GET Patient Details
        public static Response OPDListOfPatienstOnOBSBookNo(string OBSBookNo)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {


                List<OPDData> UList = new List<OPDData>();
                SqlParameter param = new SqlParameter("@OBSBookNo", OBSBookNo);
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,(select MAX(RDate) from OPDPatients where PIDFK=PatientID) as FUDate,(select max(OPDNo) from OPDPatients where PIDFK=PatientID) as OPDNo,(select max(RTime) from OPDPatients where PIDFK=PatientID) as RTime ,(select max(IsFollowup) from OPDPatients where PIDFK=PatientID) as IsFollowup,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(IsMLC) from OPDPatients where PIDFK=PatientID) as IsMLC,(select max(MLCRemarks) from OPDPatients where PIDFK=PatientID) as MLCRemarks,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(DrIDFK) from OPDPatients where PIDFK=PatientID) as DrIDFK,(select max(UnitIDFK) from OPDPatients where PIDFK=PatientID) as UnitIDFK,(select max(OPDTypeIDFK) from OPDPatients where PIDFK=PatientID) as OPDTypeIDFK from Patients where OBSBookNo=@OBSBookNo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();
                       
                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();



                        if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "Get OPD Patient List On OBS BookNo";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response OPDListOfPatienstOnMobileNo(string MobileNo)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {


                List<OPDData> UList = new List<OPDData>();
                SqlParameter param = new SqlParameter("@MobileNo", MobileNo);
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,(select MAX(RDate) from OPDPatients where PIDFK=PatientID) as FUDate,(select max(OPDNo) from OPDPatients where PIDFK=PatientID) as OPDNo,(select max(RTime) from OPDPatients where PIDFK=PatientID) as RTime ,(select max(IsFollowup) from OPDPatients where PIDFK=PatientID) as IsFollowup,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(IsMLC) from OPDPatients where PIDFK=PatientID) as IsMLC,(select max(MLCRemarks) from OPDPatients where PIDFK=PatientID) as MLCRemarks,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(DrIDFK) from OPDPatients where PIDFK=PatientID) as DrIDFK,(select max(UnitIDFK) from OPDPatients where PIDFK=PatientID) as UnitIDFK,(select max(OPDTypeIDFK) from OPDPatients where PIDFK=PatientID) as OPDTypeIDFK from Patients where MobileNo=@MobileNo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();


                        if(!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                        Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                      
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
                el.Title = "Get OPD Patient List On OBS BookNo";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response OPDPatienstDeatilsOnPatientID(string PatientID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {

                SqlParameter param = new SqlParameter("@PatientID", PatientID);
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,(select MAX(RDate) from OPDPatients where PIDFK=PatientID) as FUDate,(select max(OPDNo) from OPDPatients where PIDFK=PatientID) as OPDNo,(select max(RTime) from OPDPatients where PIDFK=PatientID) as RTime ,(select max(IsFollowup) from OPDPatients where PIDFK=PatientID) as IsFollowup,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(IsMLC) from OPDPatients where PIDFK=PatientID) as IsMLC,(select max(MLCRemarks) from OPDPatients where PIDFK=PatientID) as MLCRemarks,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(DrIDFK) from OPDPatients where PIDFK=PatientID) as DrIDFK,(select max(OPDTypeIDFK) from OPDPatients where PIDFK=PatientID) as OPDTypeIDFK,(select max(UnitIDFK) from OPDPatients where PIDFK=PatientID) as UnitIDFK from Patients where PatientID=@PatientID";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);
                OPDData Us = new OPDData();
                if (ds.Tables[0].Rows.Count > 0)
                {
                   
                        DataRow dr = ds.Tables[0].Rows[0];
                       
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();



                    if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                        Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                        Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");



                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (!string.IsNullOrEmpty(Us.PatientID))
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = Us;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error!" ;
                rp.Error = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Get OPD Patient PtientID";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response DuplicateOPDTicketOnPatientID(string PatientID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                if(string.IsNullOrEmpty(PatientID))
                {
                    rp.Message = "Param Missing!";
                }

                SqlParameter param = new SqlParameter("@PatientID", PatientID);
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,RegTime,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,(select MAX(RDate) from OPDPatients where PIDFK=PatientID) as FUDate,(select max(OPDNo) from OPDPatients where PIDFK=PatientID) as OPDNo,(select max(RTime) from OPDPatients where PIDFK=PatientID) as RTime ,(select max(IsFollowup) from OPDPatients where PIDFK=PatientID) as IsFollowup,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(IsMLC) from OPDPatients where PIDFK=PatientID) as IsMLC,(select max(MLCRemarks) from OPDPatients where PIDFK=PatientID) as MLCRemarks,(select max(IsEmergency) from OPDPatients where PIDFK=PatientID) as IsEmergency,(select max(DrIDFK) from OPDPatients where PIDFK=PatientID) as DrIDFK,(select max(OPDTypeIDFK) from OPDPatients where PIDFK=PatientID) as OPDTypeIDFK,(select max(UnitIDFK) from OPDPatients where PIDFK=PatientID) as UnitIDFK from Patients where PatientID=@PatientID";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);
                OPDData Us = new OPDData();
                if (ds.Tables[0].Rows.Count > 0)
                {

                    DataRow dr = ds.Tables[0].Rows[0];

                    Us.PatientID = dr["PatientID"].ToString();

                    Us.PatientName = dr["PatientName"].ToString();
                    Us.Age = dr["Age"].ToString()+" "+ dr["AgeUnit"].ToString();
                    Us.Gender = dr["Gender"].ToString();
                    Us.Address = dr["Address"].ToString();
                    // Us.UserPhoto= dr["UserFullName"].ToString();
                    Us.MobileNo = dr["MobileNo"].ToString();
                    Us.UnitID =DrUnitBLL.GetUnitNameAndDayOnUinitNo( dr["UnitID"].ToString());
                    Us.UnitIDFK = dr["UnitIDFK"].ToString();
                    Us.Parentage = dr["Parentage"].ToString();
                    Us.District = dr["District"].ToString();
                    Us.RegTime = dr["RegTime"].ToString(); // From Patient Table
                    Us.RTime = dr["RTime"].ToString(); // From OPDPatient Table
                    Us.OPDNo = dr["OPDNo"].ToString();
                    Us.IsFollowup = dr["IsFollowup"].ToString();
                    Us.IsMLC = dr["IsMLC"].ToString();
                    Us.MLCRemarks = dr["MLCRemarks"].ToString();
                    Us.IsEmergency = dr["IsEmergency"].ToString();
                    Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                    Us.DoctorID =DoctorBLL.GetDrNameOnDID( dr["DrIDFK"].ToString());
                    Us.OBSBookNo = dr["OBSBookNo"].ToString();



                    if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                        Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                    if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                        Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");



                }
                //else
                //{
                //    Us.UserID = 0;
                //}

                if (!string.IsNullOrEmpty(Us.PatientID))
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = Us;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error!";
                rp.Error = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Duplicate Ticket Patient PtientID";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }


        public static Response UserWiseListOfPatientsOnDateANDtimeRange(OPDData UserName_Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            { 
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

              

                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = { 
                                            new SqlParameter("@UserName", UserName_Dates.UserName),
                                            new SqlParameter("@dFrom", UserName_Dates.RDate),
                                            new SqlParameter("@dTo", UserName_Dates.STime)
                
                                       };
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from PATIENTS iiner join OPDPatients on PatientID=PIDFK where OPDPatients.UserName=@UserName and STime between @dFrom and @dTo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "Get OPD Patient List On OBS BookNo";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response DateWiseListOfPatientsOnDateANDtimeRange(OPDData Dates)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'



                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = {
                                            
                                            new SqlParameter("@dFrom", Dates.RDate),
                                            new SqlParameter("@dTo", Dates.STime)

                                       };
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from PATIENTS iiner join OPDPatients on PatientID=PIDFK where  STime between @dFrom and @dTo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "Get OPD Patient List On date Range";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response DistrictAndDateWiseListOfPatients(OPDData Dates) // Both OBS & GYNAE
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'



                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = {

                                            new SqlParameter("@dFrom", Dates.RDate),
                                            new SqlParameter("@dTo", Dates.STime),
                                            new SqlParameter("@District", Dates.District),

                                       };
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from PATIENTS iiner join OPDPatients on PatientID=PIDFK where  RDate between @dFrom and @dTo and District=@District ";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["DateOfRegistration"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["DateOfRegistration"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "Get OPD Patient List On date Range";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response AgeAndDateWiseListOfPatients(OPDData Dates) // Both OBS & GYNAE
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                string[] Ages=Dates.Age.Split(',');

                if(Ages.Length!=2)
                {
                    rp.Message = "Invalid Age Params!";
                    return rp;
                }

                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = {

                                            new SqlParameter("@dFrom", Dates.RDate),
                                            new SqlParameter("@dTo", Dates.STime),
                                            new SqlParameter("@AgeFrom", Ages[0]),
                                            new SqlParameter("@AgeTo", Ages[1]),

                                       };
                string qr = "select PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from PATIENTS iiner join OPDPatients on PatientID=PIDFK where  RDate between @dFrom and @dTo and Age between @AgeFrom and @AgeTo ";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "AgeAndDateWiseListOfPatients";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response NewRegistration_AgeRangeAndDateWiseListOfOBSPatients(OPDData Dates) // Both OBS & GYNAE
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                string[] Ages = Dates.Age.Split(',');

                if (Ages.Length != 2)
                {
                    rp.Message = "Invalid Age Params!";
                    return rp;
                }

                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = {

                                            new SqlParameter("@dFrom", Dates.RDate),
                                            new SqlParameter("@dTo", Dates.STime),
                                            new SqlParameter("@AgeFrom", Ages[0]),
                                            new SqlParameter("@AgeTo", Ages[1]),

                                       };
                string qr = "select  PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from Patients  inner join OPDPatients  on PatientID=PIDFK and ((select count(OPDID) from OPDPatients where  PatientID=PIDFK)=1) and RDate between @dFrom and @dTo  and Age between @AgeFrom and @AgeTo";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.RDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                el.Title = "new Patient AgeAndDateWiseListOfPatients";
                el.PageName = "OPD Patient BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion
                return rp;
            }


        }

        public static Response NewRegistration_AgeRangeAndDistrictAndDateWiseListOfOBSPatients(OPDData Dates) // Both OBS & GYNAE
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };


            try
            {
                // SAMPLE OF DATE WITH TIME
                //declare @dFrom datetime = '2024-11-01 08:00'
                //  declare @dTo datetime = '2024-11-02 11:59'

                string[] Ages = Dates.Age.Split(',');

                if (Ages.Length != 2)
                {
                    rp.Message = "Invalid Age Params!";
                    return rp;
                }

                List<OPDData> UList = new List<OPDData>();
                SqlParameter[] param = {

                                            new SqlParameter("@dFrom", Dates.RDate),
                                            new SqlParameter("@dTo", Dates.STime),
                                            new SqlParameter("@AgeFrom", Ages[0]),
                                            new SqlParameter("@AgeTo", Ages[1]),
                                            new SqlParameter("@District", Dates.District),

                                       };
                string qr = "select  PatientID,PatientName,Age,AgeUnit,Gender,Address,MobileNo,DateOfRegistration,RDate,SystemTime,UnitID,Parentage,District,OBSBookNo,RDate as FUDate,OPDNo,RTime,IsFollowup,IsEmergency,IsMLC,MLCRemarks,DrIDFK,OPDTypeIDFK,TAmount,UnitIDFK from Patients  inner join OPDPatients  on PatientID=PIDFK and ((select count(OPDID) from OPDPatients where  PatientID=PIDFK)=1) and SystemTime between @dFrom and @dTo   and Age between @AgeFrom and @AgeTo and District=@District";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        OPDData Us = new OPDData();
                        Us.PatientID = dr["PatientID"].ToString();

                        Us.PatientName = dr["PatientName"].ToString();
                        Us.Age = dr["Age"].ToString();
                        Us.AgeUnit = dr["AgeUnit"].ToString();
                        Us.Gender = dr["Gender"].ToString();
                        Us.Address = dr["Address"].ToString();
                        // Us.UserPhoto= dr["UserFullName"].ToString();
                        Us.MobileNo = dr["MobileNo"].ToString();
                        Us.UnitID = dr["UnitID"].ToString();
                        Us.UnitIDFK = dr["UnitIDFK"].ToString();
                        Us.Parentage = dr["Parentage"].ToString();
                        Us.District = dr["District"].ToString();
                        Us.RegTime = dr["RTime"].ToString();
                        Us.OPDNo = dr["OPDNo"].ToString();
                        Us.IsFollowup = dr["IsFollowup"].ToString();
                        Us.IsMLC = dr["IsMLC"].ToString();
                        Us.MLCRemarks = dr["MLCRemarks"].ToString();
                        Us.IsEmergency = dr["IsEmergency"].ToString();
                        Us.OPDTypeIDFK = dr["OPDTypeIDFK"].ToString();
                        Us.DoctorID = dr["DrIDFK"].ToString();
                        Us.OBSBookNo = dr["OBSBookNo"].ToString();
                        Us.TAmount = dr["TAmount"].ToString();


                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.DateOfRegistration = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.RDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");

                        if (!string.IsNullOrEmpty(dr["FUDate"].ToString()))
                            Us.FUDate = Convert.ToDateTime(dr["FUDate"].ToString()).ToString("dd-MM-yyyy");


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
                else
                {
                    rp.Message = Dates.RDate + "," + Dates.STime + "," + Dates.District;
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
                el.Title = "new Patient AgeAndDateWiseListOfPatients";
                el.PageName = "OPD Patient BLL";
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