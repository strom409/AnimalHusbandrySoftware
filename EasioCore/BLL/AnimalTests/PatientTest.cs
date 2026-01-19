using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class PatientTest
    {
        public long PTID { get; set; }
        public long UIDIDFK { get; set; }
        public long TestIDFK { get; set; }
        public string TestName { get; set; }
        public decimal Amount { get; set; }
        public DateTime TestDate { get; set; }
        public long TestCategoryIDFK { get; set; }
        public string UserName { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
        public bool IsCancelled { get; set; }
        public string TestReport { get; set; }

        public List<PatientTestParam> TestParams { get; set; }
    }
}