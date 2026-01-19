using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
namespace EasioCore
{
    public class ACBLL
    {
        #region Animal Speceices 

        public static Response ASList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<ACDTO> md = new List<ACDTO>();
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from AnimalSpecies where IsDeleted=0 order by Species ");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new ACDTO()
                    {

                        ASID = dr["ASID"].ToString(),
                        ACID = dr["ACIDFK"].ToString(),
                        Species = dr["Species"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = dr["UpdatedOn"].ToString(),
                    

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


                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "AS List";
                el.PageName = "CT Bll";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }

        public static Response ASListOnACIDFK(string ACID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {
                if(string.IsNullOrEmpty(ACID.Trim()) || string.IsNullOrWhiteSpace(ACID) || ACID.Length>1)
                {
                    rp.Message = "Invalid ID/Null Value!";
                    return rp;
                }

                SqlParameter acid = new SqlParameter("@ACID",ACID);

                List<ACDTO> md = new List<ACDTO>();
              
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from AnimalSpecies where IsDeleted=0 and ACIDFK=@ACID order by Species ", acid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new ACDTO()
                    {

                        ASID = dr["ASID"].ToString(),
                        ACID = dr["ACIDFK"].ToString(),
                        Species = dr["Species"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = dr["UpdatedOn"].ToString(),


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


                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "AS List";
                el.PageName = "CT Bll";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }

        public static Response AddNewSpecies(ACDTO ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Not  Added!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.Species) || string.IsNullOrEmpty(ipd.UpdatedBy) || string.IsNullOrEmpty(ipd.ACID) )
                {
                    rp.Message = "Some Params missing ! "+ ipd.Species+ ","+ ipd.UpdatedBy+"," + ipd.ACID;
                    return rp;
                }


               
                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@Species",ipd.Species),
                            new SqlParameter ("@ACID",ipd.ACID),
                          
                            new SqlParameter ("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                            new SqlParameter ("@UserName",ipd.UpdatedBy),

                          






                  };
                string qr = "select isnull(count(ASID),0) as val from AnimalSpecies where Species=@Species and ACIDFK=@ACID";

                string qrInsert = "insert into AnimalSpecies(Species,ACIDFK,UpdatedBy,UpdatedOn,IsDeleted) values " +
                    "(@Species,@ACID,@UserName,@UpdatedOn,0)";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds > 0)
                    {
                        rp.Message = "Speceis added";
                        rp.Status = 1;

                    }
                    else
                    {

                        rp.Message = "Speceis not added! ";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Entry Not Allowed!";
                }

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "API Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Add New Species";
                el.PageName = "AC BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        public static Response UpdateORDeleteSpecies(ACDTO ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Not  Added!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.Species) || string.IsNullOrEmpty(ipd.UpdatedBy) || string.IsNullOrEmpty(ipd.ASID) || string.IsNullOrEmpty(ipd.ACID) || string.IsNullOrEmpty(ipd.IsDeleted.ToString()))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }

                // Set IsDeleted IF Sent By UI
                int Delete = 0;
                if (ipd.IsDeleted == 1)
                {
                    Delete = 1;
                }
                



                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@Species",ipd.Species),
                            new SqlParameter ("@ASID",ipd.ASID),
                            new SqlParameter ("@ACID",ipd.ACID),

                            new SqlParameter ("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                            new SqlParameter ("@UserName",ipd.UpdatedBy),
                            new SqlParameter ("@IsDeleted",Delete),








                  };
                string qr = "select isnull(count(ASID),0) as val from AnimalSpecies where Species=@Species and ASID!=@ASID and ACIDFK=@ACID";

                string qrInsert = "update  AnimalSpecies set Species=@Species,UpdatedBy=@UserName,UpdatedOn=@UpdatedOn,IsDeleted=@IsDeleted where ASID=@ASID";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds > 0)
                    {
                        rp.Message = "Speceis updated/deleted";
                        rp.Status = 1;

                    }
                    else
                    {

                        rp.Message = "Speceis not deleted! ";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Entry Not Allowed!";
                }

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "API Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "deleted New Species";
                el.PageName = "AC BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }


        #endregion

        #region Animal Breeds

        public static Response BreedListOnACIDFK(string ACIDFK)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {
                if (string.IsNullOrEmpty(ACIDFK.Trim()) || string.IsNullOrWhiteSpace(ACIDFK) || ACIDFK.Length > 3)
                {
                    rp.Message = "Invalid ID/Null Value!";
                    return rp;
                }

                SqlParameter acid = new SqlParameter("@ACIDFK", ACIDFK);

                List<ACDTO> md = new List<ACDTO>();

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from Breeds where IsDeleted=0 and ACIDFK=@ACIDFK order by BreedName ", acid);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new ACDTO()
                    {

                        ABID = dr["ABID"].ToString(),
                        ACID = dr["ACIDFK"].ToString(),
                        BreedName = dr["BreedName"].ToString(),
                        UpdatedBy = dr["UpdatedBy"].ToString(),
                        UpdatedOn = dr["UpdatedOn"].ToString(),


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
                rp.Status = -1;
                rp.Message = "API: " + er.Message;

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Breed List";
                el.PageName = "CT Bll";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }

        public static Response AddNewBreed(ACDTO ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Not  Added!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.BreedName) || string.IsNullOrEmpty(ipd.UpdatedBy) || string.IsNullOrEmpty(ipd.ACID))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }



                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@BreedName",ipd.BreedName),
                            new SqlParameter ("@ACID",ipd.ACID),

