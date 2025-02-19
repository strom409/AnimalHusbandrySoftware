using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class Pages
    {
        public Nullable<long> PID { get; set; }
        public string PName { get; set; }
        public string PMIDFK { get; set; }
        public string CSSClass { get; set; }
        public string ICon { get; set; }
        public string aClass { get; set; }
        public Nullable<int> IsActive { get; set; }
        public string PageURL { get; set; }
    }
}