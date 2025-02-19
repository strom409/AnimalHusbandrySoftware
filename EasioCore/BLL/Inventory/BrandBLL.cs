using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class BrandBLL
    {
        public static List<StockBrands> getBList()
        {
            List<StockBrands> SC = new List<StockBrands>();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockBrands order by BName  ");

            foreach (DataRow dr in dss.Tables[0].Rows)
            {
                SC.Add(new StockBrands()
                {
                   BID = Int64.Parse(dr["BID"].ToString()),
                    BName = dr["BName"].ToString(),
                    UserName= dr["UserName"].ToString(),
                    UpdatedBy= dr["UpdatedBy"].ToString()


                });
            }

            return SC;
        }

        public static StockBrands getBOnID(long id)
        {
            SqlParameter pr = new SqlParameter("@ID", id);
            StockBrands SC = new StockBrands();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockBrands where BID=@ID ", pr);
            DataRow dr = dss.Tables[0].Rows[0];
            SC.BID= Int64.Parse(dr["BID"].ToString());
            SC.BName = dr["BName"].ToString();
            SC.UserName = dr["UserName"].ToString();
            SC.UpdatedBy = dr["UpdatedBy"].ToString();


            return SC;
        }

        public static string addNewB(StockBrands CL)
        {
            int val = 0;
            SqlParameter[] pa = {
                new SqlParameter("@CName",CL.BName),
                new SqlParameter("@UN",CL.UserName)

                 };
            string SqlQuery = "select count(*) as val from StockBrands where BName=@CName";

            string SqlInsert = "insert into StockBrands (BName,UserName) values (@CName,@UN )";

            val = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, SqlQuery, pa);




            if (val > 0)
            {
                return "Duplicate Brand name not allowed!";
            }
            else
            {
                // add new Class
                val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlInsert, pa);

                if (val > 0)
                {
                    return "Brand added successfully";
                }
                else
                {
                    return "Brand not added!";
                }


            }




            return "API Error!";
        }

        public static string updateB(StockBrands CL)
        {
            int val = 0;
            SqlParameter[] pa = {
                new SqlParameter("@CatID",CL.BID),
                new SqlParameter("@CName",CL.BName),
                new SqlParameter("@UName",CL.UpdatedBy),

                 };
            string SqlQuery = "select count(*) as val from StockBrands where BName=@CName   and BID!=@CatID";

            string SqlUpdate = "update StockBrands set BName=@CName,UpdatedBy=@UName  where BID=@CatID ";

            val = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, SqlQuery, pa);

            if (val > 0)
            {
                return "Duplicate Brand name not allowed!";
            }
            else
            {
                // Update Class
                val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlUpdate, pa);

                if (val > 0)
                {
                    return "Brand updated successfully";
                }
                else
                {
                    return "Update transaction  failed!";
                }


            }




            return "API Error!";


        }
        public static string deleteB(long ID)
        {
            return "Delete Request Recived but not processed!";

        }

        // Bellow Funtions for Stock Unit

        public static List<StockUnits> getUList()
        {
            List<StockUnits> SC = new List<StockUnits>();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockUnits order by SUnitName  ");

            foreach (DataRow dr in dss.Tables[0].Rows)
            {
                SC.Add(new StockUnits()
                {
                    SUID = Int64.Parse(dr["SUID"].ToString()),
                   SUnitName = dr["SUnitName"].ToString(),
                    UserName = dr["UserName"].ToString(),
                    UpdatedBy = dr["UpdatedBy"].ToString()


                });
            }

            return SC;
        }

        public static StockUnits getUOnID(long id)
        {
            SqlParameter pr = new SqlParameter("@ID", id);
            StockUnits SC = new StockUnits();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockUnits where SUID=@ID ", pr);
            DataRow dr = dss.Tables[0].Rows[0];
            SC.SUID = Int64.Parse(dr["SUID"].ToString());
            SC.SUnitName = dr["SUnitName"].ToString();
            SC.UserName = dr["UserName"].ToString();
            SC.UpdatedBy = dr["UpdatedBy"].ToString();


            return SC;
        }

        public static string addNewU(StockUnits CL)
        {
            int val = 0;
            SqlParameter[] pa = {
                new SqlParameter("@CName",CL.SUnitName),
                new SqlParameter("@UN",CL.UserName)

                 };
            string SqlQuery = "select count(*) as val from StockUnits where SUnitName=@CName";

            string SqlInsert = "insert into StockUnits (SUnitName,UserName) values (@CName,@UN )";

            val = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, SqlQuery, pa);




            if (val > 0)
            {
                return "Duplicate Brand name not allowed!";
            }
            else
            {
                // add new Class
                val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlInsert, pa);

                if (val > 0)
                {
                    return "Brand added successfully";
                }
                else
                {
                    return "Brand not added!";
                }


            }




            return "API Error!";
        }
    }
}