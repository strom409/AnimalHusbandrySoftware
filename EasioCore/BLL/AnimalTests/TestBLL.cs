using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class TestBLL
    {

        public static Response GetTestListOnCatID(string TCIDFK)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<Test> md = new List<Test>();
                SqlParameter mid = new SqlParameter("@TCIDFK", TCIDFK);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where TestCategoryIDFK = @TCIDFK and IsDeleted='false'", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new Test()
                    {

                        TestID = Convert.ToInt64(dr["TestID"].ToString()),
                        TestName = dr["TestName"].ToString(),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString()),
                       // TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                        UnitName= dr["UnitName"].ToString(),
                        NormalRange= dr["NormalRange"].ToString(),
                       IsAvailable= Convert.ToBoolean(dr["IsAvailable"].ToString()),
                        UserName = dr["UserName"].ToString(),
                       UpdatedBy= dr["UpdatedBy"].ToString(),
                     //  UpdatedOn= Convert.ToDateTime( String.IsNullOrEmpty( dr["UpdatedOn"].ToString())?DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                       IsDeleted= Convert.ToBoolean( dr["IsDeleted"].ToString()),
                       MinRange= Convert.ToDecimal(dr["MinRange"].ToString()),
                       MaxRange = Convert.ToDecimal( dr["MaxRange"].ToString()),
                      // ManualReport= dr["MDIDFK"].ToString(),
                      Shortcode= dr["Shortcode"].ToString(),
                       // RTypeIDFK = dr["RTypeIDFK"].ToString(),
                       // SortNo = Int32.Parse(dr["SortNo"].ToString()),
                       // LabIDFK = dr["LabIDFK"].ToString()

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


        public static Response GetTestListOnLabID(string LabIDFK)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<Test> md = new List<Test>();
                SqlParameter mid = new SqlParameter("@TCIDFK", LabIDFK);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where LabIDFK = @TCIDFK and IsDeleted='false'", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new Test()
                    {

                        TestID = Convert.ToInt64(dr["TestID"].ToString()),
                        TestName = dr["TestName"].ToString(),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString()),
                        TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                        UnitName = dr["UnitName"].ToString(),
                        NormalRange = dr["NormalRange"].ToString(),
                        IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString()),
                        MinRange = Convert.ToDecimal(dr["MinRange"].ToString()),
                        MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString()),
                        // ManualReport= dr["MDIDFK"].ToString(),
                        Shortcode = dr["Shortcode"].ToString(),
                        RTypeIDFK = dr["RTypeIDFK"].ToString(),
                        SortNo = Int32.Parse(dr["SortNo"].ToString()),
                        LabIDFK = dr["LabIDFK"].ToString()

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

        public static Response GetAllTestList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

              

                List<Test> md = new List<Test>();
                
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where  IsDeleted='false'  order by TestName,TestCategoryIDFK");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new Test()
                    {

                        TestID = Convert.ToInt64(dr["TestID"].ToString()),
                        TestName = dr["TestName"].ToString(),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString()),
                       // TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                        UnitName = dr["UnitName"].ToString(),
                        NormalRange = dr["NormalRange"].ToString(),
                        IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                       // UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                       // IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString()),
                      //  MinRange = Convert.ToDecimal(dr["MinRange"].ToString()),
                      //  MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString()),
                        // ManualReport= dr["MDIDFK"].ToString(),
                        Shortcode = dr["Shortcode"].ToString(),
                       // RTypeIDFK = dr["RTypeIDFK"].ToString(),
                       // SortNo = Int32.Parse(dr["SortNo"].ToString()),
                       // LabIDFK = dr["LabIDFK"].ToString()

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

        public static Response GetAllTestsAndCatgsList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<Test> md = new List<Test>();

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where  IsDeleted='false' order by TestName");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new Test()
                    {

                        TestID = Convert.ToInt64(dr["TestID"].ToString()),
                        TestName = dr["TestName"].ToString(),
                   
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString()),
                       // TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                        UnitName = dr["UnitName"].ToString(),
                        NormalRange = dr["NormalRange"].ToString(),
                        IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                       // UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString()),
                        MinRange = Convert.ToDecimal(dr["MinRange"].ToString()),
                        MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString()),
                        // ManualReport= dr["MDIDFK"].ToString(),
                        Shortcode = dr["Shortcode"].ToString(),
                      //  RTypeIDFK = dr["RTypeIDFK"].ToString(),
                      //  SortNo = Int32.Parse(dr["SortNo"].ToString()),
                       // LabIDFK = dr["LabIDFK"].ToString()

                    });

                }

                if (md.Count > 0)
                {
                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = md;
                }


                // GET TEST CATEGORIES / TEST PROPFILES
                ////ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from TestCategory where IsDeleted='false' order by TestCategoryName");
                ////foreach (DataRow dr in ds.Tables[0].Rows)
                ////{
                ////    md.Add(new Test()
                ////    {

                ////        TestID = 0,// Convert.ToInt64(dr["TestID"].ToString()),
                ////        TestName = dr["TestCategoryName"].ToString(),

                ////        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                ////        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryID"].ToString()),
                ////        TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                ////        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                ////        //UnitName = dr["UnitName"].ToString(),
                ////        //NormalRange = dr["NormalRange"].ToString(),
                ////        //IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString()),
                ////        //UserName = dr["UserName"].ToString(),
                ////        //UpdatedBy = dr["UpdatedBy"].ToString(),
                ////        //UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                ////        //IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString()),
                ////        //MinRange = Convert.ToDecimal(dr["MinRange"].ToString()),
                ////        //MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString()),
                ////        //// ManualReport= dr["MDIDFK"].ToString(),
                ////        //Shortcode = dr["Shortcode"].ToString(),
                ////        //RTypeIDFK = dr["RTypeIDFK"].ToString(),
                ////        SortNo =0,// Int32.Parse(dr["SortNo"].ToString()),
                ////        LabIDFK = dr["LIDFK"].ToString()

                ////    }) ;

                ////}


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
        public static Response GetTestListOnCatIDOnlyDescriptive(string TCIDFK)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<Test> md = new List<Test>();
                SqlParameter mid = new SqlParameter("@TCIDFK", TCIDFK);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where TestCategoryIDFK = @TCIDFK and RTypeIDFK!=1 and IsDeleted='false'", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new Test()
                    {

                        TestID = Convert.ToInt64(dr["TestID"].ToString()),
                        TestName = dr["TestName"].ToString(),
                        Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString()),
                        TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString()),
                        TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString()),
                        MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString()),
                        UnitName = dr["UnitName"].ToString(),
                        NormalRange = dr["NormalRange"].ToString(),
                        IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString()),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString()),
                        MinRange = Convert.ToDecimal(dr["MinRange"].ToString()),
                        MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString()),
                        // ManualReport= dr["MDIDFK"].ToString(),
                        Shortcode = dr["Shortcode"].ToString(),
                        RTypeIDFK = dr["RTypeIDFK"].ToString(),
                        SortNo = Int32.Parse( dr["SortNo"].ToString()),
                        LabIDFK = dr["LabIDFK"].ToString()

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

        public static Response GetTestOnID(string TID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                Test md = new Test();
                SqlParameter mid = new SqlParameter("@TID", TID);
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Tests where TestID = @TID", mid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {

                    md.TestID = Convert.ToInt64(dr["TestID"].ToString());
                    md.TestName = dr["TestName"].ToString();
                    md.Rate = Convert.ToDecimal(String.IsNullOrEmpty(dr["Rate"].ToString()) ? "0" : dr["Rate"].ToString());
                    md.TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"].ToString());
                 //   md.TestgroupIDFK = Convert.ToInt64(dr["TestgroupIDFK"].ToString());
                    md.MDIDFK = Convert.ToInt64(dr["MDIDFK"].ToString());

                    md.UnitName = dr["UnitName"].ToString();
                    md.NormalRange = dr["NormalRange"].ToString();
                   // md.IsAvailable = Convert.ToBoolean(dr["IsAvailable"].ToString());
                    md.UserName = dr["UserName"].ToString();
                    md.UpdatedBy = dr["UpdatedBy"].ToString();
                  //  md.UpdatedOn = Convert.ToDateTime(String.IsNullOrEmpty(dr["UpdatedOn"].ToString()) ? DateTime.Now.Date.ToString() : dr["UpdatedOn"].ToString());
                    md.IsDeleted = Convert.ToBoolean(dr["IsDeleted"].ToString());
                    md.MinRange = Convert.ToDecimal(dr["MinRange"].ToString());
                    md.MaxRange = Convert.ToDecimal(dr["MaxRange"].ToString());
                    md.ManualReport = dr["ManualReport"].ToString();
                 //   md.Method = dr["Method"].ToString();
                    md.SortNo =int.Parse( String.IsNullOrEmpty( dr["SortNo"].ToString()) ? "0": dr["SortNo"].ToString() );
                   // md.RTypeIDFK = dr["RTypeIDFK"].ToString();
                  //  md.ItemIDFK = dr["ItemIDFK"].ToString();
                    md.Shortcode = dr["Shortcode"].ToString();
                   // md.RTypeIDFK = dr["RTypeIDFK"].ToString();
                   // md.SortNo = Int32.Parse(dr["SortNo"].ToString());
                    //md.LabIDFK = dr["LabIDFK"].ToString();

                }

                // Data from TestProp table for Labs
                //ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text, "select * from TestProp inner join AgeGroup on AGID=AGIDFK where TIDFK=@TID", mid);

                //List<TestProp> tp = new List<TestProp>();
                //foreach(DataRow drT in ds.Tables[0].Rows)
                //{
                //    tp.Add(new TestProp()
                //    { 
                //        TPID=drT["TPID"].ToString(),
                //        TIDFK=drT["TIDFK"].ToString(),
                //        RefRange=drT["RefRange"].ToString(),
                //        AGIDFK=drT["AGIDFK"].ToString(),
                //        MinVal=drT["MinVal"].ToString(),
                //        MaxVal=drT["MaxVal"].ToString(),
                //        AgeName=drT["AgeName"].ToString(),
                //    }
                //    );
                //}
                //if (tp.Count > 0)
                //    md.TP = tp;


                if (md.TestID > 0)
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

        public static Response AddNewTest(Test tt)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction Failed!" };
            try
            {
                List<TestProp> tp = tt.TP; // List Test Properties for TestProp Table

                SqlParameter[] param = { 
                
                    new SqlParameter("@TestID",tt.TestID),
                    new SqlParameter("@TestName",tt.TestName),
                    new SqlParameter("@TestCategoryIDFK",tt.TestCategoryIDFK),
                   // new SqlParameter("@TestgroupIDFK",tt.TestgroupIDFK),
                    new SqlParameter("@MDIDFK",tt.MDIDFK),
                    new SqlParameter("@UnitName",tt.UnitName),
                    new SqlParameter("@NormalRange",tt.NormalRange),
                    new SqlParameter("@Rate",tt.Rate),
                    new SqlParameter("@IsAvailable",true),
                    new SqlParameter("@UserName",tt.UserName),
                    new SqlParameter("@UpdatedBy",tt.UpdatedBy),
                    new SqlParameter("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                    new SqlParameter("@IsDeleted",false),
                    new SqlParameter("@MinRange",tt.MinRange),
                    new SqlParameter("@MaxRange",tt.MaxRange),
                    new SqlParameter("@Shortcode",tt.Shortcode),
                    new SqlParameter("@ManualReport",tt.ManualReport),
                    new SqlParameter("@Method",tt.Method),
                    new SqlParameter("@ItemIDFK",tt.ItemIDFK),
                    new SqlParameter("@SortNo",tt.SortNo),
                    new SqlParameter("@RTypeIDFK","0"),
                    new SqlParameter("@LabIDFK","0")
                   
                                    };
               

                string dup = "select count(*) from Tests where TestName=@TestName and TestCategoryIDFK=@TestCategoryIDFK and IsDeleted='false'";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect,CommandType.Text,dup,param);
                if(x==0)
                {
                    dup = "insert into Tests (TestName,TestCategoryIDFK,MDIDFK,UnitName,NormalRange,Rate,IsAvailable,UserName,IsDeleted,MinRange,MaxRange,Shortcode,ManualReport,Method,ItemIDFK,SortNo,RTypeIDFK,LabIDFK)  values (@TestName,@TestCategoryIDFK,@MDIDFK,@UnitName,@NormalRange,@Rate,'true',@UserName,'false',@MinRange,@MaxRange,@Shortcode,@ManualReport,@Method,@ItemIDFK,@SortNo,@RTypeIDFK,@LabIDFK);" +
                        " select max(TestID) as TestID from Tests where TestName=@TestName and TestCategoryIDFK=@TestCategoryIDFK ";

                   DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, dup, param);

                    DataRow dr = ds.Tables[0].Rows[0];
                    if (String.IsNullOrEmpty(dr["TestID"].ToString()))
                    {
                        rp.Status = 0; rp.Message = "Test Not Added!";
                    }
                    x = Int32.Parse(dr["TestID"].ToString());


                    if(x>0)
                    { rp.Status = 1;rp.Message = "Test Added Successfully"; }
                    else
                    { rp.Status = 0; rp.Message = "Test Not Added!"; }


                    // // Add TestProp If Test Properties found, only for Lab Tests
                    if (tp!=null && tp.Count>0)
                    {
                        foreach(TestProp tProp in tp)
                        {
                            SqlParameter[] paramB = 
                                {
                                new SqlParameter("@AGIDFK",tProp.AGIDFK),
                                new SqlParameter("@RTYPEIDFK",tProp.RTYPEIDFK),
                                new SqlParameter("@MinVal",tProp.MinVal),
                                new SqlParameter("@MaxVal",tProp.MaxVal),
                                new SqlParameter("@ResultType",tProp.ResultType),
                                new SqlParameter("@TIDFK",x), //TestID
                                new SqlParameter("@RefRange",tProp.RefRange), 

                            };
                            string sql = "insert into TestProp (AGIDFK,RTYPEIDFK,MinVal,MaxVal,ResultType,TIDFK,RefRange) values (@AGIDFK,@RTYPEIDFK,@MinVal,@MaxVal,@ResultType,@TIDFK,@RefRange)";
                            SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,sql,paramB);
                        }
                    }

                    return rp;
                }
                else
                {
                    rp.Message = tt.TestName +" Already Exists!";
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

        public static Response UpdateNewTest(Test tt)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction Falied!" };
            try
            {
                SqlParameter[] param = {

                    new SqlParameter("@TestID",tt.TestID),
                    new SqlParameter("@TestName",tt.TestName),
                    new SqlParameter("@TestCategoryIDFK",tt.TestCategoryIDFK),
                    //new SqlParameter("@TestgroupIDFK",tt.TestgroupIDFK),
                    new SqlParameter("@MDIDFK",tt.MDIDFK),
                    new SqlParameter("@UnitName",tt.UnitName),
                    new SqlParameter("@NormalRange",tt.NormalRange),
                    new SqlParameter("@Rate",tt.Rate),
                    new SqlParameter("@IsAvailable",tt.IsAvailable),
                    new SqlParameter("@UserName",tt.UserName),
                    new SqlParameter("@UpdatedBy",tt.UpdatedBy),
                    new SqlParameter("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                    new SqlParameter("@IsDeleted",tt.IsDeleted),
                    new SqlParameter("@MinRange",tt.MinRange),
                    new SqlParameter("@MaxRange",tt.MaxRange),
                    new SqlParameter("@Shortcode",tt.Shortcode),
                    new SqlParameter("@ManualReport",tt.ManualReport),
                    new SqlParameter("@Method",tt.Method),
                   // new SqlParameter("@ItemIDFK",tt.ItemIDFK),
                    new SqlParameter("@SortNo",tt.SortNo),
                   // new SqlParameter("@RTypeIDFK",tt.RTypeIDFK),
                    

                                    };
                string dup = "select count(*) from Tests where TestName=@TestName and TestCategoryIDFK=@TestCategoryIDFK and IsDeleted='false' and TestID!=@TestID";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, param);
                if (x == 0)
                {
                    dup = "update Tests set TestName=@TestName,UnitName=@UnitName,NormalRange=@NormalRange,Rate=@Rate,IsAvailable=@IsAvailable,IsDeleted=@IsDeleted,MinRange=@MinRange,MaxRange=@MaxRange,Shortcode=@Shortcode,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn,Method=@Method,SortNo=@SortNo WHERE  TestID=@TestID";

                    x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, dup, param);
                    if (x > 0)
                    { rp.Status = 1; rp.Message = "Test Updated Successfully"; }
                    else
                    { rp.Status = 0; rp.Message = "Test Not Updated!"; }

                    // // Add TestProp If Test Properties found, only for Lab Tests
                    //List<TestProp> tp = tt.TP; // List of Test Properties for TestProp Table
                    //if (tp!=null && tp.Count>0)
                    //{
                    //    foreach (TestProp tProp in tp)
                    //    {
                    //        SqlParameter[] paramB =
                    //            {
                    //            new SqlParameter("@TPID",tProp.TPID),
                    //            new SqlParameter("@AGIDFK",tProp.AGIDFK),
                    //            new SqlParameter("@RTYPEIDFK",tProp.RTYPEIDFK),
                    //            new SqlParameter("@MinVal",tProp.MinVal),
                    //            new SqlParameter("@MaxVal",tProp.MaxVal),
                    //            new SqlParameter("@ResultType",tProp.ResultType),
                    //           // new SqlParameter("@TIDFK",tProp.TIDFK), // Not Required for update process
                    //            new SqlParameter("@RefRange",tProp.RefRange),
                    //            new SqlParameter("@TIDFK",tt.TestID),

                    //        };
                    //        string sql = "update TestProp set AGIDFK=@AGIDFK,RTYPEIDFK=@RTYPEIDFK,MinVal=@MinVal,MaxVal=@MaxVal,ResultType=@ResultType,RefRange=@RefRange where TPID=@TPID";
                    //        if(tProp.TPID=="0") // If New Property added
                    //        {
                    //             sql = "insert into TestProp (AGIDFK,RTYPEIDFK,MinVal,MaxVal,ResultType,TIDFK,RefRange) values (@AGIDFK,@RTYPEIDFK,@MinVal,@MaxVal,@ResultType,@TIDFK,@RefRange)";
                    //        }
                    //        SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, paramB);
                    //    }
                    //}

                }
                else
                {
                    rp.Message = tt.TestName + " Already Exists!";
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

        public static Response UpdateTestReportTemplate(Test tt)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction Falied!" };
            try
            {
                SqlParameter[] param = {

                    new SqlParameter("@TestID",tt.TestID),
                    new SqlParameter("@TestName",tt.TestName),
                    new SqlParameter("@TestCategoryIDFK",tt.TestCategoryIDFK),
                    new SqlParameter("@TestgroupIDFK",tt.TestgroupIDFK),
                    new SqlParameter("@MDIDFK",tt.MDIDFK),
                    new SqlParameter("@UnitName",tt.UnitName),
                    new SqlParameter("@NormalRange",tt.NormalRange),
                    new SqlParameter("@Rate",tt.Rate),
                    new SqlParameter("@IsAvailable",tt.IsAvailable),
                    new SqlParameter("@UserName",tt.UserName),
                    new SqlParameter("@UpdatedBy",tt.UpdatedBy),
                    new SqlParameter("@UpdatedOn",tt.UpdatedOn),
                    new SqlParameter("@IsDeleted",tt.IsDeleted),
                    new SqlParameter("@MinRange",tt.MinRange),
                    new SqlParameter("@MaxRange",tt.MaxRange),
                    new SqlParameter("@Shortcode",tt.Shortcode),
                    new SqlParameter("@ManualReport",tt.ManualReport),
                    new SqlParameter("@Method",tt.Method),
                    new SqlParameter("@ItemIDFK",tt.ItemIDFK),
                    new SqlParameter("@SortNo",tt.SortNo),
                    new SqlParameter("@RTypeIDFK",tt.RTypeIDFK),


                                    };


                string dup = "update Tests set ManualReport=@ManualReport,UpdatedBy=@UpdatedBy,UpdatedOn=@UpdatedOn,Method=@Method WHERE  TestID=@TestID";

                int x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, dup, param);
                if (x > 0)
                { rp.Status = 1; rp.Message = "Test Report Template Updated Successfully"; }
                else
                { rp.Status = 0; rp.Message = "Test Report Template Not Updated!"; }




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

        public static Response DeleteTest(Test tt)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Transaction Falied!" };
            try
            {
                SqlParameter param = new SqlParameter("@TestID",tt.TestID);

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect,CommandType.Text, "select Count (PatientTestDetailID) from PatientTestDetails where TestIDFK=@TestID", param);
                if(dup==0)
                {
                    int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,CommandType.Text,"delete from Tests where TestID=@TestID; ",param);
                    if(rt>0)
                    {
                        rp.Status = 1;
                        rp.Message = "Test deleted successfully";
                        
                    }
                }
                else
                {
                    rp.Message = "Test is in use , can't be deleted !";
                    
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