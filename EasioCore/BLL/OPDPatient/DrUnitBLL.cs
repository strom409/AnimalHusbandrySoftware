using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class DrUnitBLL
    {
        #region Get Live Unit
        public static Response GetLiveUnit()
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "TID not created!" };
            try
            {

                // string dateString = line.Split('|')[3];
                string dateString = "202410210943";
               // DateTime TestdateTime = DateTime.ParseExact(dateString, "yyyyMMddHHmm", null);
                DateTime TestdateTime = DateTime.ParseExact(dateString, "yyyyMMddHHmm", null);
                string SampleDate = TestdateTime.ToString("MM-dd-yyyy");
               // SampleDate = TestdateTime.ToString();
               rp.Message = SampleDate;
                return rp;

                DrUnits drUnit = new DrUnits() { UnitNo = 1,UnitName="Unit 1st" };

                TimeSpan startTime = new TimeSpan(9, 0, 0);  // 9:00 AM
                TimeSpan endTime = new TimeSpan(12, 0, 0);   // 12:00 PM
                rp.Status = 1;
                rp.ResponseData = drUnit;

                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = "API : " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "IPGTransactions TID Creation";
                el.PageName = "IPGTransactions TID Creation";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }

        public static Response GetLiveUnitTimeAndDay()
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Unit Timing!" };
            try
            {
                string DayName = "Sunday";
                DrUnits drUnit = new DrUnits() { UnitNo = 1, UnitName = "Unit 1st", DayName="NA"};

                // You can have a constant time slot or fetch it from DB if you prefer
                TimeSpan startTime = new TimeSpan(8, 00, 0);  // 8:00 AM today
                TimeSpan endTime = new TimeSpan(7, 59, 0);   // 8:59 AM next day

                TimeSpan MidNightendTime = new TimeSpan(00, 00,00);   // Mid Night 12:00 AM

                DateTime todayDate = DateTime.Today;
                DateTime tomorrowDate = todayDate.AddDays(1);
                DateTime tomorrowDateUpto9AM = DateTime.Today.Add(endTime);

                DateTime MidDate = DateTime.Today;  

                // Defining start and end DateTime (Today 9:00 AM to Tomorrow 8:59 AM)
                DateTime startDateTime = todayDate.Add(startTime);       // Today 9:00 AM
                DateTime endDateTime = tomorrowDate.Add(endTime);        // Tomorrow 8:59
                DateTime MNDateTime = MidDate.Add(MidNightendTime);        // Mid Night 00:00
                                                                         // 
               


                DateTime currentDateTime = DateTime.Now;  // Current time
                // Formatting for display in 12-hour format
                string start12HourFormat = startDateTime.ToString("hh:mm tt");
                string end12HourFormat = endDateTime.ToString("hh:mm tt");
                string current12HourFormat = currentDateTime.ToString("hh:mm tt");
                string MidNit = MNDateTime.ToString("hh:mm tt");

                
                // Check if current time is FRom Midnit Time till 9:00 AM of Next Day
                if (currentDateTime >= MNDateTime && currentDateTime <= tomorrowDateUpto9AM)
                {
                   // rp.Message = $" Timing Next Day Upto: {tomorrowDateUpto9AM} Day: {DateTime.Now.AddDays(-1).DayOfWeek}";
                    DayName = DateTime.Now.AddDays(-1).DayOfWeek.ToString();
                }
                else
                {
                    DayName= DateTime.Now.DayOfWeek.ToString();
                     //rp.Message = $"Current Day {DateTime.Now.DayOfWeek}";
                }


                string sql = "select * from DrUnits where DayName='" + DayName + "'";
                DataSet dsUnit = SqlHelper.ExecuteDataset(SqlHelper.Connect,CommandType.Text,sql);

                if(dsUnit.Tables.Count>0)
                {
                    DataRow dr = dsUnit.Tables[0].Rows[0];
                    drUnit.DayName= DayName;
                    drUnit.UnitNo = int.Parse( dr["UnitNo"].ToString());
                    drUnit.UnitName = dr["UnitName"].ToString();
                    drUnit.HOU = dr["HOU"].ToString();
                    rp.Message = "Ok";
                    rp.Status = 1;
                }


                rp.ResponseData = drUnit;

                return rp;
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Technical Error";
                rp.Error = "API : " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "IPGTransactions TID Creation";
                el.PageName = "IPGTransactions TID Creation";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return rp;
            }
        }

        public static string GetUnitNameAndDayOnUinitNo(string UinitNo)
        {
            string UniNameAndDay = "NA";
            
            try
            {

                string sql = "select UnitName+' ('+DayName+')' as val from DrUnits where UnitNo="+ UinitNo ;
                DataSet dsUnit = SqlHelper.ExecuteDataset(SqlHelper.Connect, CommandType.Text, sql);

                if (dsUnit.Tables.Count > 0)
                {
                    DataRow dr = dsUnit.Tables[0].Rows[0];
                    UniNameAndDay = dr["val"].ToString();
                   
                }
              

                

                return UniNameAndDay;
            }
            catch (Exception er)
            {
               

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "UnitName And DayName";
                el.PageName = "DrUnitBLL";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion




                return UniNameAndDay;
            }
        }
        #endregion
    }
}