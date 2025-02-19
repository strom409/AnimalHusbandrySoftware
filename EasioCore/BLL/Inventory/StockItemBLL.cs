//AQIB
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class StockItemBLL
    {
        public static Response getAllStockItems()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            List<StockItem> stockItem = new List<StockItem>();
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "SELECT * FROM StockItems order by ItemName");
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    stockItem.Add(new StockItem()
                    {
                        ItemID = Int64.Parse(dr["ItemID"].ToString()),
                        ItemName = dr["ItemName"].ToString(),
                        ItemCode = dr["ItemCode"].ToString(),
                        StockCatIDFK = Int64.Parse(dr["StockCatIDFK"].ToString()),
                        BrandCatIDFK = Int64.Parse(dr["BrandCatIDFK"].ToString()),

                        UnitP = Int64.Parse(dr["UnitP"].ToString()),
                        UnitS = Int64.Parse(dr["UnitS"].ToString()),
                        IsExpiry = bool.Parse(dr["IsExpiry"].ToString()),
                        IsUnique = Int32.Parse(dr["IsUnique"].ToString()),
                        ReorderLevel = decimal.Parse(dr["ReorderLevel"].ToString()),

                        Location = dr["Location"].ToString(),
                        BCode = dr["BCode"].ToString(),
                        PRate = decimal.Parse(dr["PRate"].ToString()),
                        SRate = decimal.Parse(dr["SRate"].ToString()),
                        Gst = decimal.Parse(dr["Gst"].ToString()),

                        GstAmount = decimal.Parse(dr["GstAmount"].ToString()),
                        HSNCode = dr["HSNCode"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        Itemdate = DateTime.Parse(dr["Itemdate"].ToString()),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = DateTime.Parse(dr["UpdatedOn"].ToString()),
                    });
                }

                rp.Status = 1;
                rp.ResponseData = stockItem;
            }
            else
            {
                rp.Status = 0;
                rp.ResponseData = null;
                return rp;
            }
            return rp;

            
        }
        // item serach function 
        public static List<StockItem> SearchStockItems(string ItemSearch)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            List<StockItem> stockItem = new List<StockItem>();
            SqlParameter[] var =
            {
                new SqlParameter("@ItemSearch",ItemSearch)
            };
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "Select * from StockItems where ItemName =@ItemSearch", var);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    stockItem.Add(new StockItem()
                    {
                        ItemID = Int64.Parse(dr["ItemID"].ToString()),
                        ItemName = dr["ItemName"].ToString(),
                        ItemCode = dr["ItemCode"].ToString(),
                        StockCatIDFK = Int64.Parse(dr["StockCatIDFK"].ToString()),
                        BrandCatIDFK = Int64.Parse(dr["BrandCatIDFK"].ToString()),

                        UnitP = Int64.Parse(dr["UnitP"].ToString()),
                        UnitS = Int64.Parse(dr["UnitS"].ToString()),
                        IsExpiry = bool.Parse(dr["IsExpiry"].ToString()),
                        IsUnique = Int32.Parse(dr["IsUnique"].ToString()),
                        ReorderLevel = decimal.Parse(dr["ReorderLevel"].ToString()),

                        Location = dr["Location"].ToString(),
                        BCode = dr["BCode"].ToString(),
                        PRate = decimal.Parse(dr["PRate"].ToString()),
                        SRate = decimal.Parse(dr["SRate"].ToString()),
                        Gst = decimal.Parse(dr["Gst"].ToString()),

                        GstAmount = decimal.Parse(dr["GstAmount"].ToString()),
                        HSNCode = dr["HSNCode"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        Itemdate = DateTime.Parse(dr["Itemdate"].ToString()),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = DateTime.Parse(dr["UpdatedOn"].ToString()),
                    });
                }
            }
            else
            {
                stockItem = null;
            }

            return stockItem;
        }
        public static Response getStockItemByID(long ID)
        {
            StockItem stockItem = new StockItem();
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            try 
            {
               if(!ValidateModel.IsNumeric(ID.ToString()))
                {
                    rp.Message = "Invallid Item ID";
                    return rp;
                }


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "Select * from StockItems where ItemID=" + ID);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    stockItem.ItemID = Int64.Parse(dr["ItemID"].ToString());
                    stockItem.ItemName = dr["ItemName"].ToString();
                    stockItem.ItemCode = dr["ItemCode"].ToString();
                    stockItem.StockCatIDFK = Int64.Parse(dr["StockCatIDFK"].ToString());
                    stockItem.BrandCatIDFK = Int64.Parse(dr["BrandCatIDFK"].ToString());

                    stockItem.UnitP = Int64.Parse(dr["UnitP"].ToString());
                    stockItem.UnitS = Int64.Parse(dr["UnitS"].ToString());
                    stockItem.IsExpiry = bool.Parse(dr["IsExpiry"].ToString());
                    stockItem.IsUnique = Int32.Parse(dr["IsUnique"].ToString());
                    stockItem.ReorderLevel = decimal.Parse(dr["ReorderLevel"].ToString());

                    stockItem.Location = dr["Location"].ToString();
                    stockItem.BCode = dr["BCode"].ToString();
                    stockItem.PRate = decimal.Parse(dr["PRate"].ToString());
                    stockItem.SRate = decimal.Parse(dr["SRate"].ToString());
                    stockItem.Gst = decimal.Parse(dr["Gst"].ToString());

                    stockItem.GstAmount = decimal.Parse(dr["GstAmount"].ToString());
                    stockItem.HSNCode = dr["HSNCode"].ToString();
                    stockItem.UserName = dr["UserName"].ToString();
                    stockItem.Itemdate = DateTime.Parse(dr["Itemdate"].ToString());
                    stockItem.UpdatedBy = dr["UpdatedBy"].ToString();
                    stockItem.UpdatedOn = DateTime.Parse(dr["UpdatedOn"].ToString());

                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData=stockItem;
                    return rp;
                }
                else
                {
                    rp.Status = 0;
                    rp.Message = "No Record Found for Item ID: "+ID.ToString();
                    rp.ResponseData = null;
                    return rp;
                }
                
            }
            catch (Exception er) 
            
            {
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;
            }

           
        }
        public static Response addStockItem(StockItem stockitem)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            try { 
            int val = 0;
            SqlParameter[] var =
                {
                    new SqlParameter("@ItemName", stockitem.ItemName),
                    new SqlParameter("@ItemCode", stockitem.ItemCode),
                    new SqlParameter("@StockCatIDFK", stockitem.StockCatIDFK),
                    new SqlParameter("@BrandCatIDFK", stockitem.BrandCatIDFK),

                    new SqlParameter("@UnitP",stockitem.UnitP),
                    new SqlParameter("@UnitS",stockitem.UnitS),
                    new SqlParameter("@IsExpiry",stockitem.IsExpiry),
                    new SqlParameter("@IsUnique",stockitem.IsUnique),
                    new SqlParameter("@ReorderLevel",stockitem.ReorderLevel),

                    new SqlParameter("@Location",stockitem.Location),
                    new SqlParameter("@BCode",stockitem.BCode),
                    new SqlParameter("@PRate",stockitem.PRate),
                    new SqlParameter("@SRate",stockitem.SRate),
                    new SqlParameter("@Gst",stockitem.Gst),

                    new SqlParameter("@GstAmount",stockitem.GstAmount),
                    new SqlParameter("@HSNCode",stockitem.HSNCode),
                    new SqlParameter("@UserName",stockitem.UserName),
                    new SqlParameter("@Itemdate",stockitem.Itemdate),
                    new SqlParameter("@UpdatedBy",stockitem.UpdatedBy),
                    new SqlParameter("@UpdatedOn",stockitem.UpdatedOn),
                 };
            string SqlQuery = "select count(*) from StockItems where ItemName=@ItemName ";

            string SqlInsert = "Insert into StockItems (ItemName,ItemCode,StockCatIDFK,BrandCatIDFK,UnitP,UnitS,IsExpiry,IsUnique,ReorderLevel,Location,BCode,PRate,SRate,Gst,GstAmount,HSNCode,UserName,ItemDate,UpdatedOn) values (@ItemName,@ItemCode,@StockCatIDFK,@BrandCatIDFK,@UnitP,@UnitS,@IsExpiry,@IsUnique,@ReorderLevel,@Location,@BCode,@PRate,@SRate,@Gst,@GstAmount,@HSNCode,@UserName,@ItemDate,@UpdatedOn)";

            SqlDataReader rdr = SqlHelper.ExecuteReader(SqlHelper.Connect, CommandType.Text, SqlQuery, var);

            while (rdr.Read())
            {
                val = (int)rdr.GetSqlInt32(0);

                if (val > 0)
                {
                  

                    
                    rp.Message = "Item Name Already Exists !";
                    return rp;
                }
                else
                {
                    // Add Now
                    val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlInsert, var);

                    if (val > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "Item Name Added Successfully ";
                        return rp;
                    }
                    else
                    {

                        rp.Message = "Item Not Added! ";
                        return rp;
                    }
                }
            }
                return rp;
            }
            catch (Exception er) {

                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                return rp;
            
            }
        }
        public static Response updateStockItem(StockItem stockitem)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };

            try { 

            int val = 0;
            SqlParameter[] var =
            {
                    new SqlParameter("@ItemID", stockitem.ItemID),
                    new SqlParameter("@ItemName", stockitem.ItemName),
                    new SqlParameter("@ItemCode", stockitem.ItemCode),
                    new SqlParameter("@StockCatIDFK", stockitem.StockCatIDFK),
                    new SqlParameter("@BrandCatIDFK", stockitem.BrandCatIDFK),

                    new SqlParameter("@UnitP",stockitem.UnitP),
                    new SqlParameter("@UnitS",stockitem.UnitS),
                    new SqlParameter("@IsExpiry",stockitem.IsExpiry),
                    new SqlParameter("@IsUnique",stockitem.IsUnique),
                    new SqlParameter("@ReorderLevel",stockitem.ReorderLevel),

                    new SqlParameter("@Location",stockitem.Location),
                    new SqlParameter("@BCode",stockitem.BCode),
                    new SqlParameter("@PRate",stockitem.PRate),
                    new SqlParameter("@SRate",stockitem.SRate),
                    new SqlParameter("@Gst",stockitem.Gst),

                    new SqlParameter("@GstAmount",stockitem.GstAmount),
                    new SqlParameter("@HSNCode",stockitem.HSNCode),
                    new SqlParameter("@UserName",stockitem.UserName),
                   // new SqlParameter("@Itemdate",stockitem.Itemdate),
                    new SqlParameter("@UpdatedBy",stockitem.UpdatedBy),
                    new SqlParameter("@UpdatedOn",stockitem.UpdatedOn),
             };
            string SqlQuery = "select count(*) as val from StockItems where ItemName=@ItemName  and ItemID!=@ItemID";

            string SqlUpdate = "Update StockItems set ItemName=@ItemName,ItemCode=@ItemCode,StockCatIDFK=@StockCatIDFK,BrandCatIDFK=@BrandCatIDFK,UnitP=@UnitP,UnitS=@UnitS,IsExpiry=@IsExpiry,IsUnique=@IsUnique,ReorderLevel=@ReorderLevel,Location=@Location,BCode=@BCode,PRate=@PRate,SRate=@SRate,Gst=@Gst,GstAmount=@GstAmount,HSNCode=@HSNCode,UserName=@UserName,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn where ItemID=@ItemID";

            SqlDataReader rdr = SqlHelper.ExecuteReader(SqlHelper.Connect, CommandType.Text, SqlQuery, var);

            while (rdr.Read())
            {
                val = (int)rdr.GetSqlInt32(0);

                if (val > 0)
                {
                    rp.Message = "Item Already Exists!";

                    return rp;
                }
                else
                {
                    // Update 
                    val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlUpdate, var);

                    if (val > 0)
                    {
                      
                        rp.Status = 1;
                        rp.Message = "Item Updated Successfully";

                        return rp;
                    }
                    else
                    {
                        rp.Message = "Failed To Update Item!";

                        return rp;
                        
                    }
                }
            }

                return rp;
            }
            catch (Exception er) {

                rp.Status = -1;
                rp.Message = "Error: "+er.ToString();
                return rp;
            }
            
        }
        public static string deleteStockItem(long ID)
        {
            int val = 0;

            SqlParameter para = new SqlParameter("@ItemID", ID);
            string SQLRDelete = "Update StockItem set IsExpiry=1 where ItemID=@ItemID";
            int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SQLRDelete, para);
            if (rt > 0)
            {
                return "Item Deleted Successfully";
            }
            else
            {
                return "0";
            }
        }
    }
}