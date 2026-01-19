using System;
using System.Collections.Generic;

namespace EasioCore
{
    public class TestCategory
    {
        public long TestCategoryID { get; set; }
        public string TestCategoryName { get; set; }
        public string UserName { get; set; }
        public long TestgroupIDFK { get; set; }
        public string LastModifiedBy { get; set; }
        public string ManualReport { get; set; }
        public Nullable<Boolean> IsDeleted { get; set; }
        public string InterP { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string MDIDFK { get; set; }
        public string TestList { get; set; }
        public string RType { get; set; }
        public string LabIDFK { get; set; }
        public Nullable<int> IsPrimary { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public string IsActive { get; set; }
    }
}
