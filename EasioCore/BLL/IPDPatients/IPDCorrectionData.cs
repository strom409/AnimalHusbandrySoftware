using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class IPDCorrectionData
    {
        public string ID { get; set; }
        public string IPDIDFK { get; set; }
        public string MRDNoK { get; set; }
        public string PatientName { get; set; }
        public string Parentage { get; set; }
        public string Address { get; set; }
        public string Age { get; set; }
        public string AgeUnit { get; set; }
        public string District { get; set; } 
        public string DeliveryType { get; set; } 
        public string DeliveryDate { get; set; } 

        public string MobileNo { get; set; }
        public string PatientType { get; set; }

        
        public string ChangedBy { get; set; }
        public string ChangedOn { get; set; }
        public string ChangeTime { get; set; }
        public string ChangeType { get; set; }
        public string ChangeRemarks { get; set; }
        public string FilePath { get; set; }
    }
}