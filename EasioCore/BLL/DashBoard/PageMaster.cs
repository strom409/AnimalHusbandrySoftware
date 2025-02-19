using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class PageMaster
    {


        public Nullable<long> PMID { get; set; }
        public string PMName { get; set; }
        public string CSSClass { get; set; }
        public string ICon { get; set; }
        public string PageURL { get; set; }
        public string aClass { get; set; }
        public Nullable<int> IsActive { get; set; }
    }
}