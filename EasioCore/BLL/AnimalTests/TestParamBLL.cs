using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EasioCore.BLL.AnimalTests
{
    public class TestParamBLL
    {

        #region GET TEST PARAMS BY tpid
        public static async Task<Response> GetTestParamsByTPID(long tpid)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response
                {
                    IsSuccess = true,
                    Status = 0,
                    Message = "No Records Found!"
                };

                try
                {
                    // SQL QUERY
                    string qr = @"SELECT TPID, TestIDFK, ParamName, ParamCode,UnitName, ACIDFK,
                                 MinValue, MaxValue, RefRange, UpdatedOn, UpdatedBy
                          FROM TestParam
                          WHERE TPID = @TPID";

                    SqlParameter[] para =
                    {
                new SqlParameter("@TPID", tpid)
            };

                    DataSet ds = SqlHelper.ExecuteDataset(
                        SqlHelper.Connect,
                        CommandType.Text,
                        qr,
                        para
                    );

                    List<TestParam> md = new List<TestParam>();

                    if (ds.Tables.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            md.Add(new TestParam
                            {
                                TPID = Convert.ToInt64(dr["TPID"]),
                                TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                                ParamName = dr["ParamName"].ToString(),
                                ParamCode = dr["ParamCode"].ToString(),
                                UnitName = dr["UnitName"].ToString(),
                                ACIDFK = Convert.ToInt64(dr["ACIDFK"]),
                                MinValue = dr["MinValue"] != DBNull.Value ? Convert.ToDecimal(dr["MinValue"]) : (decimal?)null,
                                MaxValue = dr["MaxValue"] != DBNull.Value ? Convert.ToDecimal(dr["MaxValue"]) : (decimal?)null,
                                RefRange = dr["RefRange"].ToString(),
                                UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]),
                                UpdatedBy = dr["UpdatedBy"].ToString()
                            });
                        }
                    }

                    if (md.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "OK";
                        rp.ResponseData = md;
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    ErrorBLL.CreateErrorLog(new ErrorLog
                    {
                        Title = "Get TestParams By TPID",
                        PageName = "TestParam BLL",
                        Error = er.ToString()
                    });

                    return rp;
                }
            });
        }
        public static async Task<Response> GetTestParamsByTestIDFK(long testIdFk)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response
                {
                    IsSuccess = true,
                    Status = 0,
                    Message = "No Records Found!"
                };

                try
                {
                    // SQL QUERY
                    string qr = @"SELECT TPID, TestIDFK, ParamName, ParamCode, UnitName, ACIDFK,
                                 MinValue, MaxValue, RefRange, UpdatedOn, UpdatedBy
                          FROM TestParam
                          WHERE TestIDFK = @TestIDFK";

                    SqlParameter[] para =
                    {
                new SqlParameter("@TestIDFK", testIdFk)
            };

                    DataSet ds = SqlHelper.ExecuteDataset(
                        SqlHelper.Connect,
                        CommandType.Text,
                        qr,
                        para
                    );

                    List<TestParam> md = new List<TestParam>();

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            md.Add(new TestParam
                            {
                                TPID = Convert.ToInt64(dr["TPID"]),
                                TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                                ParamName = dr["ParamName"].ToString(),
                                ParamCode = dr["ParamCode"].ToString(),
                                UnitName = dr["UnitName"].ToString(),
                                ACIDFK = Convert.ToInt64(dr["ACIDFK"]),
                                MinValue = dr["MinValue"] != DBNull.Value ? Convert.ToDecimal(dr["MinValue"]) : (decimal?)null,
                                MaxValue = dr["MaxValue"] != DBNull.Value ? Convert.ToDecimal(dr["MaxValue"]) : (decimal?)null,
                                RefRange = dr["RefRange"].ToString(),
                                UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]),
                                UpdatedBy = dr["UpdatedBy"].ToString()
                            });
                        }
                    }

                    if (md.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "OK";
                        rp.ResponseData = md;
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    ErrorBLL.CreateErrorLog(new ErrorLog
                    {
                        Title = "Get TestParams By TestIDFK",
                        PageName = "TestParam BLL",
                        Error = er.ToString()
                    });

                    return rp;
                }
            });
        }
        public static async Task<Response> GetTestParamsByTestIDFKAndACIDFK(long testIdFk, long acidFk)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response
                {
                    IsSuccess = true,
                    Status = 0,
                    Message = "No Records Found!"
                };

                try
                {
                    // SQL QUERY
                    string qr = @"SELECT TPID, TestIDFK, ParamName, ParamCode, UnitName, ACIDFK,
                                 MinValue, MaxValue, RefRange, UpdatedOn, UpdatedBy
                          FROM TestParam
                          WHERE TestIDFK = @TestIDFK
                          AND ACIDFK = @ACIDFK";

                    SqlParameter[] para =
                    {
                new SqlParameter("@TestIDFK", testIdFk),
                new SqlParameter("@ACIDFK", acidFk)
            };

                    DataSet ds = SqlHelper.ExecuteDataset(
                        SqlHelper.Connect,
                        CommandType.Text,
                        qr,
                        para
                    );

                    List<TestParam> md = new List<TestParam>();

                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            md.Add(new TestParam
                            {
                                TPID = Convert.ToInt64(dr["TPID"]),
                                TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                                ParamName = dr["ParamName"].ToString(),
                                ParamCode = dr["ParamCode"].ToString(),
                                UnitName = dr["UnitName"].ToString(),
                                ACIDFK = Convert.ToInt64(dr["ACIDFK"]),
                                MinValue = dr["MinValue"] != DBNull.Value ? Convert.ToDecimal(dr["MinValue"]) : (decimal?)null,
                                MaxValue = dr["MaxValue"] != DBNull.Value ? Convert.ToDecimal(dr["MaxValue"]) : (decimal?)null,
                                RefRange = dr["RefRange"].ToString(),
                                UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]),
                                UpdatedBy = dr["UpdatedBy"].ToString()
                            });
                        }
                    }

                    if (md.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "OK";
                        rp.ResponseData = md;
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    ErrorBLL.CreateErrorLog(new ErrorLog
                    {
                        Title = "Get TestParams By TestIDFK And ACIDFK",
                        PageName = "TestParam BLL",
                        Error = er.ToString()
                    });

                    return rp;
                }
            });
        }

        #endregion

        #region GET ALL TEST PARAMS
        public static async Task<Response> GetAllTestParams()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    // SQL QUERY
                    string qr = @"SELECT TPID, TestIDFK, ParamName, ParamCode,UnitName, ACIDFK, MinValue, MaxValue, RefRange, UpdatedOn, UpdatedBy 
                                 FROM TestParam 
                                 ORDER BY ParamName";

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);
                    List<TestParam> md = new List<TestParam>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        md.Add(new TestParam()
                        {
                            TPID = Convert.ToInt64(dr["TPID"]),
                            TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                            ParamName = dr["ParamName"].ToString(),
                            ParamCode = dr["ParamCode"].ToString(),
                            UnitName = dr["UnitName"].ToString(),
                            ACIDFK = Convert.ToInt64(dr["ACIDFK"]),
                            MinValue = dr["MinValue"] != DBNull.Value ? Convert.ToDecimal(dr["MinValue"]) : (decimal?)null,
                            MaxValue = dr["MaxValue"] != DBNull.Value ? Convert.ToDecimal(dr["MaxValue"]) : (decimal?)null,
                            RefRange = dr["RefRange"].ToString(),
                            UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]),
                            UpdatedBy = dr["UpdatedBy"].ToString(),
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
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Get All TestParams";
                    el.PageName = "TestParam BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion

        #region ADD NEW TEST PARAM
        public static async Task<Response> AddNewTestParamAsync(TestParam testParam)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Registration Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrEmpty(testParam.ParamName) ||
                        string.IsNullOrEmpty(testParam.ParamCode) ||
                        string.IsNullOrEmpty(testParam.UnitName) ||
                        testParam.TestIDFK == 0 ||
                        testParam.ACIDFK == 0)
                    {
                        rp.Message = "Some Params missing! (ParamName, ParamCode, UnitName, TestIDFK, ACIDFK are required)";
                        return rp;
                    }


                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@TestIDFK", testParam.TestIDFK),
                        new SqlParameter("@ParamName", testParam.ParamName),
                        new SqlParameter("@ParamCode", testParam.ParamCode),
                        new SqlParameter("@UnitName", testParam.UnitName),
                        new SqlParameter("@ACIDFK", testParam.ACIDFK),
                        new SqlParameter("@MinValue", testParam.MinValue ?? (object)DBNull.Value),
                        new SqlParameter("@MaxValue", testParam.MaxValue ?? (object)DBNull.Value),
                        new SqlParameter("@RefRange", testParam.RefRange ?? (object)DBNull.Value),
                        new SqlParameter("@UpdatedOn", DateTime.Now),
                        new SqlParameter("@UpdatedBy", testParam.UpdatedBy ?? (object)DBNull.Value)
                    };

                    // DUPLICATE CHECK
                    string qrCheck = @"SELECT ISNULL(COUNT(TPID),0) 
                                     FROM TestParam 
                                     WHERE ParamName = @ParamName 
                                     AND TestIDFK = @TestIDFK
                                     AND ACIDFK = @ACIDFK";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      new SqlParameter[] {
                                                                          new SqlParameter("@ParamName", testParam.ParamName),
                                                                          new SqlParameter("@TestIDFK", testParam.TestIDFK),
                                                                          new SqlParameter("@ACIDFK", testParam.ACIDFK)
                                                                      }));

                    if (dup == 0)
                    {
                        // INSERT QUERY
                        string qrInsert = @"INSERT INTO TestParam
                                         (TestIDFK, ParamName, ParamCode,UnitName,ACIDFK, MinValue, MaxValue, RefRange, UpdatedOn, UpdatedBy) 
                                         VALUES 
                                         (@TestIDFK, @ParamName, @ParamCode,@UnitName, @ACIDFK, @MinValue, @MaxValue, @RefRange, @UpdatedOn, @UpdatedBy)";

                        int ins = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrInsert,
                                                            para);

                        if (ins > 0)
                        {
                            rp.Message = "TestParam Added Successfully";
                            rp.Status = 1;
                        }
                        else
                        {
                            rp.Message = "TestParam Registration Failed";
                        }
                    }
                    else
                    {
                        rp.Message = "TestParam with same name already exists for this test";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Add TestParam";
                    el.PageName = "TestParam BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion

        #region UPDATE TEST PARAM
        public static async Task<Response> UpdateTestParamAsync(TestParam testParam)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Update Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (testParam.TPID == 0 ||
                        string.IsNullOrEmpty(testParam.ParamName) ||
                        string.IsNullOrEmpty(testParam.ParamCode))
                       
                    {
                        rp.Message = "Some Params missing! (TPID, ParamName, ParamCode are required)";
                        return rp;
                    }

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@TPID", testParam.TPID),
                       
                        new SqlParameter("@ParamName", testParam.ParamName),
                        new SqlParameter("@ParamCode", testParam.ParamCode),
                        new SqlParameter("@UnitName", testParam.UnitName),
                        new SqlParameter("@MinValue", testParam.MinValue ?? (object)DBNull.Value),
                        new SqlParameter("@MaxValue", testParam.MaxValue ?? (object)DBNull.Value),
                        new SqlParameter("@RefRange", testParam.RefRange ?? (object)DBNull.Value),
                        new SqlParameter("@UpdatedOn", DateTime.Now),
                        new SqlParameter("@UpdatedBy", testParam.UpdatedBy ?? (object)DBNull.Value)
                    };

                    // CHECK IF RECORD EXISTS
                    string qrCheck = @"SELECT ISNULL(COUNT(TPID),0) 
                                     FROM TestParam
                                     WHERE TPID = @TPID";

                    int exists = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                        CommandType.Text,
                                                                        qrCheck,
                                                                        new SqlParameter[] {
                                                                            new SqlParameter("@TPID", testParam.TPID)
                                                                        }));

                    if (exists > 0)
                    {
                        // UPDATE QUERY
                        string qrUpdate = @"UPDATE TestParam 
                                         SET  
                                             ParamName = @ParamName, 
                                             ParamCode = @ParamCode, 
                                              UnitName=@UnitName,
                                             MinValue = @MinValue, 
                                             MaxValue = @MaxValue, 
                                             RefRange = @RefRange, 
                                             UpdatedOn = @UpdatedOn, 
                                             UpdatedBy = @UpdatedBy 
                                         WHERE TPID = @TPID";

                        int upd = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrUpdate,
                                                            para);

                        if (upd > 0)
                        {
                            rp.Message = "TestParam Updated Successfully";
                            rp.Status = 1;
                        }
                        else
                        {
                            rp.Message = "TestParam Update Failed";
                        }
                    }
                    else
                    {
                        rp.Message = "TestParam not found";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Update TestParam";
                    el.PageName = "TestParam BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion

        #region DELETE TEST PARAM
        public static async Task<Response> DeleteTestParamAsync(long tpid)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Delete Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (tpid == 0)
                    {
                        rp.Message = "TPID is required!";
                        return rp;
                    }

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@TPID", tpid)
                    };

                    // CHECK IF RECORD EXISTS
                    string qrCheck = @"SELECT ISNULL(COUNT(TPID),0) 
                                     FROM TestParam 
                                     WHERE TPID = @TPID";

                    int exists = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                        CommandType.Text,
                                                                        qrCheck,
                                                                        para));

                    if (exists > 0)
                    {
                        // DELETE QUERY
                        string qrDelete = @"DELETE FROM TestParam WHERE TPID = @TPID";

                        int del = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrDelete,
                                                            para);

                        if (del > 0)
                        {
                            rp.Message = "TestParam Deleted Successfully";
                            rp.Status = 1;
                        }
                        else
                        {
                            rp.Message = "TestParam Delete Failed";
                        }
                    }
                    else
                    {
                        rp.Message = "TestParam not found";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // Logging
                    ErrorLog el = new ErrorLog();
                    el.Title = "Delete TestParam";
                    el.PageName = "TestParam BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
    }
}