using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class SurgeryData
    {
        public string AnimalName { get; set; }
        public string OwnerName { get; set; }
        public string OPDNo { get; set; }
        public string AIDFK { get; set; } // Animal ID
        public string SAID { get; set; } // Surgery AppoimentID 
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public string Category { get; set; }
        
        public string SurgeryTypeIDFK { get; set; }
        public string SurgeryTypeName { get; set; }
        public string SurgeryDate { get; set; }
        public string RDate { get; set; }
        public string SNoteIssued { get; set; }
        public string UserName { get; set; }
        public string UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
      //  public string UpdatedOn { get; set; }
        public int? IsCancelled { get; set; } = 0;
        public string SRemarks { get; set; } 
    }
}