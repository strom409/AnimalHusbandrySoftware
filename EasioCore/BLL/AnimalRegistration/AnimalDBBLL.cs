using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
namespace EasioCore
{
    public class AnimalDashBBLL
    {
        public static async Task<Response> GetDBCountByDateAsync()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Failed!" };

                try
                {
                  
                    // SQL QUERY
                    string qr = @"SELECT 
                    C.ACID AS ID,
                    C.ACName,
                    COUNT(A.AID) AS Count
                FROM AnimalCategory C
                LEFT JOIN AnimalRegistration A 
                       ON A.ACIDFK = C.ACID
                       AND A.RDate = @RDate
                GROUP BY C.ACID, C.ACName
                ORDER BY C.ACID;";

                    SqlParameter[] para =
                    {
                new SqlParameter("@RDate", DateTime.Now.ToString("yyyy-MM-dd"))
            };

                    DataTable dt = SqlHelper.ExecuteDataset(SqlHelper.Connect,
                                                              CommandType.Text,
                                                              qr, para).Tables[0];
                    // Convert to List<BDDTO>
                    List<BDDTO> list = dt.AsEnumerable()
                        .Select(r => new BDDTO
                        {
                            ID = r["ID"].ToString(),
                            ACName = r["ACName"].ToString(),
                            Count = r["Count"].ToString()
                        }).ToList();

                    if (list != null && list.Count > 0)
                    {
                        rp.IsSuccess = true;
                        rp.Status = 1;
                        rp.Message = "Data Found";
                        rp.ResponseData = list;
                    }
                    else
                    {
                        rp.IsSuccess = true;
                        rp.Status = 1;
                        rp.Message = "No Data";
                        rp.ResponseData = null;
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
                    el.Title = "Get DB Count";
                    el.PageName = "AnimalRegistration BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> TotalDBCountByDateAsync()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Failed!" };

                try
                {

                    // SQL QUERY
                    string qr = @"SELECT 
                    C.ACID AS ID,
                    C.ACName,
                    COUNT(A.AID) AS Count
                FROM AnimalCategory C
                LEFT JOIN AnimalRegistration A 
                       ON A.ACIDFK = C.ACID
                      
                GROUP BY C.ACID, C.ACName
                ORDER BY C.ACID;";

                   

                    DataTable dt = SqlHelper.ExecuteDataset(SqlHelper.Connect,
                                                              CommandType.Text,
                                                              qr).Tables[0];
                    // Convert to List<BDDTO>
                    List<BDDTO> list = dt.AsEnumerable()
                        .Select(r => new BDDTO
                        {
                            ID = r["ID"].ToString(),
                            ACName = r["ACName"].ToString(),
                            Count = r["Count"].ToString()
                        }).ToList();

                    if (list != null && list.Count > 0)
                    {
                        rp.IsSuccess = true;
                        rp.Status = 1;
                        rp.Message = "Data Found";
                        rp.ResponseData = list;
                    }
                    else
                    {
                        rp.IsSuccess = true;
                        rp.Status = 1;
                        rp.Message = "No Data";
                        rp.ResponseData = null;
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
                    el.Title = "Get DB Count";
                    el.PageName = "AnimalRegistration BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

      

    }
}