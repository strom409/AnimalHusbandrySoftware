using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace EasioCore.BLL.AnimalSurgery
{
    public class AnimalSItemsBLL
    {
        #region Animal Surgery Items CRUD

        public static async Task<Response> ListOfAnimalSItems()
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    // SQL QUERY
                    string qr = @"
                SELECT 
                    asi.AnimalSItemID,
                    asi.SItemIDFK,
                    si.SItemName,
                    asi.UIDIDFK,
                    asi.Quantity,
                    asi.CreatedOn,
                    asi.UpdatedBy,
                    asi.IsDeleted
                FROM AnimalSItems asi
                INNER JOIN SurgeryItems si ON asi.SItemIDFK = si.SItemID
                WHERE asi.IsDeleted = 0
                ORDER BY asi.CreatedOn DESC";
                    List<AnimalSItems> md = new List<AnimalSItems>();

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        md.Add(new AnimalSItems()
                        {
                            AnimalSItemID = Convert.ToInt64(dr["AnimalSItemID"]),
                            SItemIDFK = Convert.ToInt64(dr["SItemIDFK"]),
                            SItemName = dr["SItemName"].ToString(),
                            UIDIDFK = Convert.ToInt64(dr["UIDIDFK"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                            UpdatedBy = dr["UpdatedBy"]?.ToString(),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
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
                    el.Title = "Animal Surgery Items List";
                    el.PageName = "AnimalSItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> SaveAnimalSItems(List<AnimalSItems> items)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Operation Failed!" };

                try
                {
                    if (items == null || items.Count == 0)
                    {
                        rp.Message = "Items list is required!";
                        return rp;
                    }

                    List<AnimalSItems> successfulItems = new List<AnimalSItems>();
                    List<string> errorMessages = new List<string>();

                    foreach (AnimalSItems item in items)
                    {
                        try
                        {
                            // Check if it's a new item (AnimalSItemID = 0) or existing item
                            if (item.AnimalSItemID <= 0)
                            {
                                // ADD NEW ITEM
                                // REQUIRED FIELD VALIDATION
                                if (item.SItemIDFK <= 0)
                                {
                                    errorMessages.Add($"Surgery Item ID is required for new item!");
                                    continue;
                                }

                                if (item.UIDIDFK <= 0)
                                {
                                    errorMessages.Add($"OPD ID is required for new item!");
                                    continue;
                                }

                                #region Duplicate Check for New Item
                                SqlParameter[] chkParam =
                                {
                            new SqlParameter("@SItemIDFK", item.SItemIDFK),
                            new SqlParameter("@UIDIDFK", item.UIDIDFK)
                        };

                                string qrCheck = @"
                            SELECT COUNT(1)
                            FROM AnimalSItems
                            WHERE SItemIDFK = @SItemIDFK
                              AND UIDIDFK = @UIDIDFK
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
                                    errorMessages.Add($"Duplicate Animal Surgery Item Not Allowed for Surgery Item ID {item.SItemIDFK} and OPD ID {item.UIDIDFK}!");
                                    continue;
                                }
                                #endregion

                                #region Insert New Animal Surgery Item
                                SqlParameter[] insParam =
                                {
                            new SqlParameter("@SItemIDFK", item.SItemIDFK),
                            new SqlParameter("@UIDIDFK", item.UIDIDFK),
                            new SqlParameter("@Quantity", item.Quantity),
                            new SqlParameter("@UpdatedBy", item.UpdatedBy ?? ""),
                            new SqlParameter("@IsDeleted", false)
                        };

                                string qrInsert = @"
                            INSERT INTO AnimalSItems
                            (SItemIDFK, UIDIDFK, Quantity, UpdatedBy, IsDeleted)
                            VALUES
                            (@SItemIDFK, @UIDIDFK, @Quantity, @UpdatedBy, @IsDeleted)";

                                int ins = SqlHelper.ExecuteNonQuery(
                                    SqlHelper.Connect,
                                    CommandType.Text,
                                    qrInsert,
                                    insParam
                                );

                                if (ins > 0)
                                {
                                    successfulItems.Add(item);
                                }
                                else
                                {
                                    errorMessages.Add($"Registration Failed for Surgery Item ID {item.SItemIDFK} and OPD ID {item.UIDIDFK}!");
                                }
                                #endregion
                            }
                            else
                            {
                                // UPDATE EXISTING ITEM
                                // REQUIRED FIELD VALIDATION
                                if (item.SItemIDFK <= 0)
                                {
                                    errorMessages.Add($"Surgery Item ID is required for Animal Surgery Item ID {item.AnimalSItemID}!");
                                    continue;
                                }

                                if (item.Quantity < 0)
                                {
                                    errorMessages.Add($"Quantity cannot be negative for Animal Surgery Item ID {item.AnimalSItemID}!");
                                    continue;
                                }

                                // SQL PARAMETERS
                                SqlParameter[] para =
                                {
                                    new SqlParameter("@AnimalSItemID", item.AnimalSItemID),
                                    new SqlParameter("@SItemIDFK", item.SItemIDFK),
                                    new SqlParameter("@Quantity", item.Quantity),
                                    new SqlParameter("@UpdatedBy", item.UpdatedBy ?? "")
                                };

                                // UPDATE QUERY
                                string qrUpdate = @"
                            UPDATE AnimalSItems SET
                            SItemIDFK=@SItemIDFK,
                            Quantity=@Quantity,
                            UpdatedBy=@UpdatedBy
                            WHERE AnimalSItemID=@AnimalSItemID AND IsDeleted = 0";

                                int upd = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                                    CommandType.Text,
                                                                    qrUpdate,
                                                                    para);

                                if (upd > 0)
                                {
                                    successfulItems.Add(item);
                                }
                                else
                                {
                                    errorMessages.Add($"Update Failed for Animal Surgery Item ID {item.AnimalSItemID}!");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string operation = item.AnimalSItemID <= 0 ? "adding" : "updating";
                            errorMessages.Add($"Error {operation} item Surgery Item ID {item.SItemIDFK} and OPD ID {item.UIDIDFK}: {ex.Message}");
                        }
                    }

                    if (successfulItems.Count > 0)
                    {
                        rp.Message = successfulItems.Count == items.Count 
                            ? "All Animal Surgery Items Saved Successfully!" 
                            : $"{successfulItems.Count} out of {items.Count} items saved successfully.";
                        rp.Status = 1;
                        rp.ResponseData = successfulItems;
                        
                        if (errorMessages.Count > 0)
                        {
                            rp.Message += $" Errors: {string.Join("; ", errorMessages)}";
                        }
                    }
                    else
                    {
                        rp.Message = $"No items were saved. Errors: {string.Join("; ", errorMessages)}";
                    }

                    return rp;
                }
                catch (Exception er)
                {
                    // ERROR LOGGING
                    ErrorLog el = new ErrorLog
                    {
                        Title = "Save Animal Surgery Items",
                        PageName = "AnimalSItems BLL",
                        Error = er.ToString()
                    };

                    ErrorBLL.CreateErrorLog(el);
                    return rp;
                }
            });
        }

        public static async Task<Response> DeleteAnimalSItem(long AnimalSItemID, string UpdatedBy)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "Delete Failed!" };

                try
                {
                    // REQUIRED FIELD VALIDATION
                    if (AnimalSItemID <= 0)
                    {
                        rp.Message = "Valid Animal Surgery Item ID is required!";
                        return rp;
                    }

                    // SQL PARAMETERS
                    SqlParameter[] para =
                    {
                        new SqlParameter("@AnimalSItemID", AnimalSItemID),
                        new SqlParameter("@UpdatedBy", UpdatedBy ?? "")
                    };

                    // SOFT DELETE QUERY
                    string qrDelete = @"
                UPDATE AnimalSItems SET
                IsDeleted=1,
                UpdatedBy=@UpdatedBy
                WHERE AnimalSItemID=@AnimalSItemID";

                    int del = SqlHelper.ExecuteNonQuery(SqlHelper.Connect,
                                                        CommandType.Text,
                                                        qrDelete,
                                                        para);

                    if (del > 0)
                    {
                        rp.Message = "Animal Surgery Item Deleted Successfully";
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
                    el.Title = "Delete Animal Surgery Item";
                    el.PageName = "AnimalSItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> GetAnimalSItemsByUIDIDFK(long UIDIDFK)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Records Found!" };

                try
                {
                    if (UIDIDFK <= 0)
                    {
                        rp.Message = "Valid OPD ID is required!";
                        return rp;
                    }

                    // SQL QUERY
                    SqlParameter param = new SqlParameter("@UIDIDFK", UIDIDFK);
                    string qr = @"select * from AnimalSItems where UIDIDFK=@UIDIDFK and IsDeleted=0 order by CreatedOn desc";
                    List<AnimalSItems> items = new List<AnimalSItems>();

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        items.Add(new AnimalSItems()
                        {
                            AnimalSItemID = Convert.ToInt64(dr["AnimalSItemID"]),
                            SItemIDFK = Convert.ToInt64(dr["SItemIDFK"]),
                            UIDIDFK = Convert.ToInt64(dr["UIDIDFK"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                            UpdatedBy = dr["UpdatedBy"]?.ToString(),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                        });
                    }

                    if (items.Count > 0)
                    {
                        rp.Status = 1;
                        rp.Message = "ok";
                        rp.ResponseData = items;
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
                    el.Title = "Get Animal Surgery Items By OPD ID";
                    el.PageName = "AnimalSItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }

        public static async Task<Response> GetAnimalSItemById(long AnimalSItemID)
        {
            return await Task.Run(() =>
            {
                Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Record Found!" };

                try
                {
                    if (AnimalSItemID <= 0)
                    {
                        rp.Message = "Valid Animal Surgery Item ID is required!";
                        return rp;
                    }

                    // SQL QUERY
                    SqlParameter param = new SqlParameter("@AnimalSItemID", AnimalSItemID);
                    string qr = @"select * from AnimalSItems where AnimalSItemID=@AnimalSItemID and IsDeleted=0";
                    AnimalSItems item = null;

                    DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, qr, param);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        item = new AnimalSItems()
                        {
                            AnimalSItemID = Convert.ToInt64(dr["AnimalSItemID"]),
                            SItemIDFK = Convert.ToInt64(dr["SItemIDFK"]),
                            UIDIDFK = Convert.ToInt64(dr["UIDIDFK"]),
                            Quantity = Convert.ToInt32(dr["Quantity"]),
                            CreatedOn = Convert.ToDateTime(dr["CreatedOn"]),
                            UpdatedBy = dr["UpdatedBy"]?.ToString(),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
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
                    el.Title = "Get Animal Surgery Item By ID";
                    el.PageName = "AnimalSItems BLL";
                    el.Error = er.ToString();
                    string erLog = ErrorBLL.CreateErrorLog(el);

                    return rp;
                }
            });
        }
        #endregion
    }
}