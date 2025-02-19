using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class IPGTradeTaxTransactionBLL
    {
        #region Create TID/Transaction ID & Get For Trade ,Shop Tax Online Payment
        public static Response CreateAndGetTIDForTradeTaxOnlinePayment(IPGTransactions ULL)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "TID not created!" };
            try
            {
                if (string.IsNullOrEmpty(ULL.TDate) || string.IsNullOrEmpty(ULL.Amount) || string.IsNullOrEmpty(ULL.UIDFK) || string.IsNullOrEmpty(ULL.TransactionStatusValue) || string.IsNullOrEmpty(ULL.Name) || string.IsNullOrEmpty(ULL.UserName))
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
                new SqlParameter("@UIDFK",ULL.UIDFK),
                new SqlParameter("@UserName",ULL.UserName),


            };



                // Generate TID

                string qr = "insert into IPGTradeTaxTransactions (TDate,TTime,Amount,Name,MobileNo,Email,IPGRefNo,TransactionStatusValue,TransactionStatus,IPGType,THIDFK,UIDFK,UserName)  values (@TDate,@TTime,@Amount,@Name,@MobileNo,@Email,@IPGRefNo,@TransactionStatusValue,@TransactionStatus,@IPGType,@THIDFK,@UIDFK,@UserName); select max(TID) from IPGTradeTaxTransactions where UIDFK=@UIDFK and TDate=@TDate and Amount=@Amount  ";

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
                el.Title = "IPGTransactions TID Creation For Trade Tax";
                el.PageName = "IPGTransactions TID Creation For Trade Tax";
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
                if (string.IsNullOrEmpty(ULL.TID)  || string.IsNullOrEmpty(ULL.IPGRefNo) || string.IsNullOrEmpty(ULL.TransactionStatusValue))
                {
                    rp.Message = "Some params missing!";
                    return rp;
                }


                #region Update Transaction Table

                if(ULL.TransactionStatusValue=="1")
                {
                    ULL.TransactionStatus = "Paid";
                }
                else
                {
                    ULL.TransactionStatus = "unpaid";
                }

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

                

                

                string qr = "update IPGTradeTaxTransactions set IPGRefNo=@IPGRefNo where   TID= @TID ";

                int TID = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (TID > 0)
                {
                    rp.Message = "ok";
                    rp.ResponseData = ULL.TID + "|" + ULL.IPGRefNo;
                    rp.Status = 1;




                }
                else
                {
                    rp.ResponseData = ULL.TID + "|" + ULL.IPGRefNo;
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

        //  Update Transaction OF Trade Tax Online After Response From IPG
        public static Response UpdateTransactionOFTradeTaxOnlineAndCreateGR(IPGTransactions ULL)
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

                if (ULL.TransactionStatusValue == "1")
                {
                    ULL.TransactionStatus = "Paid";
                }
                else
                {
                    ULL.TransactionStatus = "unpaid";
                }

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

                string qr = "update IPGTradeTaxTransactions set TransactionStatusValue=@TransactionStatusValue ,TransactionStatus=@TransactionStatus, IPGRefNo=@IPGRefNo where   TID= @TID ";

                int TID = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qr, ussp);

                if (TID > 0)
                {
                    rp.Message = "ok";
                    rp.ResponseData = ULL.TID + "|" + ULL.IPGRefNo;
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

                    //string qrr = "select TID,TDate,Amount,Name,IPGRefNo,AppIDFK,THIDFK from IPGTransactions where TID=@TID";
                    //DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qrr, ussp);

                    //if (ds.Tables[0].Rows.Count > 0)
                    //{

                    //    DataRow dr = ds.Tables[0].Rows[0];
                    //    AppNo = dr["AppIDFK"].ToString(); // Used bellow for Updating NewTradeApplication Entry

                    //    SqlParameter[] param =
                    //     {

                    //      new SqlParameter("@TIDFK",dr["TID"].ToString()),
                    //      new SqlParameter("@Amount",dr["Amount"].ToString()),
                    //      new SqlParameter("@RDate",Convert.ToDateTime(dr["TDate"].ToString()).ToString("MM-dd-yyyy")), // MM-dd-yyyy
                    //      new SqlParameter("@FYear",FYear),
                    //      new SqlParameter("@AppNoFK",dr["AppIDFK"].ToString()),
                    //       new SqlParameter("@THIDFK",dr["THIDFK"].ToString()),
                    //       new SqlParameter("@PaymentMode","Online"),
                    //       new SqlParameter("@GRNo",GRNo),
                    //     new SqlParameter("@RNo",RNo),
                    //        new SqlParameter("@IPGNo",ULL.IPGRefNo),
                    //    new SqlParameter("@Remarks","NA")




                    //  };

                    //   // string sql = "insert into FormFeeReceipts (TIDFK,Amount,RDate,FYear,AppNoFK,THIDFK,PaymentMode,GRNo,RNo,IPGNo,Remarks) values (@TIDFK,@Amount,@RDate,@FYear,@AppNoFK,@THIDFK,@PaymentMode,@GRNo,@RNo,@IPGNo,@Remarks)";

                    //    //if (SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param) > 0)
                    //    //{

                    //    //    // Update NewTrade Application ISPaid value to 1 for Successfull payment and IsApproved=1 ,ApplicationStatus='Submitted'

                    //    //    SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, "update  NewTradeApplications set IsPaid=1,IsApproved=1,ApplicationStatus='Submitted' where ApplicationNo= " + AppNo);

                    //    //    rp.Status = 1;
                    //    //   // rp.ResponseData = GRNo;
                    //    //    rp.Message = "ok";
                    //    //}
                    //}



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

    }
}