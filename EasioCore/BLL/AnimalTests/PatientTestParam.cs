using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class PatientTestParam
    {
        public long PTPID { get; set; }
        public long PTIDFK { get; set; }
        public long UIDIDFK { get; set; }
        public long TestIDFK { get; set; }
        public string Result { get; set; }
        public string TestStatus { get; set; }
         public  string ParamName { get; set; } 
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
        public bool IsCancelled { get; set; }
    }
}