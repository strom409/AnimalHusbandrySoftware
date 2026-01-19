using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
namespace EasioCore
{
    public class TestBLLMaster
    {




        #region 
        // Test Category BLL
        public static Response GetTestCategoryList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<TestCategory> md = new List<TestCategory>();
              //  SqlParameter mid = new SqlParameter("@TGIDFK", TGIDFK);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory ");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new TestCategory()
                    {

                        TestCategoryID = Convert.ToInt64(dr["TestCategoryID"].ToString()),
                        TestCategoryName = dr["TestCategoryName"].ToString(),
                       // TestgroupIDFK = Convert.ToInt64(String.IsNullOrEmpty(dr["TestgroupIDFK"].ToString())? "0": dr["TestgroupIDFK"].ToString()),
                       // MDIDFK= (String.IsNullOrEmpty(dr["MDIDFK"].ToString()) ? "0" : dr["MDIDFK"].ToString()),
                       // IsPrimary = Convert.ToInt32(String.IsNullOrEmpty(dr["IsPrimary"].ToString()) ? "0" : dr["IsPrimary"].ToString()),
                     //  Rate= Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                    //   IsDeleted= Convert.ToBoolean(String.IsNullOrEmpty(dr["IsDeleted"].ToString()) ? "false" : dr["IsDeleted"].ToString()),
                    //   TestList= String.IsNullOrEmpty(dr["TestList"].ToString()) ? "0" : dr["TestList"].ToString(),
                   //    RType= String.IsNullOrEmpty(dr["RType"].ToString()) ? "1" : dr["RType"].ToString(),
                    ////   Line1= dr["Line1"].ToString(),
                    ////   InterP= dr["InterP"].ToString(),
                    //   LastModifiedBy= dr["LastModifiedBy"].ToString(),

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
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }

        public static Response GetTestCategoryOnID(string CID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                TestCategory md = new TestCategory();
                SqlParameter mid = new SqlParameter("@CID", CID);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory where TestCategoryID=@CID", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {


                    md.TestCategoryID = Convert.ToInt64(dr["TestCategoryID"].ToString());
                    md.TestCategoryName = dr["TestCategoryName"].ToString();
                    md.TestgroupIDFK = Convert.ToInt64(String.IsNullOrEmpty(dr["TestgroupIDFK"].ToString()) ? "0" : dr["TestgroupIDFK"].ToString());
                    md.IsPrimary = Convert.ToInt32(String.IsNullOrEmpty(dr["IsPrimary"].ToString()) ? "0" : dr["IsPrimary"].ToString());
                    md.Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString());
                    md.IsDeleted = Convert.ToBoolean(String.IsNullOrEmpty(dr["IsDeleted"].ToString()) ? "false" : dr["IsDeleted"].ToString());
                    md.MDIDFK = (String.IsNullOrEmpty(dr["MDIDFK"].ToString()) ? "0" : dr["MDIDFK"].ToString());
                    md.TestList = (String.IsNullOrEmpty(dr["TestList"].ToString()) ? "0" : dr["TestList"].ToString());
                    md.RType = (String.IsNullOrEmpty(dr["RType"].ToString()) ? "1" : dr["RType"].ToString());
                    md.Line1 = dr["Line1"].ToString();
                    md.InterP = dr["InterP"].ToString();
                    md.IsActive = dr["IsActive"].ToString();

                  

                }

                if (md.TestCategoryID > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }

