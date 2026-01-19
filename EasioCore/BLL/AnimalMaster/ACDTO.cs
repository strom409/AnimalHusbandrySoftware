using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class ACDTO
    {
        public string ACID { get; set; }
        public string ACName { get; set; }
        public string ASID { get; set; }
        public string ABID { get; set; }
        public string Species { get; set; }
        public string BreedName { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }
        public int IsDeleted { get; set; } = 0;
    }
}