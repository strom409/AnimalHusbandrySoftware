using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class TestParam
    {
        public long TPID { get; set; }

        public long TestIDFK { get; set; } = 0;

        public string ParamName { get; set; }

        public string ParamCode { get; set; }

        public long ACIDFK { get; set; } = 0;

        public decimal? MinValue { get; set; }

        public decimal? MaxValue { get; set; }
        public string UnitName { get; set; }

        public string RefRange { get; set; }

        public DateTime UpdatedOn { get; set; } = DateTime.Now;

        public string UpdatedBy { get; set; }
    }
}