        public static Response GetTestCategoryOnIDs(string CIDs) 
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<TestCategory> md = new List<TestCategory>();
                SqlParameter mid = new SqlParameter("@CID", CIDs);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory where TestCategoryID in (" + CIDs + ") and IsActive=1");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new TestCategory()
                    {

                       TestCategoryID = Convert.ToInt64(dr["TestCategoryID"].ToString()),
                    TestCategoryName = dr["TestCategoryName"].ToString(),
                    TestgroupIDFK = Convert.ToInt64(String.IsNullOrEmpty(dr["TestgroupIDFK"].ToString()) ? "0" : dr["TestgroupIDFK"].ToString()),
                    IsPrimary = Convert.ToInt32(String.IsNullOrEmpty(dr["IsPrimary"].ToString()) ? "0" : dr["IsPrimary"].ToString()),
                    Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                    IsDeleted = Convert.ToBoolean(String.IsNullOrEmpty(dr["IsDeleted"].ToString()) ? "false" : dr["IsDeleted"].ToString()),
                   MDIDFK = (String.IsNullOrEmpty(dr["MDIDFK"].ToString()) ? "0" : dr["MDIDFK"].ToString()),
                    TestList = (String.IsNullOrEmpty(dr["TestList"].ToString()) ? "0" : dr["TestList"].ToString()),
                   RType = (String.IsNullOrEmpty(dr["RType"].ToString()) ? "1" : dr["RType"].ToString()),
                   Line1 = dr["Line1"].ToString(),
                   InterP = dr["InterP"].ToString()


                }
                        
                        
                        
                        );

                   



                }

                if (md.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }

        public static Response GetTestCategoryListOnLabID(string LID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<TestCategory> md = new List<TestCategory>();
                SqlParameter mid = new SqlParameter("@CID", LID);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory where LIDFK=@CID and IsDeleted='false' and IsActive=1 order by TestCategoryName", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new TestCategory()
                    {

                        TestCategoryID = Convert.ToInt64(dr["TestCategoryID"].ToString()),
                        TestCategoryName = dr["TestCategoryName"].ToString(),
                        TestgroupIDFK = Convert.ToInt64(String.IsNullOrEmpty(dr["TestgroupIDFK"].ToString()) ? "0" : dr["TestgroupIDFK"].ToString()),
                        IsPrimary = Convert.ToInt32(String.IsNullOrEmpty(dr["IsPrimary"].ToString()) ? "0" : dr["IsPrimary"].ToString()),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        IsDeleted = Convert.ToBoolean(String.IsNullOrEmpty(dr["IsDeleted"].ToString()) ? "false" : dr["IsDeleted"].ToString()),
                        MDIDFK = (String.IsNullOrEmpty(dr["MDIDFK"].ToString()) ? "0" : dr["MDIDFK"].ToString()),
                        TestList = (String.IsNullOrEmpty(dr["TestList"].ToString()) ? "0" : dr["TestList"].ToString()),
                        RType = (String.IsNullOrEmpty(dr["RType"].ToString()) ? "1" : dr["RType"].ToString()),
                        Line1 = dr["Line1"].ToString(),
                        InterP = dr["InterP"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        LastModifiedBy = dr["LastModifiedBy"].ToString(),
                       


                    }



                        );





                }

                if (md.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }

        public static Response GetAllTestCategoryList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<TestCategory> md = new List<TestCategory>();
                
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory where IsDeleted='false' and IsActive=1 order by TestCategoryName");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new TestCategory()
                    {

                        TestCategoryID = Convert.ToInt64(dr["TestCategoryID"].ToString()),
                        TestCategoryName = dr["TestCategoryName"].ToString(),
                        TestgroupIDFK = Convert.ToInt64(String.IsNullOrEmpty(dr["TestgroupIDFK"].ToString()) ? "0" : dr["TestgroupIDFK"].ToString()),
                        IsPrimary = Convert.ToInt32(String.IsNullOrEmpty(dr["IsPrimary"].ToString()) ? "0" : dr["IsPrimary"].ToString()),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        IsDeleted = Convert.ToBoolean(String.IsNullOrEmpty(dr["IsDeleted"].ToString()) ? "false" : dr["IsDeleted"].ToString()),
                        MDIDFK = (String.IsNullOrEmpty(dr["MDIDFK"].ToString()) ? "0" : dr["MDIDFK"].ToString()),
                        TestList = (String.IsNullOrEmpty(dr["TestList"].ToString()) ? "0" : dr["TestList"].ToString()),
                        RType = (String.IsNullOrEmpty(dr["RType"].ToString()) ? "1" : dr["RType"].ToString()),
                        Line1 = dr["Line1"].ToString(),
                        InterP = dr["InterP"].ToString(),
                        LabIDFK = dr["LIDFK"].ToString(),
                        IsActive = dr["IsActive"].ToString(),


                    }



                        );





                }

                if (md.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }
        public static Response AddTestCategory(TestCategory tc)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Profile Not Added!" };
            try
            {

                SqlParameter[] param = { 
                                              //new SqlParameter("@TestCategoryID", tc.TestCategoryID) ,
                                              new SqlParameter("@TestCategoryName", tc.TestCategoryName) ,
                                              new SqlParameter("@UserName", tc.UserName) ,
                                              new SqlParameter("@TestgroupIDFK", "0") ,
                                              new SqlParameter("@LastModifiedBy", "NA") ,
                                              new SqlParameter("@ManualReport", "NA" ),
                                              new SqlParameter("@IsDeleted", false) ,
                                              new SqlParameter("@InterP", "NA") ,
                                              new SqlParameter("@Line1", "NA") ,
                                              new SqlParameter("@Line2", "NA") ,
                                              new SqlParameter("@MDIDFK", "0") ,
                                              new SqlParameter("@IsPrimary", "0") ,
                                              new SqlParameter("@Rate","0") ,
                                              new SqlParameter("@LabIDFK","0") ,
                                              new SqlParameter("@TestList",String.IsNullOrEmpty(tc.TestList)? "0":tc.TestList) ,
                                              new SqlParameter("@RType",String.IsNullOrEmpty( tc.RType)? "1":tc.RType) ,
                                              new SqlParameter("@IsActive","1") ,
                                     };


                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect,CommandType.Text, "select count(TestCategoryID) from TestCategory where TestCategoryName=@TestCategoryName",param);
                if(dup>0)
                {
                    rp.Message = "Test Profile Already Added!";
                    return rp;
                }

                string sql = "INSERT INTO TestCategory (TestCategoryName   ,UserName,LastModifiedBy,ManualReport,IsDeleted,InterP,Line1,Line2,MDIDFK,IsPrimary,Rate,TestList,RType,LIDFK,IsActive) VALUES (@TestCategoryName,@UserName,@LastModifiedBy,@ManualReport,@IsDeleted,@InterP,@Line1,@Line2,@MDIDFK,@IsPrimary,@Rate,@TestList,@RType,@LabIDFK,1)";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql,param);
          

                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "Test Profile Added Successfully";
                    rp.ResponseData = null;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }
        public static Response UpdateTestCategory(TestCategory tc)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Profile Not Updated!" };
            try
            {

                SqlParameter[] param = {
                                              new SqlParameter("@TestCategoryID", tc.TestCategoryID) ,
                                              new SqlParameter("@TestCategoryName", tc.TestCategoryName) ,
                                              new SqlParameter("@UserName", tc.UserName) ,
                                              new SqlParameter("@TestgroupIDFK", tc.TestgroupIDFK) ,
                                              new SqlParameter("@LastModifiedBy", tc.LastModifiedBy) ,
                                              new SqlParameter("@ManualReport", tc.ManualReport) ,
                                              new SqlParameter("@IsDeleted", tc.IsDeleted) ,
                                              new SqlParameter("@InterP", tc.InterP) ,
                                              new SqlParameter("@Line1", tc.Line1) ,
                                              new SqlParameter("@Line2", tc.Line2) ,
                                              new SqlParameter("@MDIDFK", tc.MDIDFK) ,
                                              new SqlParameter("@IsPrimary", tc.IsPrimary) ,
                                              new SqlParameter("@Rate",tc.Rate) ,
                                                                                        
                                              new SqlParameter("@TestList",String.IsNullOrEmpty(tc.TestList)? "0":tc.TestList) ,
                                              new SqlParameter("@RType",String.IsNullOrEmpty( tc.RType)? "1":tc.RType) ,
                                              new SqlParameter("@IsActive",String.IsNullOrEmpty( tc.IsActive)? "1":tc.IsActive) ,
                                              
                                     };


                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, "select count(TestCategoryID) from TestCategory where TestCategoryName=@TestCategoryName and TestCategoryID !=@TestCategoryID ", param);
                if (dup > 0)
                {
                    rp.Message = "Duplicate  Profile not allowed!";
                    return rp;
                }

                string sql = "update TestCategory set  TestCategoryName =@TestCategoryName,LastModifiedBy=@LastModifiedBy,ManualReport=@ManualReport,InterP=@InterP where TestCategoryID =@TestCategoryID";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);


                if (rt > 0)
                {
                    bool isAval = true;
                    // Update Test Parametrs for IsAvailable and set it false
                    if(tc.IsActive=="1")
                    { 
                        sql = "update Tests set IsAvailable='True' where TestCategoryIDFK= @TestCategoryID";
                    }
                    else
                    {
                        sql = "update Tests set IsAvailable='False' where TestCategoryIDFK= @TestCategoryID";
                    }

                     SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);
                    rp.Status = 1;
                    rp.Message = "Test Profile Updated Successfully";
                    
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }
        public static Response DeleteTestCategory(TestCategory tc)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Profile Not Deleted!" };
            try
            {

                SqlParameter[] param = {
                                              new SqlParameter("@TestCategoryID", tc.TestCategoryID) ,
                                              new SqlParameter("@TestCategoryName", tc.TestCategoryName) ,
                                              new SqlParameter("@UserName", tc.UserName) ,
                                              new SqlParameter("@TestgroupIDFK", tc.TestgroupIDFK) ,
                                              new SqlParameter("@LastModifiedBy", tc.LastModifiedBy) ,
                                              new SqlParameter("@ManualReport", tc.ManualReport) ,
                                              new SqlParameter("@IsDeleted", tc.IsDeleted) ,
                                              new SqlParameter("@InterP", tc.InterP) ,
                                              new SqlParameter("@Line1", tc.Line1) ,
                                              new SqlParameter("@Line2", tc.Line2) ,
                                              new SqlParameter("@MDIDFK", tc.MDIDFK) ,
                                              new SqlParameter("@IsPrimary", tc.IsPrimary) ,
                                              new SqlParameter("@Rate",tc.Rate) ,
                                     };


                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, "select count( TestID) from Tests where TestCategoryIDFK=@TestCategoryID ", param);
                if (dup > 0)
                {
                    rp.Message = "This  Profile can't be deleted!";
                    return rp;
                }

                string sql = "delete from TestCategory where TestCategoryID =@TestCategoryID";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);


                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "Test Profile deleted successfully";

                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }
        #endregion
      
      

        public static Response GetLabs()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<Labs> lb = new List<Labs>();
                
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Labs");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    lb.Add(new Labs()
                    {

                        LID = dr["LID"].ToString(),
                        LabName = dr["LabName"].ToString(),


                    }); ; ;

                }

                if (lb.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = lb;
                }
                return rp;
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex;
                rp.ResponseData = null;
                return rp;
            }

        }
    }
}