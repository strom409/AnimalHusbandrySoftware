using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class DateBLL
    {
        public static String changeDateToMMDDYYYY(string dateDDMMYYYY)
        {
            string[] dd = dateDDMMYYYY.Split('-');

            string strDD = dd[0];
            string strMM = dd[1];
            string strYYYY = dd[2];
            string strMMDDYYYY = strMM + "-" + strDD + "-" + strYYYY;

            return strMMDDYYYY;
        }
        public static String changeDateToMMDDYYYY1(string dateDDMMYYYY)
        {
            string[] dd = dateDDMMYYYY.Split('-');

            string strDD = dd[1];
            string strMM = dd[0];
            string strYYYY = dd[2];
            string strMMDDYYYY = strMM + "-" + strDD + "-" + strYYYY;

            return strMMDDYYYY;
        }

        public static String getDateTimeNow()
        {
            string dd = (DateTime.Now.Day).ToString();
            string mm = (DateTime.Now.Month).ToString();
            string yyyy = (DateTime.Now.Year).ToString();

            if (dd.Length == 1)
            {
                dd = "0" + dd;
            }

            if (mm.Length == 1)
            {
                mm = "0" + mm;
            }

            string strDDMMYYYY = dd + "-" + mm + "-" + yyyy;

            return strDDMMYYYY;
        }
        public static String getDateTimeNowMMDDYYYY()
        {
            string dd = (DateTime.Now.Day).ToString();
            string mm = (DateTime.Now.Month).ToString();
            string yyyy = (DateTime.Now.Year).ToString();

            if (dd.Length == 1)
            {
                dd = "0" + dd;
            }

            if (mm.Length == 1)
            {
                mm = "0" + mm;
            }

            string strDDMMYYYY = mm + "-" + dd + "-" + yyyy;

            return strDDMMYYYY;
        }

        // Get financial Year from Date //date format must be: MMddyyyy
        public static string FYearFromCurrentDate(DateTime date)
        {
            string FYear = "NA";

            try
            {
                if (date.Month >= 4)
                {
                    string NextYear = (date.Year + 1).ToString();
                    NextYear = NextYear.Substring(2, 2);

                    FYear = date.Year.ToString() + "-" + NextYear;
                }
                else
                {
                    string PreYear = (date.Year - 1).ToString();
                    string CurrentYear = date.Year.ToString().Substring(2, 2);

                    FYear = PreYear + "-" + CurrentYear;
                }

                return FYear;
            }
            catch (Exception ex)
            {
                return FYear;

            }
        }
    }
}

