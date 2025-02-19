using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace EasioCore
{
    public class DashBLL
    {

        public static List<LeftMenu> leftMenuList(string Type)
        {
            List<LeftMenu> lm = new List<LeftMenu>();

            string sql = "select * from PageMaster where IsActive=1";

            if(Type =="0")
                sql = "select * from PageMaster";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql);

           
            foreach(DataRow dr in ds.Tables[0].Rows)
            {


                lm.Add(new LeftMenu()
                {


                    ID = dr["PMID"].ToString(),
                    pVal = dr["PMName"].ToString(),
                    liClass = dr["CSSClass"].ToString(),
                    aHref = dr["PageURL"].ToString(),
                    aClass = dr["aClass"].ToString(),
                    iClass = dr["ICon"].ToString(),
                    IsActive=dr["IsActive"].ToString(),


                });

            }


            //lm.Add(new LeftMenu()
            //{


            //    ID = "1",
            //    liClass = "nav-item",
            //    aHref = "dashboard.aspx",
            //    aClass = "nav-link active",
            //    iClass = "nav-icon fas fa-tachometer-alt",
            //    pVal = "Dashboard",


            //});


         

           

            return lm;

        }

        public static List<LeftMenu> leftMenuListOnIDs(string PMIDs, string Type)
        {
            List<LeftMenu> lm = new List<LeftMenu>();

            string[] PMPK = PMIDs.Split(',');

            foreach (string ID in PMPK)
            {

                SqlParameter para = new SqlParameter("@ID",ID);
                string sql = "select * from PageMaster where IsActive=1 and PMID=@ID";

                if (Type == "0") // All 
                    sql = "select * from PageMaster PMID=@ID";

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql,para);

                foreach (DataRow dr in ds.Tables[0].Rows)
                {


                    lm.Add(new LeftMenu()
                    {


                        ID = dr["PMID"].ToString(),
                        pVal = dr["PMName"].ToString(),
                        liClass = dr["CSSClass"].ToString(),
                        aHref = dr["PageURL"].ToString(),
                        aClass = dr["aClass"].ToString(),
                        iClass = dr["ICon"].ToString(),
                        IsActive = dr["IsActive"].ToString(),


                    });

                }

            }
        





            return lm;

        }

        public static LeftMenu leftMenuOnID(string ID)
        {
            LeftMenu lm = new LeftMenu();
            SqlParameter pa = new SqlParameter("@ID",ID);
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, "select * from PageMaster where PMID=@ID",pa);


            foreach (DataRow dr in ds.Tables[0].Rows)
            {

                lm.ID = dr["PMID"].ToString();
                lm.pVal = dr["PMName"].ToString();
                lm.liClass = dr["CSSClass"].ToString();
                lm.aHref = dr["PageURL"].ToString();
                lm.aClass = dr["aClass"].ToString();
                lm.iClass = dr["ICon"].ToString();
                lm.IsActive = dr["IsActive"].ToString();
               

            }


         




            return lm;

        }


        public static List<LeftMenuSub> leftMenuSubList(string id,string Type)
        {
            List<LeftMenuSub> lmS = new List<LeftMenuSub>();
            SqlParameter PMIDParam = new SqlParameter("@PMIDFK",id);


            string sql = "select * from Pages where PMIDFK=@PMIDFK";

            if(Type=="1")
                sql= "select * from Pages where PMIDFK=@PMIDFK and IsActive=1";

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text,sql,PMIDParam);


            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                lmS.Add(new LeftMenuSub()
                {


                    ID = dr["PID"].ToString(),
                    pVal = dr["PName"].ToString(),
                    liClass = dr["CSSClass"].ToString(),
                    aHref = dr["PageURL"].ToString(),
                    aClass = dr["aClass"].ToString(),
                    iClass = dr["ICon"].ToString(),
                    IsActive = dr["IsActive"].ToString(),
                    PMIDFK = dr["PMIDFK"].ToString(),


            });

            }

            ////        List<LeftMenuSub> lmS = new List<LeftMenuSub>()

            ////        {
            ////            // Add Employee
            ////new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "AddEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Add Employee"},

            ////// Update Employee
            ////    new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "UpdateEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Update Employee"}





            ////        };








            return lmS;

        }

        public static List<LeftMenuSub> leftMenuSubListOnMPIDandPIDs(string IDs, string Type)
        {

            // Functions to get Page List On (Sigle or Multiple MIDS)
            string[] spMID = IDs.Split('|');
            string PMIDFK = spMID[1];

            string[] PIDs = spMID[0].Split(',');

            string AllPiD = spMID[0];
            string PMID= spMID[1];

            List<LeftMenuSub> lmS = new List<LeftMenuSub>();



            SqlParameter PMIDParam = new SqlParameter("@PMIDFK", IDs);


            string sql = "select * from Pages where PMIDFK in ("+PMID+ ") and PID in ("+AllPiD+") and IsActive=1";

            

            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql);


            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                lmS.Add(new LeftMenuSub()
                {


                    ID = dr["PID"].ToString(),
                    pVal = dr["PName"].ToString(),
                    liClass = dr["CSSClass"].ToString(),
                    aHref = dr["PageURL"].ToString(),
                    aClass = dr["aClass"].ToString(),
                    iClass = dr["ICon"].ToString(),
                    IsActive = dr["IsActive"].ToString(),
                    PMIDFK = dr["PMIDFK"].ToString(),


                });

            }

            ////        List<LeftMenuSub> lmS = new List<LeftMenuSub>()

            ////        {
            ////            // Add Employee
            ////new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "AddEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Add Employee"},

            ////// Update Employee
            ////    new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "UpdateEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Update Employee"}





            ////        };








            return lmS;

        }

        public static List<LeftMenuSub> leftMenuSubListOnPMIDs(string PMIDs, string Type)
        {
            // For Developer Options only not for client side
            List<LeftMenuSub> lmS = new List<LeftMenuSub>();

            string[] ActiveType = PMIDs.Split('|');


            string[] PMIDsAll = ActiveType[0].Split(',');
           

            foreach(string PMIDFK in PMIDsAll)
            {

                SqlParameter PMIDParam = new SqlParameter("@PMIDFK", PMIDFK);


                string sql = "select * from Pages where PMIDFK=@PMIDFK";

                if (Type == "1")
                    sql = "select * from Pages where PMIDFK=@PMIDFK and IsActive=1";


                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, PMIDParam);
                foreach (DataRow dr in ds.Tables[0].Rows)
                {


                    lmS.Add(new LeftMenuSub()
                    {


                        ID = dr["PID"].ToString(),
                        pVal = dr["PName"].ToString(),
                        liClass = dr["CSSClass"].ToString(),
                        aHref = dr["PageURL"].ToString(),
                        aClass = dr["aClass"].ToString(),
                        iClass = dr["ICon"].ToString(),
                        IsActive = dr["IsActive"].ToString(),
                        PMIDFK = dr["PMIDFK"].ToString(),


                    });

                }
            }


            return lmS;

        }

        public static LeftMenuSub leftMenuSubListOnID(string id)
        {
            LeftMenuSub lmS = new LeftMenuSub();
            SqlParameter PMIDParam = new SqlParameter("@PID", id);


            string sql = "select * from Pages where PID=@PID";

          
            DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, PMIDParam);


            foreach (DataRow dr in ds.Tables[0].Rows)
            {


                lmS.ID = dr["PID"].ToString();
                lmS.pVal = dr["PName"].ToString();
                lmS.liClass = dr["CSSClass"].ToString();
                lmS.aHref = dr["PageURL"].ToString();
                lmS.aClass = dr["aClass"].ToString();
                lmS.iClass = dr["ICon"].ToString();
                lmS.IsActive = dr["IsActive"].ToString();
                lmS.PMIDFK = dr["PMIDFK"].ToString();


            }

            ////        List<LeftMenuSub> lmS = new List<LeftMenuSub>()

            ////        {
            ////            // Add Employee
            ////new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "AddEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Add Employee"},

            ////// Update Employee
            ////    new LeftMenuSub{ ID="1", liClass = "nav-item",aHref = "UpdateEmployee.aspx",  aClass = "nav-link", iClass = "nav-icon fas fa-tachometer-alt",pVal = "Update Employee"}





            ////        };








            return lmS;

        }

        public static string addLeftMenu(LeftMenu lm)
        {
            try {
                SqlParameter[] para = {

                //new SqlParameter("@PMID",lm.ID),
                new SqlParameter("@PMName",lm.pVal),
                new SqlParameter("@CSSClass",lm.liClass),
                new SqlParameter("@ICon",lm.iClass),
                new SqlParameter("@PageURL",lm.aHref),
                new SqlParameter("@aClass",lm.aClass),

            };
                string dup = "select count(*) as val from PageMaster where PMName=@PMName";
                string sqlInsert = "insert into PageMaster (PMName,CSSClass,ICon,IsActive,PageURL,aClass) values (@PMName,@CSSClass,@ICon,1,@PageURL,@aClass)";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, para);
                if (x == 0)
                {
                    x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sqlInsert, para);
                    if (x > 0)
                    {
                        return "1";
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    return "-1";

                }
            }
            catch (Exception e)
            {

                return e.ToString();
            }

        }
        public static string updateLeftMenu(LeftMenu lm)
        {
            try
            {
                SqlParameter[] para = {

                new SqlParameter("@PMID",lm.ID),
                new SqlParameter("@PMName",lm.pVal),
                new SqlParameter("@CSSClass",lm.liClass),
                new SqlParameter("@ICon",lm.iClass),
                new SqlParameter("@PageURL",lm.aHref),
                new SqlParameter("@aClass",lm.aClass),
                new SqlParameter("@IsActive",lm.IsActive)

            };
                string dup = "select count(*) as val from PageMaster where PMName=@PMName and PMID!=@PMID";
                string sqlInsert = "update  PageMaster set PMName=@PMName, CSSClass=@CSSClass, ICon=@ICon,IsActive=@IsActive,PageURL=@PageURL,aClass=@aClass where PMID=@PMID ";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, para);
                if (x == 0)
                {
                    x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sqlInsert, para);
                    if (x > 0)
                    {
                        return "1";
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    return "-1";

                }
            }
            catch (Exception e)
            {

                return e.ToString();
            }

        }
        public static string deleteLeftMenue(string ID)
        {
            return "App Call Success";
        }
        public static string addLeftMenuSub(LeftMenuSub lm)
        {
            try
            {
                SqlParameter[] para = {

                //new SqlParameter("@PMID",lm.ID),
                new SqlParameter("@PName",lm.pVal),
                new SqlParameter("@CSSClass",lm.liClass),
                new SqlParameter("@ICon",lm.iClass),
                new SqlParameter("@PageURL",lm.aHref),
                new SqlParameter("@aClass",lm.aClass),
                new SqlParameter("@PMIDFK",lm.PMIDFK)

            };
                string dup = "select count(*) as val from Pages where PName=@PName and PageURL=@PageURL";
                string sqlInsert = "insert into Pages (PName,CSSClass,ICon,IsActive,PageURL,aClass,PMIDFK) values (@PName,@CSSClass,@ICon,1,@PageURL,@aClass,@PMIDFK)";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, para);
                if (x == 0)
                {
                    x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sqlInsert, para);
                    if (x > 0)
                    {
                        return "1";
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    return "-1";

                }
            }
            catch (Exception e)
            {

                return e.ToString();
            }

        }

        public static string updateLeftMenuSub(LeftMenuSub lm)
        {
            try
            {
                SqlParameter[] para = {

                new SqlParameter("@PID",lm.ID),
                new SqlParameter("@PName",lm.pVal),
                new SqlParameter("@CSSClass",lm.liClass),
                new SqlParameter("@ICon",lm.iClass),
                new SqlParameter("@PageURL",lm.aHref),
                new SqlParameter("@aClass",lm.aClass),
                new SqlParameter("@PMIDFK",lm.PMIDFK),
                new SqlParameter("@IsActive",lm.IsActive)
            };
                string dup = "select count(*) as val from Pages where PName=@PName and PageURL=@PageURL and PID!=@PID";
                string sqlInsert = "update Pages set PName=@PName,CSSClass=@CSSClass,ICon=@ICon,PageURL=@PageURL,aClass=@aClass,PMIDFK=@PMIDFK,IsActive=@IsActive where PID=@PID";
                int x = (int)SqlHelper.ExecuteScalar(SqlHelper.Connect, CommandType.Text, dup, para);
                if (x == 0)
                {
                    x = SqlHelper.ExecuteNonQuery(SqlHelper.Connect, CommandType.Text, sqlInsert, para);
                    if (x > 0)
                    {
                        return "1";
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    return "-1";

                }
            }
            catch (Exception e)
            {

                return e.ToString();
            }

        }

        public static string deletePage(string ID)
        {
            return "API Call Success";
        }

        public static Response GetDBIcons()
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Data Found!" };
            DashDetails db = new DashDetails();
            try
            {
                db.TotalCanceleed = "0";
                db.MRIpt = "0";
                db.CTpt = "0";
                db.XrayPt = "0";
                db.USGPt = "0";
                db.OPGpt = "0";
                db.TotalPt = "0";
                db.BMDPt = "0";

                string dd = DateTime.Now.Date.ToString("MM-dd-yyyy");
                SqlParameter param = new SqlParameter("@Date",dd);//DateTime.Now.Date.ToString("MM-dd-yyyy")
                string sql = "select IsNull(count(PID),0)as PT from Patients where DateOfRegistration=@Date ;  " +
                   
                    " select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 1 --CT; " +
                    " select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 2 --USG; " +
                    "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 4 -- Xra;" +
                    " select IsNull(count(PatientIDFK), 0) as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 5 --MRI;" +
                    " select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 6 --OPG; " +
                    "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 7--BMD";

                DataSet ds = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql,param);

                // Total Patients
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    db.TotalPt = dr["PT"].ToString();
                }
                else
                {
                    db.TotalPt = "0";
                }
                

                // CT
                // Xray


                if (ds.Tables[1].Rows.Count > 0)
                {
                    DataRow dr1 = ds.Tables[1].Rows[0];
                    db.CTpt = dr1["PT"].ToString();
                }
                else
                {
                    db.CTpt = "0";
                }


                // USG
                sql = "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 2 --USG;";
                ds= SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                foreach (DataRow dr3 in ds.Tables[0].Rows)
                {
                   // DataRow dr3 = ds.Tables[2].Rows[0];
                    db.USGPt = dr3["PT"].ToString();
                }


                // Xray
                sql = "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 4 --Xray;";
                ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr4 = ds.Tables[0].Rows[0];
                    db.XrayPt = dr4["PT"].ToString();
                }



                // MRI
                sql = "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 5 --MRI;";
                ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr4 = ds.Tables[0].Rows[0];
                    db.MRIpt = dr4["PT"].ToString();
                }



                // OPG
                sql = "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 6 --OPG;";
                ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr4 = ds.Tables[0].Rows[0];
                    db.OPGpt = dr4["PT"].ToString();
                }


                // BMD
                sql = "select IsNull(count(PatientIDFK),0)as PT from PatientTestDetails where SampleTestDate = @Date and TestCatIDFK = 7 --BMD;";
                ds = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql, param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr4 = ds.Tables[0].Rows[0];
                    db.BMDPt = dr4["PT"].ToString();
                }

                //// Usg
                //DataRow dr4 = ds.Tables[0].Rows[0];
                //db.XrayPt = dr4["PT"].ToString();

                // return
                rp.IsSuccess = true;
                rp.Status = 1;
                rp.Message = "OK" ;
                rp.ResponseData = db;
                return rp;
            }
            catch (Exception er)
            {
                
                db.TotalCanceleed = "0";
                db.MRIpt = "0";
                db.CTpt = "0";
                db.XrayPt = "0";
                db.USGPt = "0";
                db.OPGpt = "0";
                db.TotalPt = "0";
                db.BMDPt = "0";

                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error in BLL Method: " + er.ToString();
                rp.ResponseData = db;
                return rp;
            }

        }
    }
}