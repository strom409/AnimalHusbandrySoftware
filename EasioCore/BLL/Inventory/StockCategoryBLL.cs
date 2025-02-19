using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class StockCatagoryBLL
    {
        public static List<StockCategory> getSCList()
        {
            List<StockCategory> SC = new List<StockCategory>();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockCategory where IsDeleted='false' order by CatName  ");

            foreach (DataRow dr in dss.Tables[0].Rows)
            {
                SC.Add(new StockCategory()
                {
                    CatID = Int64.Parse(dr["CatID"].ToString()),
                    CatName = dr["CatName"].ToString(),


                });
            }

            return SC;
        }

        public static StockCategory getSCOnID(long id)
        {
            SqlParameter pr = new SqlParameter("@ID", id);
            StockCategory SC = new StockCategory();
            DataSet dss = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from StockCategory where CatID=@ID and IsDeleted='false' order by CatName  ", pr);
            DataRow dr = dss.Tables[0].Rows[0];
            SC.CatID = Int64.Parse(dr["CatID"].ToString());
            SC.CatName = dr["CatName"].ToString();


            return SC;
        }

        public static string addNewSC(StockCategory CL)
        {
            int val = 0;
            SqlParameter[] pa = {
                new SqlParameter("@CName",CL.CatName),
                new SqlParameter("@UN",CL.UserName)

                 };
            string SqlQuery = "select count(*) as val from StockCategory where CatName=@CName";

            string SqlInsert = "insert into StockCategory (CatName,UserName,IsDeleted ) values (@CName,@UN,'false' )";

            val = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, SqlQuery, pa);




            if (val > 0)
            {
                return "Duplicate Category name not allowed!";
            }
            else
            {
                // add new Class
                val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlInsert, pa);

                if (val > 0)
                {
                    return "Category added successfully";
                }
                else
                {
                    return "Category not added!";
                }


            }




            return "API Error!";
        }

        public static string updateSC(StockCategory CL)
        {
            int val = 0;
            SqlParameter[] pa = {
                new SqlParameter("@CatID",CL.CatID),
                new SqlParameter("@CName",CL.CatName),
                new SqlParameter("@UName",CL.UserName),

                 };
            string SqlQuery = "select count(*) as val from StockCategory where CatName=@CName   and CatID!=@CatID";

            string SqlUpdate = "update StockCategory set CatName=@CName,UserName=@UName  where CatID=@CatID ";

            val = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, SqlQuery, pa);

            if (val > 0)
            {
                return "Duplicate Category name not allowed!";
            }
            else
            {
                // Update Class
                val = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, SqlUpdate, pa);

                if (val > 0)
                {
                    return "Category updated successfully";
                }
                else
                {
                    return "Update transaction  failed!";
                }


            }




            return "API Error!";


        }
        public static string deleteSC(long ID)
        {
            return "Delete Request Recived but not processed!";

        }
    }
}