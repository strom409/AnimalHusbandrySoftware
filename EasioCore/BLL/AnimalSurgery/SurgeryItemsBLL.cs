using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace EasioCore.BLL.AnimalSurgery
{
    public class SurgeryItemsBLL
    {
        #region Surgery Items CRUD
        public static async Task<Response> ListOfSurgeryItems()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    // SQL QUERY
                    string qr = @"select * from SurgeryItems where IsDeleted=0 order by SItemName";
                    List<SurgeryItem> md = new List<SurgeryItem>();

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        md.Add(new SurgeryItem()
                        {
                            SItemID = Convert.ToInt64(dr["SItemID"]),
                            SItemName = dr["SItemName"].ToString(),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"]),
                            UpdatedBy = dr["UpdatedBy"]?.ToString(),
                            CreatedOn = Convert.ToDateTime(dr["CreatedOn"])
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
                    el.Title = "Surgery Items List";
                    el.PageName = "SurgeryItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> AddNewSurgeryItem(SurgeryItem item)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response
                {
                    IsSuccess = true,
                    Status = 0,
                    Message = "Registration Failed!"
                };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (string.IsNullOrWhiteSpace(item.SItemName))
                    {
                        rp.Message = "Surgery Item Name is required!";
                        return rp;
                    }

                    #region Duplicate Check
                    SqlParameter[] chkParam =
                    {
                new SqlParameter("@SItemName", item.SItemName)
            };

                    string qrCheck = @"
                SELECT COUNT(1)
                FROM SurgeryItems
                WHERE SItemName = @SItemName
                  AND IsDeleted = 0";

                    int dup = Convert.ToInt32(
                        SqlHelper.ExecuteScalar(
                            SqlHelper.Connect,
                            CommandType.Text,
                            qrCheck,
                            chkParam
                        )
                    );

                    if (dup > 0)
                    {
                        rp.Message = "Duplicate Surgery Item Not Allowed!";
                        return rp;
                    }
                    #endregion

                    #region Insert Surgery Item
                    SqlParameter[] insParam =
                    {
                new SqlParameter("@SItemName", item.SItemName),
                new SqlParameter("@IsDeleted", false)
            };

                    string qrInsert = @"
                INSERT INTO SurgeryItems
                (SItemName, IsDeleted)
                VALUES
                (@SItemName, @IsDeleted)";

                    int ins = SqlHelper.ExecuteNonQuery(
                        SqlHelper.Connect,
                        CommandType.Text,
                        qrInsert,
                        insParam
                    );

                    if (ins > 0)
                    {
                        rp.Message = "Surgery Item Added Successfully!";
                        rp.Status = 1;
                        rp.ResponseData = item;
                    }
                    else
                    {
                        rp.Message = "Registration Failed!";
                    }
                    #endregion
                }
                catch (Exception er)
                {
                    rp.IsSuccess = false;
                    rp.Status = -1;
                    rp.Message = "API Technical Error";
                    rp.Error = er.ToString();

                    // ERROR LOGGING
                    ErrorLog el = new ErrorLog
                    {
                        Title = "Add Surgery Item",
                        PageName = "SurgeryItems BLL",
                        Error = er.ToString()
                    };

                    ErrorBLL.CreateErrorLog(el);
                }

                return rp;
            });
        }

        public static async Task<Response> UpdateSurgeryItem(SurgeryItem item)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Update Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (item.SItemID <= 0 || string.IsNullOrEmpty(item.SItemName))
                    {
                        rp.Message = "Valid Surgery Item ID and Name are required!";
                        return rp;
                    }

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@SItemID", item.SItemID),
                        new SqlParameter("@SItemName", item.SItemName),
                        new SqlParameter("@UpdatedBy", item.UpdatedBy ?? "")
                    };

                    // DUPLICATE CHECK (excluding current item)
                    string qrCheck = @"SELECT ISNULL(COUNT(SItemID),0) 
                               FROM SurgeryItems 
                               WHERE SItemName=@SItemName AND IsDeleted=0 AND SItemID!=@SItemID";

                    int dup = Convert.ToInt32(SqlHelper.ExecuteScalar(SqlHelper.Connect,
                                                                      CommandType.Text,
                                                                      qrCheck,
                                                                      para));

                    if (dup == 0)
                    {
                        // UPDATE QUERY
                        string qrUpdate = @"
                UPDATE SurgeryItems SET
                SItemName=@SItemName,
                UpdatedBy=@UpdatedBy
                WHERE SItemID=@SItemID";

                        int upd = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                            CommandType.Text,
                                                            qrUpdate,
                                                            para);

                        if (upd > 0)
                        {
                            rp.Message = "Surgery Item Updated Successfully";
                            rp.Status = 1;
                            rp.ResponseData = item;
                        }
                        else
                        {
                            rp.Message = "Update Failed!";
                        }
                    }
                    else
                    {
                        rp.Message = "Duplicate Surgery Item Not Allowed!";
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
                    el.Title = "Update Surgery Item";
                    el.PageName = "SurgeryItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> DeleteSurgeryItem(long SItemID, string UpdatedBy)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Delete Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (SItemID <= 0)
                    {
                        rp.Message = "Valid Surgery Item ID is required!";
                        return rp;
                    }

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@SItemID", SItemID),
                        new SqlParameter("@UpdatedBy", UpdatedBy ?? "")
                    };

                    // SOFT DELETE QUERY
                    string qrDelete = @"
                UPDATE SurgeryItems SET
                IsDeleted=1,
                UpdatedBy=@UpdatedBy
                WHERE SItemID=@SItemID";

                    int del = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                        CommandType.Text,
                                                        qrDelete,
                                                        para);

                    if (del > 0)
                    {
                        rp.Message = "Surgery Item Deleted Successfully";
                        rp.Status = 1;
                    }
                    else
                    {
                        rp.Message = "Delete Failed!";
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
                    el.Title = "Delete Surgery Item";
                    el.PageName = "SurgeryItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> GetSurgeryItemById(long SItemID)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Record Found!" };

                try
                {
                    if (SItemID <= 0)
                    {
                        rp.Message = "Valid Surgery Item ID is required!";
                        return rp;
                    }

                    // SQL QUERY
                    SqlParameter param = new SqlParameter("@SItemID", SItemID);
                    string qr = @"select * from SurgeryItems where SItemID=@SItemID and IsDeleted=0";
                    SurgeryItem item = null;

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        item = new SurgeryItem()
                        {
                            SItemID = Convert.ToInt64(dr["SItemID"]),
                            SItemName = dr["SItemName"].ToString(),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"]),
                            UpdatedBy = dr["UpdatedBy"]?.ToString(),
                            CreatedOn = Convert.ToDateTime(dr["CreatedOn"])
                        };

                        rp.Status = 1;
                        rp.Message = "ok";
                        rp.ResponseData = item;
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
                    el.Title = "Get Surgery Item By ID";
                    el.PageName = "SurgeryItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
    }
}