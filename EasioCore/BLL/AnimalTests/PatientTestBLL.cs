using EasioCore.BLL.AnimalTests;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace EasioCore.BLL.AnimalTests
{
    public class PatientTestBLL
    {

        public static Response AddNewPatientTest(PatientTest pt)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "Transaction Failed!"
            };

            try
            {
                #region Duplicate Check
                string dupQuery = @"
            SELECT COUNT(*)
            FROM PatientTest
            WHERE UIDIDFK = @UIDIDFK
              AND TestIDFK = @TestIDFK
              AND CAST(TestDate AS DATE) = CAST(@TestDate AS DATE)
              AND IsCancelled = 0";

                SqlParameter[] dupParam =
                {
            new SqlParameter("@UIDIDFK", pt.UIDIDFK),
            new SqlParameter("@TestIDFK", pt.TestIDFK),
            new SqlParameter("@TestDate", pt.TestDate)
        };

                int exists = Convert.ToInt32(
                    SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dupQuery, dupParam)
                );

                if (exists > 0)
                {
                    rp.IsSuccess = false;
                    rp.Message = "Duplicate Patient Test Already Exists!";
                    return rp;
                }
                #endregion

                #region Insert PatientTest
                SqlParameter[] param =
                {
            new SqlParameter("@UIDIDFK", pt.UIDIDFK),
            new SqlParameter("@TestIDFK", pt.TestIDFK),
            new SqlParameter("@TestName", pt.TestName),
            new SqlParameter("@TestDate", pt.TestDate),
            new SqlParameter("@TestCategoryIDFK", pt.TestCategoryIDFK),
            new SqlParameter("@UserName", pt.UserName),
            new SqlParameter("@UpdatedBy", pt.UpdatedBy),
            //new SqlParameter("@UpdatedOn", DateTime.Now),
            new SqlParameter("@IsCancelled", false),
            new SqlParameter("@TestReport", pt.TestReport ?? (object)DBNull.Value)
        };

                string insertTestQuery = @"
            INSERT INTO PatientTest
            (UIDIDFK, TestIDFK, TestName, Amount, TestDate,
             TestCategoryIDFK, UserName, UpdatedBy, IsCancelled, TestReport)
            VALUES
            (@UIDIDFK, @TestIDFK, @TestName, 0, @TestDate,
             @TestCategoryIDFK, @UserName, @UpdatedBy, @IsCancelled, @TestReport);

            SELECT SCOPE_IDENTITY();";

                object result = SqlHelper.ExecuteScalar(
                    SqlHelper.Connect, CommandType.Text, insertTestQuery, param
                );

                if (result == null || result == DBNull.Value)
                {
                    rp.IsSuccess = false;
                    rp.Message = "Patient Test Not Added!";
                    return rp;
                }

                long ptid = Convert.ToInt64(result);
                #endregion

                #region Check TestParam Exists
                string checkParamQuery = "SELECT COUNT(*) FROM TestParam WHERE TestIDFK = @TestIDFK";

                int paramCount = Convert.ToInt32(
                    SqlHelper.ExecuteScalar(
                        SqlHelper.Connect,
                        CommandType.Text,
                        checkParamQuery,
                        new SqlParameter("@TestIDFK", pt.TestIDFK)
                    )
                );
                #endregion

                #region Insert PatientTestParam (ONLY IF EXISTS)
                if (paramCount > 0)
                {
                    string insertParamQuery = @"
                INSERT INTO PatientTestParam
                (PTIDFK, UIDIDFK, TestIDFK, Result, TestStatus, UpdatedBy)
                SELECT
                    @PTIDFK,
                    @UIDIDFK,
                    tp.TestIDFK,
                    NULL AS Result,
                    'Pending' AS TestStatus,
                    @UpdatedBy
                    
                FROM TestParam tp
                WHERE tp.TestIDFK = @TestIDFK";

                    SqlParameter[] param2 =
                    {
                new SqlParameter("@PTIDFK", ptid),
                new SqlParameter("@UIDIDFK", pt.UIDIDFK),
                new SqlParameter("@TestIDFK", pt.TestIDFK),
                new SqlParameter("@UpdatedBy", pt.UpdatedBy)
            };

                    SqlHelper.ExecuteNonQuery(
                        SqlHelper.Connect,
                        CommandType.Text,
                        insertParamQuery,
                        param2
                    );
                }
                #endregion

                rp.Status = 1;
                rp.Message = "Patient Test Added Successfully!";
                rp.ResponseData = new { PTID = ptid };
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex.Message;

                // ERROR LOGGING
                ErrorLog el = new ErrorLog
                {
                    Title = "Add New Patient Test",
                    PageName = "PatientTest BLL",
                    Error = ex.ToString()
                };

                ErrorBLL.CreateErrorLog(el);
            }

            return rp;
        }
        public static async Task<Response> GetPatientTestsByUIDIDFK(long UIDIDFK)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "No Data Found",
                ResponseData = null
            };

            try
            {
                List<PatientTest> ptList = new List<PatientTest>();

                SqlParameter param = new SqlParameter("@UIDIDFK", UIDIDFK);

                DataSet ds = await Task.Run(() =>
                    SqlHelper.ExecuteDataset(
                        SqlHelper.Connect,
                        CommandType.Text,
                        @"
                SELECT * 
                FROM PatientTest
                WHERE UIDIDFK = @UIDIDFK
                AND IsCancelled = 0
                ORDER BY TestDate DESC;",
                        param
                    )
                );

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    foreach (DataRow dr in dt.Rows)
                    {
                        PatientTest pt = new PatientTest
                        {
                            PTID = Convert.ToInt64(dr["PTID"]),
                            UIDIDFK = Convert.ToInt64(dr["UIDIDFK"]),
                            TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                            TestName = dr["TestName"].ToString(),
                            Amount = Convert.ToDecimal(dr["Amount"]),
                            TestDate = Convert.ToDateTime(dr["TestDate"]),
                            TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"]),
                            UserName = dr["UserName"].ToString(),
                            UpdatedBy = dr["UpdatedBy"].ToString(),
                            UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]).ToString("yyyy-MM-dd"),
                            IsCancelled = Convert.ToBoolean(dr["IsCancelled"]),
                            TestReport = dr["TestReport"] == DBNull.Value ? null : dr["TestReport"].ToString()
                        };

                        ptList.Add(pt);
                    }

                    rp.Status = 1;
                    rp.Message = "Data Found Successfully!";
                    rp.ResponseData = ptList;
                }
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex.Message;

                // ERROR LOGGING
                ErrorLog el = new ErrorLog
                {
                    Title = "Get Patient Tests by UIDIDFK",
                    PageName = "PatientTest BLL",
                    Error = ex.ToString()
                };

                ErrorBLL.CreateErrorLog(el);
            }

            return rp;
        }
        public static async Task<Response> GetPatientTestsByTestIDFK(long TestIDFK)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "No Data Found",
                ResponseData = null
            };

            try
            {
                List<PatientTest> ptList = new List<PatientTest>();

                SqlParameter param = new SqlParameter("@TestIDFK", TestIDFK);

                DataSet ds = await Task.Run(() =>
                    SqlHelper.ExecuteDataset(
                        SqlHelper.Connect,
                        CommandType.Text,
                        @"
                SELECT * 
                FROM PatientTest
                WHERE TestIDFK = @TestIDFK
                ORDER BY TestDate DESC;",
                        param
                    )
                );

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];

                    foreach (DataRow dr in dt.Rows)
                    {
                        PatientTest pt = new PatientTest
                        {
                            PTID = Convert.ToInt64(dr["PTID"]),
                            UIDIDFK = Convert.ToInt64(dr["UIDIDFK"]),
                            TestIDFK = Convert.ToInt64(dr["TestIDFK"]),
                            TestName = dr["TestName"].ToString(),
                            Amount = Convert.ToDecimal(dr["Amount"]),
                            TestDate = Convert.ToDateTime(dr["TestDate"]),
                            TestCategoryIDFK = Convert.ToInt64(dr["TestCategoryIDFK"]),
                            UserName = dr["UserName"].ToString(),
                            UpdatedBy = dr["UpdatedBy"].ToString(),
                            UpdatedOn = Convert.ToDateTime(dr["UpdatedOn"]).ToString("yyyy-MM-dd"),
                            IsCancelled = Convert.ToBoolean(dr["IsCancelled"]),
                            TestReport = dr["TestReport"] == DBNull.Value
                                ? null
                                : dr["TestReport"].ToString()

                            // ❌ No TestParams
                        };

                        ptList.Add(pt);
                    }

                    rp.Status = 1;
                    rp.Message = "Data Found Successfully!";
                    rp.ResponseData = ptList;
                }
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex.Message;

                // ERROR LOGGING
                ErrorLog el = new ErrorLog
                {
                    Title = "Get Patient Tests by TestIDFK",
                    PageName = "PatientTest BLL",
                    Error = ex.ToString()
                };

                ErrorBLL.CreateErrorLog(el);
            }

            return rp;
        }
        public static Response DeletePatientTest(long PTID, string updatedBy)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "Patient Test Not Found!"
            };

            try
            {
                #region Check if PatientTest exists and get current status
                string checkQuery = "SELECT IsCancelled FROM PatientTest WHERE PTID = @PTID";
                SqlParameter[] checkParam = { new SqlParameter("@PTID", PTID) };

                object result = SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, checkQuery, checkParam);

                if (result == null || result == DBNull.Value)
                {
                    rp.Message = "Patient Test with ID " + PTID + " not found!";
                    return rp;
                }

                bool isAlreadyCancelled = Convert.ToBoolean(result);
                if (isAlreadyCancelled)
                {
                    rp.Message = "Patient Test with ID " + PTID + " is already cancelled!";
                    rp.Status = 2;
                    return rp;
                }
                #endregion

                #region Transaction - Update both tables
                using (SqlConnection connection = new SqlConnection(SqlHelper.Connect))
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        #region Update PatientTest IsCancelled = 1
                        string updateTestQuery = @"
                            UPDATE PatientTest 
                            SET IsCancelled = 1, 
                                UpdatedBy = @UpdatedBy,
                                UpdatedOn = GETDATE()
                            WHERE PTID = @PTID";

                        SqlParameter[] testParams = {
                            new SqlParameter("@PTID", PTID),
                            new SqlParameter("@UpdatedBy", updatedBy)
                        };

                        SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, updateTestQuery, testParams);
                        #endregion

                        #region Update PatientTestParam IsCancelled = 1
                        string updateParamQuery = @"
                            UPDATE PatientTestParam 
                            SET IsCancelled = 1,
                                UpdatedBy = @UpdatedBy,
                                UpdatedOn = GETDATE()
                            WHERE PTIDFK = @PTID AND IsCancelled = 0";

                        SqlParameter[] paramParams = {
                            new SqlParameter("@PTID", PTID),
                            new SqlParameter("@UpdatedBy", updatedBy)
                        };

                        SqlHelper.ExecuteNonQuery(transaction, CommandType.Text, updateParamQuery, paramParams);
                        #endregion

                        transaction.Commit();
                        rp.Status = 1;
                        rp.Message = "Patient Test with ID " + PTID + " cancelled successfully!";
                        rp.ResponseData = new { PTID = PTID };
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + ex.Message;

                // ERROR LOGGING
                ErrorLog el = new ErrorLog
                {
                    Title = "Delete Patient Test",
                    PageName = "PatientTest BLL",
                    Error = ex.ToString()
                };

                ErrorBLL.CreateErrorLog(el);
            }

            return rp;
        }
       
    }
}
