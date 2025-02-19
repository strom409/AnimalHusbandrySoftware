using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class IPGBLL
    {
       

        #region Create TID & Get For New Trade Apllication
        public static Response CreateAndGetTID(IPGTransactions ULL)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "TID not created!" };
            try
            {
                if (string.IsNullOrEmpty(ULL.TDate) || string.IsNullOrEmpty(ULL.Amount) || string.IsNullOrEmpty(ULL.AppIDFK) || string.IsNullOrEmpty(ULL.TransactionStatusValue) || string.IsNullOrEmpty(ULL.Name))
                {
                    rp.Message = "Some params missing!";
                    return rp;
                }


                SqlParameter[] ussp =
                {

                new SqlParameter("@TDate",ULL.TDate),
                new SqlParameter("@TTime",ULL.TTime),
                new SqlParameter("@Amount",ULL.Amount),
                new SqlParameter("@Name",ULL.Name),
                new SqlParameter("@MobileNo",ULL.MobileNo),
                new SqlParameter("@Email",ULL.Email),
                new SqlParameter("@IPGRefNo",ULL.IPGRefNo),
                new SqlParameter("@TransactionStatusValue",ULL.TransactionStatusValue),
                new SqlParameter("@TransactionStatus",ULL.TransactionStatus),
                new SqlParameter("@IPGType",ULL.IPGType),
                new SqlParameter("@THIDFK",ULL.THIDFK),
                new SqlParameter("@AppIDFK",ULL.AppIDFK),
                new SqlParameter("@UserName",ULL.UserName),


            };



                // Generate TID

                string qr = "insert into IPGTransactions (TDate,TTime,Amount,Name,MobileNo,Email,IPGRefNo,TransactionStatusValue,TransactionStatus,IPGType,THIDFK,AppIDFK,UserName)  values (@TDate,@TTime,@Amount,@Name,@MobileNo,@Email,@IPGRefNo,@TransactionStatusValue,@TransactionStatus,@IPGType,@THIDFK,@AppIDFK,@UserName); select max(TID) from IPGTransactions where AppIDFK=@AppIDFK and TDate=@TDate and Amount=@Amount  ";

                string TID = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, ussp).Tables[0].Rows[0][0].ToString();

                if (!string.IsNullOrEmpty(TID))
                {
                    rp.Message = "ok";
                    rp.Status = 1;
                    rp.ResponseData = TID;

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
                el.Title = "IPGTransactions TID Creation";
                el.PageName = "IPGTransactions TID Creation";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }
        #endregion

        #region Update Transaction Status & Update FormFeeReceipts Table  For New Trade Apllication

        public static Response UpdateTransactionWithIPGGeneratedRefNo(IPGTransactions ULL)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction not Updated!" };
            try
            {
                if (string.IsNullOrEmpty(ULL.TID)  || string.IsNullOrEmpty(ULL.IPGRefNo))
                {
                    rp.Message = "Some params missing!";
                    return rp;
                }


                #region Update Transaction Table

                SqlParameter[] ussp =
                {

                new SqlParameter("@TID",ULL.TID),
                new SqlParameter("@TDate",ULL.TDate),
                new SqlParameter("@TTime",ULL.TTime),
                new SqlParameter("@Amount",ULL.Amount),
                new SqlParameter("@Name",ULL.Name),
                new SqlParameter("@MobileNo",ULL.MobileNo),
                new SqlParameter("@Email",ULL.Email),
                new SqlParameter("@IPGRefNo",ULL.IPGRefNo),
                new SqlParameter("@TransactionStatusValue",ULL.TransactionStatusValue),
                new SqlParameter("@TransactionStatus",ULL.TransactionStatus),
                new SqlParameter("@IPGType",ULL.IPGType),
                new SqlParameter("@THIDFK",ULL.THIDFK),
                new SqlParameter("@AppIDFK",ULL.AppIDFK),
                new SqlParameter("@UserName",ULL.UserName),


            };



                // Update IPG Referance No TID

                string qr = "update IPGTransactions set  IPGRefNo=@IPGRefNo where   TID= @TID ";

                int TID = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (TID > 0)
                {
                    rp.Message = "ok";
                    rp.Status = 1;




                }
                #endregion


                #region Create GR For New Form Fee

                string AppNo = "";

                if (ULL.TransactionStatusValue == "1") // If Successfull Transaction
                {


                    // Get Current FYaer on Current Date
                    string FYear = DateBLL.FYearFromCurrentDate(Convert.ToDateTime(ULL.TDate));

                    //Get Max RNo

                    int RNo = 0;
                    string GRNo = "";
                    RNo = Int32.Parse(SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select isnull(MAX(RNo),0) as RN from FormFeeReceipts").Tables[0].Rows[0][0].ToString());



                    if (RNo == 0)
                    {
                        // Set starting Value
                        RNo++;
                        GRNo = "SMC/FF/" + FYear + "/" + RNo.ToString();
                    }
                    else
                    {
                        RNo++;
                        GRNo = "SMC/FF/" + FYear + "/" + RNo.ToString();
                    }

                    string qrr = "select TID,TDate,Amount,Name,IPGRefNo,AppIDFK,THIDFK from IPGTransactions where TID=@TID";
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrr, ussp);

                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        DataRow dr = ds.Tables[0].Rows[0];
                        AppNo = dr["AppIDFK"].ToString(); // Used bellow for Updating NewTradeApplication Entry

                        SqlParameter[] param =
                         {

                          new SqlParameter("@TIDFK",dr["TID"].ToString()),
                          new SqlParameter("@Amount",dr["Amount"].ToString()),
                          new SqlParameter("@RDate",Convert.ToDateTime(dr["TDate"].ToString()).ToString("MM-dd-yyyy")), // MM-dd-yyyy
                          new SqlParameter("@FYear",FYear),
                          new SqlParameter("@AppNoFK",dr["AppIDFK"].ToString()),
                           new SqlParameter("@THIDFK",dr["THIDFK"].ToString()),
                           new SqlParameter("@PaymentMode","Online"),
                           new SqlParameter("@GRNo",GRNo),
                         new SqlParameter("@RNo",RNo),
                            new SqlParameter("@IPGNo",ULL.IPGRefNo),
                        new SqlParameter("@Remarks","NA")




                      };

                        string sql = "insert into FormFeeReceipts (TIDFK,Amount,RDate,FYear,AppNoFK,THIDFK,PaymentMode,GRNo,RNo,IPGNo,Remarks) values (@TIDFK,@Amount,@RDate,@FYear,@AppNoFK,@THIDFK,@PaymentMode,@GRNo,@RNo,@IPGNo,@Remarks)";

                        if (SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param) > 0)
                        {

                            // Update NewTrade Application ISPaid value to 1 for Successfull payment and IsApproved=1 ,ApplicationStatus='Submitted'

                            SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, "update  NewTradeApplications set IsPaid=1,IsApproved=1,ApplicationStatus='Submitted' where ApplicationNo= " + AppNo);

                            rp.Status = 1;
                            rp.ResponseData = GRNo;
                            rp.Message = "ok";
                        }
                    }



                }
                #endregion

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
                el.Title = "Update IPGTransactions TID ";
                el.PageName = "Update IPGTransactions TID ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }
        public static Response UpdateTransactionOfNewTradeRegistrationAndCreateGR(IPGTransactions ULL)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction not Updated!" };
            try
            {
                if (string.IsNullOrEmpty(ULL.TID) || string.IsNullOrEmpty(ULL.TransactionStatusValue) || string.IsNullOrEmpty(ULL.IPGRefNo) )
                {
                    rp.Message = "Some params missing!";
                    return rp;
                }


                #region Update Transaction Table

                SqlParameter[] ussp =
                {

                new SqlParameter("@TID",ULL.TID),
                new SqlParameter("@TDate",ULL.TDate),
                new SqlParameter("@TTime",ULL.TTime),
                new SqlParameter("@Amount",ULL.Amount),
                new SqlParameter("@Name",ULL.Name),
                new SqlParameter("@MobileNo",ULL.MobileNo),
                new SqlParameter("@Email",ULL.Email),
                new SqlParameter("@IPGRefNo",ULL.IPGRefNo),
                new SqlParameter("@TransactionStatusValue",ULL.TransactionStatusValue),
                new SqlParameter("@TransactionStatus",ULL.TransactionStatus),
                new SqlParameter("@IPGType",ULL.IPGType),
                new SqlParameter("@THIDFK",ULL.THIDFK),
                new SqlParameter("@AppIDFK",ULL.AppIDFK),
                new SqlParameter("@UserName",ULL.UserName),


            };



                // Generate TID

                string qr = "update IPGTransactions set TransactionStatusValue=@TransactionStatusValue , IPGRefNo=@IPGRefNo where   TID= @TID ";

                int TID = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (TID>0)
                {
                    rp.Message = "ok";
                    rp.Status = 1;
                  



                }
                #endregion


                #region Create GR For New Form Fee

                string AppNo = "";

                if (ULL.TransactionStatusValue == "1") // If Successfull Transaction
                {


                    // Get Current FYaer on Current Date
                    string FYear = DateBLL.FYearFromCurrentDate(Convert.ToDateTime(ULL.TDate));

                    //Get Max RNo

                    int RNo = 0;
                    string GRNo = "";
                    RNo = Int32.Parse(SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select isnull(MAX(RNo),0) as RN from FormFeeReceipts").Tables[0].Rows[0][0].ToString());



                    if (RNo == 0)
                    {
                        // Set starting Value
                        RNo++;
                        GRNo = "SMC/FF/"+FYear+"/" + RNo.ToString();
                    }
                    else
                    {
                        RNo++;
                        GRNo = "SMC/FF/" + FYear +"/" + RNo.ToString();
                    }

                    string qrr = "select TID,TDate,Amount,Name,IPGRefNo,AppIDFK,THIDFK from IPGTransactions where TID=@TID";
                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,qrr,ussp);

                    if(ds.Tables[0].Rows.Count>0)
                    {

                        DataRow dr = ds.Tables[0].Rows[0];
                        AppNo = dr["AppIDFK"].ToString(); // Used bellow for Updating NewTradeApplication Entry

                        SqlParameter[] param =
                         {

                          new SqlParameter("@TIDFK",dr["TID"].ToString()),
                          new SqlParameter("@Amount",dr["Amount"].ToString()),
                          new SqlParameter("@RDate",Convert.ToDateTime(dr["TDate"].ToString()).ToString("MM-dd-yyyy")), // MM-dd-yyyy
                          new SqlParameter("@FYear",FYear),
                          new SqlParameter("@AppNoFK",dr["AppIDFK"].ToString()),
                           new SqlParameter("@THIDFK",dr["THIDFK"].ToString()),
                           new SqlParameter("@PaymentMode","Online"),
                           new SqlParameter("@GRNo",GRNo),
                         new SqlParameter("@RNo",RNo),
                            new SqlParameter("@IPGNo",ULL.IPGRefNo),
                        new SqlParameter("@Remarks","NA")




                      };

                        string sqldupReceipt = "select count(ID) from FormFeeReceipts where IPGNo=@IPGNo "; // Check Duplicate Entry Must

                   int x=    (int) SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, sqldupReceipt, param);

                        if (x == 0)
                        {
                            string sql = "insert into FormFeeReceipts (TIDFK,Amount,RDate,FYear,AppNoFK,THIDFK,PaymentMode,GRNo,RNo,IPGNo,Remarks) values (@TIDFK,@Amount,@RDate,@FYear,@AppNoFK,@THIDFK,@PaymentMode,@GRNo,@RNo,@IPGNo,@Remarks)";

                            if (SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param) > 0)
                            {

                                // Update NewTrade Application ISPaid value to 1 for Successfull payment and IsApproved=1 ,ApplicationStatus='Submitted'

                                SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, "update  NewTradeApplications set IsPaid=1,IsApproved=1,ApplicationStatus='Submitted' where ApplicationNo= " + AppNo);

                                rp.Status = 1;
                                rp.ResponseData = GRNo;
                                rp.Message = "ok";
                            }
                        }
                        else
                        {
                            rp.Status = 1;
                            rp.ResponseData = GRNo;
                            rp.Message = "ok";

                        }
                    }

                   

                }
                #endregion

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
                el.Title = "Update IPGTransactions TID ";
                el.PageName = "Update IPGTransactions TID ";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }
        #endregion

        #region Transaction Reports

        public static Response GetTrsanctionStatusOnMerchantRefNoAndAmount(string Ref_Amount )
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found!" };
            try
            {
                string[] Data=Ref_Amount.Split(',');

                if (Data.Length!=2)
                {
                    rp.Message = "Some params missing!";
                    return rp;
                }


                SqlParameter[] ussp =
                {

                
                new SqlParameter("@IPGRefNo",Data[0]),
                new SqlParameter("@Amount",Data[1])
               

            };



                IPGTransactions IPG = new IPGTransactions();

                string alreadyPaid = "select count(TID) from IPGTradeTaxTransactions where IPGRefNo=@IPGRefNo  and TransactionStatusValue=1 ";
               int x=(int) SqlHelper.ExecuteScalar(SqlHelper.Connect,CommandType.Text,alreadyPaid,ussp);

                if(x>0)
                {
                    rp.Message = "This Transaction is already successfull";
                    return rp;
                }


                string qr = "select TID,IPGRefNo,Amount,MobileNo,UIDFK,UserName,TDate,TransactionStatus from IPGTradeTaxTransactions where IPGRefNo=@IPGRefNo and Amount=@Amount and TransactionStatusValue=0 ";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (ds.Tables[0].Rows.Count>0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    IPG.TID = dr["TID"].ToString();
                    IPG.UIDFK = dr["UIDFK"].ToString();
                    IPG.IPGRefNo = dr["IPGRefNo"].ToString();
                    IPG.Amount = dr["Amount"].ToString();
                    IPG.TransactionStatus = dr["TransactionStatus"].ToString();
                    IPG.TDate = Convert.ToDateTime( dr["TDate"].ToString()).ToString("dd-MM-yyyy");
                    IPG.MobileNo = dr["MobileNo"].ToString();
                }

                if (!string.IsNullOrEmpty(IPG.TID))
                {
                    rp.Message = "ok";
                    rp.Status = 1;
                    rp.ResponseData = IPG;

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
                el.Title = "IPGTransactions Status Check";
                el.PageName = "IPGTransactions TID Creation";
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