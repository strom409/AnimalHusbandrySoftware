using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EasioCore.Models;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore.BLL
{
    public class StockBOBLL
    {
        public static List<StockOB> GetAllSOB()
        {

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockOB");
            List<StockOB> SOB = new List<StockOB>();
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    SOB.Add(new StockOB()
                    {
                        SOBID = Convert.ToInt64(dr["SOBID"]),
                        ItemIDFK = Convert.ToInt64(dr["ItemIDFK"]),
                        Quantity = dr["Quantity"].ToString(),
                        Rate = Convert.ToDecimal(dr["Rate"]),
                        ExpiryDate = Convert.ToDateTime(dr["ExpiryDate"]),
                        SOBDate = Convert.ToDateTime(dr["SOBDate"]),
                        UserName = dr["UserName"].ToString()
                    });
                }
                return SOB;
            }
            else
            {
                return SOB;
            }
        }
        // ADD  Stock  Opening Balance 
        public static string AddStockOB(List<StockOB> Model)
        {
            try
            {
                string VQuerry = "select  COUNT(SOBID)  from StockOB where ItemIDFK=@ItemIDFK";
                string InsertQuerry = "insert into StockOB (ItemIDFK,Quantity,Rate,ExpiryDate,SOBDate,UserName) values (@ItemIDFK, @Quantity, @Rate, @ExpiryDate, @SOBDate, @UserName)";
                int Tcount = 0, FCount = 0;
                foreach (StockOB OBModel in Model)
                {
                    SqlParameter[] var =
                    {
                            new SqlParameter("@ItemIDFK",OBModel.ItemIDFK)
                    };

                    int Count = Convert.ToInt16(SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, VQuerry, var));
                    if (Count > 0)
                    {
                        FCount++;

                    }
                    else
                    {
                        SqlParameter[] sp =
                        {
                            new SqlParameter("@ItemIDFK",OBModel.ItemIDFK),
                            new SqlParameter("@Quantity",OBModel.Quantity),
                            new SqlParameter("@Rate",OBModel.Rate),
                            new SqlParameter("@ExpiryDate",OBModel.ExpiryDate),
                            new SqlParameter("@SOBDate",DateTime.Parse(OBModel.SOBDate.ToString())),
                            new SqlParameter("@UserName",OBModel.UserName)
                        };
                        int rv = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, InsertQuerry, sp);
                        if (rv > 0)
                        {
                            Tcount++;
                        }
                        else
                        {
                            FCount++;
                        }
                    }
                }
                return FCount + "Already Exist : " + Tcount + " SUccessfully Added ";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        //Update Stock Supplier
        public static string UpdateSupplier(List<StockOB> SOBModel)
        {
            string msg = null;
            try
            {
                string VQuerry = "select  COUNT(SOBID)  from StockOB where ItemIDFK=@ItemIDFK";
                string UpdateQuerry = "update StockOB  set Quantity=@Quantity,Rate=@Rate,ExpiryDate=@ExpiryDate, SUpdatedBy=@SUpdatedBy,SUpdatedOn=@SUpdatedOn where SOBID=@SOBID";
                int Tcount = 0, FCount = 0;
                
                foreach (StockOB OBModel in SOBModel)
                {
                    SqlParameter[] var =
                   {
                            new SqlParameter("@ItemIDFK",OBModel.ItemIDFK)
                    };
                    int Count = Convert.ToInt16(SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, VQuerry, var));
                    if (Count > 0)
                    {
                        msg= "Duplicate supplier name not allowed!";
                    }
                    else
                    {
                        SqlParameter[] sp =
                        {
                            new SqlParameter("@SOBID",OBModel.SOBID),
                            new SqlParameter("@Quantity",OBModel.Quantity),
                            new SqlParameter("@Rate",OBModel.Rate),
                            new SqlParameter("@ExpiryDate",OBModel.ExpiryDate),
                            new SqlParameter("@SUpdatedBy",OBModel.UpdatedBy),
                            new SqlParameter("@SUpdatedOn",DateTime.Parse(OBModel.updatedOn.ToString())),
                        };
                        int rv = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, UpdateQuerry, sp);
                        if (rv > 0)
                        {
                            Tcount++;
                        }
                        else
                        {
                            FCount++;
                        }
                        msg= FCount + "Already Exist : " + Tcount + " SUccessfully Updated ";
                    }
                }
            }
            catch (Exception ex)
            {
                msg= ex.ToString();
            }
            return msg;
        }
        //Delete Stock Supplier
        public static string deleteSupplier(long SOBID)
        {
            try
            {
                string VQuerry = "delete from StockOB where SOBID=" + SOBID;

                int Count = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, VQuerry);
                if (Count > 0)
                {
                    return "Supplier deleted Successfully";
                }
                else
                {
                    return "Supplier not deleted";
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}