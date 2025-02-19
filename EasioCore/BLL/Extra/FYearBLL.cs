using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class FYearBLL
    {
    

        public static string FinancialYearOfSelectedDate(string CDate)
        {

            string rp = "NA";
            try
            {

                //string dt = Convert.ToDateTime(CDate).ToString("MM-dd-yyyy"); // Change the date format compulsory// For Server
                                                                                     // string dt =  Convert.ToDateTime(DateTime.Now).ToString("dd-MM-yyyy"); // Change 

                string currentFYear = DateBLL.FYearFromCurrentDate(Convert.ToDateTime(CDate));

                if (currentFYear.Length == 7)
                {
                    rp = currentFYear;
                    return rp;
                }

              


                return rp;
            }
            catch (Exception er)
            {


                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Current FYear";
                el.PageName = "FYear BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return "NAr";
            }
        }
        public static string LiveFinancialYear()
        {

            string rp = "NA";
            try
            {

                string dt = Convert.ToDateTime(DateTime.Now).ToString("MM-dd-yyyy"); // Change the date format compulsory// For Server
                                                                                     // string dt =  Convert.ToDateTime(DateTime.Now).ToString("dd-MM-yyyy"); // Change 

                string currentFYear = DateBLL.FYearFromCurrentDate(Convert.ToDateTime(dt));

                if (currentFYear.Length == 7)
                {
                    rp = currentFYear;
                    return rp;
                }




                return rp;
            }
            catch (Exception er)
            {


                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Current FYear";
                el.PageName = "FYear BLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion

                return "NAr";
            }
        }

    }
}