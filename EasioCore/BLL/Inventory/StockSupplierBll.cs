using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EasioCore.Models;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore.BLL
{
    public partial class StockSupplierBLL
    {
        //get all Stock Suppliers
        public static List<StockSupplier> GetAllSuppliers()
        {

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from stocksuppliers where IsDeleted=0");
            List<StockSupplier> Suppliers = new List<StockSupplier>();
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    Suppliers.Add(new StockSupplier()
                    {
                        SSID = Convert.ToInt64(dr["SSID"]),
                        SName = dr["SName"].ToString(),
                        SAliasName = dr["SAliasName"].ToString(),
                        Address = dr["Address"].ToString(),
                        SPhone = dr["SPhone"].ToString(),
                        SEmail = dr["SEmail"].ToString(),
                        SAadhar = dr["SAadhar"].ToString(),
                        SPAN = dr["SPAN"].ToString(),
                        SGST = dr["SGST"].ToString(),
                        LIDFK = Convert.ToInt64(dr["LIDFK"]),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"]),
                        Remarks = dr["Remarks"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        SDate = Convert.ToDateTime(dr["SDate"]),
                        //SUpdatedOn = Convert.ToDateTime(dr["SUpdatedOn"]),
                        //SUpdatedBy = dr["SName"].ToString(),


                    });

                }
                return Suppliers;
            }
            else
            {
                return Suppliers;
            }

        }
        //grt stock supplier by ID
        public static StockSupplier GetAllSupplierByID(long SSID)
        {

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from stocksuppliers where IsDeleted=0 and SSID=" + SSID);
            StockSupplier Suppliers = new StockSupplier();
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                Suppliers.SSID = Convert.ToInt64(dr["SSID"]);
                Suppliers.SName = dr["SName"].ToString();
                Suppliers.SAliasName = dr["SAliasName"].ToString();
                Suppliers.Address = dr["Address"].ToString();
                Suppliers.SPhone = dr["SPhone"].ToString();
                Suppliers.SEmail = dr["SEmail"].ToString();
                Suppliers.SAadhar = dr["SAadhar"].ToString();
                Suppliers.SPAN = dr["SPAN"].ToString();
                Suppliers.SGST = dr["SGST"].ToString();
                Suppliers.LIDFK = Convert.ToInt64(dr["LIDFK"]);
                Suppliers.IsDeleted = Convert.ToBoolean(dr["IsDeleted"]);
                Suppliers.Remarks = dr["Remarks"].ToString();
                Suppliers.UserName = dr["UserName"].ToString();
                Suppliers.SDate = Convert.ToDateTime(dr["SDate"]);
                //Suppliers.SUpdatedOn = Convert.ToDateTime(dr["SUpdatedOn"]);
                //Suppliers.SUpdatedBy = dr["SName"].ToString();
                return Suppliers;
            }
            else
            {
                return Suppliers;
            }

        }
        // add stock Supplier
        public static string AddSupplier(StockSupplier SSModel)
        {
            try
            {
                string VQuerry = "select  COUNT(SSID)  from stocksuppliers where SName='" + SSModel.SName + "'";
                string InsertQuerry = "insert into stockSuppliers (SName,SAliasName,[Address],SPhone,SEmail,SAadhar,SPAN,SGST,Remarks,UserName,SDate) values (@SName,@SAliasName,@Address,@SPhone,@SEmail,@SAadhar,@SPAN,@SGST,@Remarks,@UserName,@SDate)";

                int Count = Convert.ToInt16(SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, VQuerry));
                if (Count > 0)
                {
                    return "Duplicate supplier name not allowed!";
                }
                else
                {
                    SqlParameter[] sp =
                    {
                        new SqlParameter("@SName",SSModel.SName),
                        new SqlParameter("@SAliasName",SSModel.SAliasName),
                        new SqlParameter("@Address",SSModel.Address),
                        new SqlParameter("@SPhone",SSModel.SPhone),
                        new SqlParameter("@SEmail",SSModel.SEmail),
                        new SqlParameter("@SAadhar",SSModel.SAadhar),
                        new SqlParameter("@SPAN",SSModel.SPAN),
                        new SqlParameter("@SGST",SSModel.SGST),
                        new SqlParameter("@Remarks",SSModel.Remarks),
                        new SqlParameter("@UserName",SSModel.UserName),
                        new SqlParameter("@SDate",SSModel.SDate),
                    };
                    int rv = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, InsertQuerry, sp);
                    if (rv > 0)
                    {
                        return "Supplier added successfully";
                    }
                    else
                    {
                        return "Supplier already Exists !";
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        //Update Stock Supplier
        public static string UpdateSupplier(StockSupplier SSModel)
        {
            try
            {
                string VQuerry = "select  COUNT(SSID)  from stocksuppliers where SName='" + SSModel.SName + "' and SSID !=" + SSModel.SSID +"and isdeleted = 0";
                string UpdateQuerry = "update stockSuppliers  set SName=@SName,SAliasName=@SAliasName,[Address]=@Address,SPhone=@SPhone,SEmail=@SEmail,SAadhar=@SAadhar,SPAN=@SPAN,SGST=@SGST,Remarks=@Remarks,SUpdatedBy=@SUpdatedBy,SUpdatedOn=@SUpdatedOn where SSID=@SSID";

                int Count = Convert.ToInt16(SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, VQuerry));
                if (Count > 0)
                {
                    return "Duplicate supplier name not allowed!";
                }
                else
                {
                    SqlParameter[] sp =
                    {
                        new SqlParameter("@SSID",SSModel.SSID),
                        new SqlParameter("@SName",SSModel.SName),
                        new SqlParameter("@SAliasName",SSModel.SName),
                        new SqlParameter("@Address",SSModel.SAadhar),
                        new SqlParameter("@SPhone",SSModel.SPhone),
                        new SqlParameter("@SEmail",SSModel.SEmail),
                        new SqlParameter("@SAadhar",SSModel.SAadhar),
                        new SqlParameter("@SPAN",SSModel.SPAN),
                        new SqlParameter("@SGST",SSModel.SGST),
                        new SqlParameter("@Remarks",SSModel.Remarks),
                        new SqlParameter("@SUpdatedBy",SSModel.SUpdatedBy),
                        new SqlParameter("@SUpdatedOn",DateTime.Parse(SSModel.SUpdatedOn.ToString())),
                    };
                    int rv = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, UpdateQuerry, sp);
                    if (rv > 0)
                    {
                        return "Supplier Updated successfully";
                    }
                    else
                    {
                        return "Supplier already Exists !";
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        //Delete Stock Supplier
        public static string deleteSupplier(long SSID)
        {
            try
            {
                string VQuerry = "update stockSuppliers set Isdeleted=1 where SSID=@SSID";
                SqlParameter[] var =
                {
                    new SqlParameter("@SSID",SSID)
                };

                int Count = Convert.ToInt16(SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, VQuerry,var));
                if (Count > 0)
                {
                    return "Supplier deleted Successfully";
                }
                else
                {
                    return "Supplier not deleted";
                }
            }
            catch (Exception ex )
            {
                return ex.ToString();
            }
        }
    }
}