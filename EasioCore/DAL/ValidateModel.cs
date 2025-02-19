using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class ValidateModel
    {
        public static string CheckNull(string value, string newVal)
        {
            if (string.IsNullOrEmpty(value))
            {
                value = newVal;
            }
            return value;
        }

        public static bool IsNumeric(string val)
        {
            Int64 num = 0;
            return Int64.TryParse(val, out num);
        }
    }
}