                            new SqlParameter ("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                            new SqlParameter ("@UserName",ipd.UpdatedBy),








                  };
                string qr = "select isnull(count(ABID),0) as val from Breeds where BreedName=@BreedName and ACIDFK=@ACID";

                string qrInsert = "insert into Breeds(BreedName,ACIDFK,UpdatedBy,UpdatedOn,IsDeleted) values " +
                    "(@BreedName,@ACID,@UserName,@UpdatedOn,0)";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds > 0)
                    {
                        rp.Message = "Breed added";
                        rp.Status = 1;

                    }
                    else
                    {

                        rp.Message = "Breed not added! ";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Entry Not Allowed!";
                }

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "API Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Add New BreedName";
                el.PageName = "AC BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }

        public static Response UpdateORDeleteBreeds(ACDTO ipd)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Not  Deleted!" };

            try
            {
                if (string.IsNullOrEmpty(ipd.BreedName) || string.IsNullOrEmpty(ipd.UpdatedBy) || string.IsNullOrEmpty(ipd.ABID) || string.IsNullOrEmpty(ipd.ACID) || string.IsNullOrEmpty(ipd.IsDeleted.ToString()))
                {
                    rp.Message = "Some Params missing !";
                    return rp;
                }

                // Set IsDeleted IF Sent By UI
                int Delete = 0;
                if (ipd.IsDeleted == 1)
                {
                    Delete = 1;
                }




                SqlParameter[] AdUPARA =
                  {



                            new SqlParameter ("@BreedName",ipd.BreedName),
                            new SqlParameter ("@ABID",ipd.ABID),
                            new SqlParameter ("@ACID",ipd.ACID),

                            new SqlParameter ("@UpdatedOn",DateTime.Now.ToString("yyyy-MM-dd")),
                            new SqlParameter ("@UserName",ipd.UpdatedBy),
                            new SqlParameter ("@IsDeleted",Delete),








                  };
                string qr = "select isnull(count(ABID),0) as val from Breeds where BreedName=@BreedName and ABID!=@ABID and ACIDFK=@ACID";

                string qrInsert = "update  Breeds set BreedName=@BreedName,UpdatedBy=@UserName,UpdatedOn=@UpdatedOn,IsDeleted=@IsDeleted where ABID=@ABID";

                int dup = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, qr, AdUPARA);

                if (dup == 0)
                {
                    int ds = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, qrInsert, AdUPARA);
                    if (ds > 0)
                    {
                        rp.Message = "Breeds updated/deleted";
                        rp.Status = 1;

                    }
                    else
                    {

                        rp.Message = "Breeds not deleted! ";

                    }

                }
                else
                {
                    rp.Message = "Duplicate Entry Not Allowed!";
                }

                return rp;
            }

            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "API Technical Error";
                rp.Error = er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "deleted New Breeds";
                el.PageName = "AC BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return rp;
            }






        }
        #endregion

        #region Animal Category List
        public static Response ACList()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found" };
            try
            {

                List<ACDTO> md = new List<ACDTO>();
                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from AnimalCategory");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    md.Add(new ACDTO()
                    {

                        ACID = dr["ACID"].ToString(),
                        ACName = dr["ACName"].ToString()
                   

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


                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "CT List";
                el.PageName = "CT Bll";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }
        #endregion
    }
}