using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace EasioCore
{
    public class DoctorBLL
    {
        public static Response DrList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data found" };
            List<Doctors> dc = new List<Doctors>();
            try
            {
                string sql = "select * from Doctors  where isActive=1 order by DoctorName";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dc.Add(new Doctors()
                    {

                        DID = Int64.Parse(dr["DID"].ToString()),
                        Title = dr["Title"].ToString(),
                        DoctorName = dr["DoctorName"].ToString(),
                        Address = dr["Address"].ToString(),
                        MobileNO = dr["MobileNO"].ToString(),
                        Designation = dr["Designation"].ToString(),
                        DType = dr["DType"].ToString(),
                        UserName = dr["UserName"].ToString()

                    });

                }
                if (dc.Count > 0)
                {

                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = dc;
                    return rp;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }

        public static Response GetDrListOnType(string Dtype)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data found" };
            List<Doctors> dc = new List<Doctors>();
            try
            {
                SqlParameter param = new SqlParameter("@DType",Dtype);
                string sql = "select * from Doctors  where isActive=1 and DType=@DType order by DoctorName";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql,param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dc.Add(new Doctors()
                    {

                        DID = Int64.Parse(dr["DID"].ToString()),
                        Title = dr["Title"].ToString(),
                        DoctorName = dr["DoctorName"].ToString(),
                        Address= dr["Address"].ToString(),
                        MobileNO= dr["MobileNO"].ToString(),
                        Designation= dr["Designation"].ToString(),
                        DType= dr["DType"].ToString(),
                        UserName= dr["UserName"].ToString(),
                        IsActive = dr["IsActive"].ToString(),
                        DFee = dr["DFee"].ToString(),
                        HFee = dr["HFee"].ToString()

                    });

                }
                if (dc.Count > 0)
                {

                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = dc;
                    return rp;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }
        public static Response GetDrOnDID(string DID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data found" };
            Doctors dc = new Doctors();
            try
            {
                SqlParameter param = new SqlParameter("@DID",DID);
                string sql = "select * from Doctors  where isActive=1 and DID=@DID";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql,param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {


                    dc.DID = Int64.Parse(dr["DID"].ToString());
                    dc.Title = dr["Title"].ToString();
                    dc.DoctorName = dr["DoctorName"].ToString();
                    dc.Email= dr["Email"].ToString();
                    dc.Address = dr["Address"].ToString();
                    dc.MobileNO = dr["MobileNO"].ToString();
                    dc.Designation = dr["Designation"].ToString();
                    dc.DType = dr["DType"].ToString();
                    dc.UserName = dr["UserName"].ToString();
                    dc.IsActive= dr["IsActive"].ToString();
                    dc.UnitIDFK= dr["UnitIDFK"].ToString();




                }
                if (dc.DID > 0)
                {

                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = dc;
                    return rp;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }

        public static Response GetDrOnUnitID(string UnitIDFK)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data found" };
            List<Doctors> dc = new List<Doctors>();
            try
            {
                SqlParameter param = new SqlParameter("@UnitIDFK", UnitIDFK);
                string sql = "select * from Doctors  where isActive=1 and UnitIDFK=@UnitIDFK";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dc.Add(new Doctors()
                    {

                        DID = Int64.Parse(dr["DID"].ToString()),
                        Title = dr["Title"].ToString(),
                        DoctorName = dr["DoctorName"].ToString(),
                        Address = dr["Address"].ToString(),
                        MobileNO = dr["MobileNO"].ToString(),
                        Designation = dr["Designation"].ToString(),
                        DType = dr["DType"].ToString(),
                        UserName = dr["UserName"].ToString(),
                        IsActive = dr["IsActive"].ToString(),
                        DFee = dr["DFee"].ToString(),
                        HFee = dr["HFee"].ToString()

                    });

                }
                if (dc.Count > 0)
                {

                    rp.Status = 1;
                    rp.Message = "ok";
                    rp.ResponseData = dc;
                    return rp;
                }
                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }
        public static Response AddNewDoctor(Doctors dc)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Doctor Not Added!" };

            try
            {
                if(string.IsNullOrEmpty(dc.Title) || string.IsNullOrEmpty(dc.DoctorName)  || string.IsNullOrEmpty(dc.Designation) || string.IsNullOrEmpty(dc.MobileNO) || string.IsNullOrEmpty(dc.UnitIDFK) || string.IsNullOrEmpty(dc.IsActive))
                {
                    rp.Message = "Some Params Missing!";
                    return rp;
                }


                SqlParameter[] param = {

                new SqlParameter("@DID",dc.DID),
                new SqlParameter("@Title",dc.Title),
                new SqlParameter("@DoctorName",dc.DoctorName),
                new SqlParameter("@Address",dc.Address),
                new SqlParameter("@Designation",dc.Designation),
                new SqlParameter("@MobileNO",dc.MobileNO),
                new SqlParameter("@DType",dc.DType),
                new SqlParameter("@UnitIDFK",dc.UnitIDFK),
                new SqlParameter("@Email",dc.Email),
                new SqlParameter("@UserName",dc.UserName),
                new SqlParameter("@IsActive",dc.IsActive),
                new SqlParameter("@DFee",dc.DFee),
                new SqlParameter("@HFee",dc.HFee),
                };


                string dup = "select count(*) from Doctors where DoctorName=@DoctorName and MobileNO=@MobileNO and IsActive=1 ";
                int d = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect,CommandType.Text,dup,param);
                // if Duplicate Entry

                if(d>0)
                {
                    rp.Message = "Doctor Name Already Exists!";
                    return rp;

                }
                string sql = "insert into Doctors (Title,DoctorName,Address,MobileNO ,Email,Designation,UserName,IsActive,UnitIDFK,DType,HFee,DFee) values (@Title,@DoctorName,@Address,@MobileNO ,@Email,@Designation,@UserName,@IsActive,@UnitIDFK,@DType,@HFee,@DFee)";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);

                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "Doctor Added Successfully";
                    rp.ResponseData = null;
                    return rp;
                }
                else
                {
                    return rp;
                }

               // DateTime saveNow = DateTime.Now;
                //DateTime saveUtcNow = DateTime.UtcNow;

               // DateTime myDate = DateTime.SpecifyKind(saveUtcNow, DateTimeKind.Utc); // 12/20/2015 12:17:18 PM  
              //  DateTime myDate2 = DateTime.SpecifyKind(saveNow, DateTimeKind.Local); // 12/20/2015 5:47:17 PM  
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }

        public static Response UpdateDoctor(Doctors dc)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Doctor Not Updated!" };

            try
            {

                if (string.IsNullOrEmpty(dc.Title) || string.IsNullOrEmpty(dc.DoctorName) || string.IsNullOrEmpty(dc.Designation) || string.IsNullOrEmpty(dc.MobileNO) || string.IsNullOrEmpty(dc.UnitIDFK) || string.IsNullOrEmpty(dc.IsActive) || string.IsNullOrEmpty(dc.DID.ToString()) || string.IsNullOrEmpty(dc.UserName))
                {
                    rp.Message = "Some Params Missing!";
                    return rp;
                }

                SqlParameter[] param = {

                new SqlParameter("@DID",dc.DID),
                new SqlParameter("@Title",dc.Title),
                new SqlParameter("@DoctorName",dc.DoctorName),
                new SqlParameter("@Address",dc.Address),
                new SqlParameter("@Designation",dc.Designation),
                new SqlParameter("@MobileNO",dc.MobileNO),
                new SqlParameter("@DType",dc.DType),
                new SqlParameter("@LedgerIDFK","0"),
                new SqlParameter("@Email",dc.Email),
                new SqlParameter("@UnitIDFK",dc.UnitIDFK),
                new SqlParameter("@UserName",dc.UserName),
                new SqlParameter("@IsActive",dc.IsActive),
                };

                string dup = "select count(*) from Doctors where DoctorName=@DoctorName and MobileNO=@MobileNO and IsActive=1 and DID!=@DID";
                int d = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, param);
                // if Duplicate Entry

                if (d > 0)
                {
                    rp.Message = "Doctor Already Exists!";
                    return rp;

                }


                string sql = "update Doctors set Title=@Title,DoctorName=@DoctorName,Address=@Address,MobileNO=@MobileNO,Email=@Email,Designation=@Designation,UserName=@UserName,IsActive=@IsActive,UnitIDFK=@UnitIDFK where DID=@DID";
                int rt = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sql, param);

                if (rt > 0)
                {
                    rp.Status = 1;
                    rp.Message = "Ok";
                    rp.ResponseData = null;
                    return rp;
                }
                else
                {
                    return rp;
                }
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                rp.ResponseData = null;
                return rp;

            }

        }

        public static string GetDrNameOnDID(string DID)
        {
            
            string DName = "NA";
            try
            {
                
                SqlParameter param = new SqlParameter("@DID", DID);
                string sql = "select IsNull(Title +' '+ DoctorName,'NA') as DoctorName  from Doctors  where DID=@DID";
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                if(ds.Tables[0].Rows.Count>0)
                {
                     DName = ds.Tables[0].Rows[0][0].ToString();
                }
             
                return DName;
            }
            catch (Exception er)
            {
                
                return DName;

            }

        }

    }
}