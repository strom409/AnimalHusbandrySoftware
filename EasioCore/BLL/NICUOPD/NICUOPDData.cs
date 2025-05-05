using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class NICUOPDData
    {
        public string ID { get; set; }
        public string OPDNo { get; set; }
        public string PName { get; set; }
        public string Parentage { get; set; }
        public string Age { get; set; }
        public string AgeUnit { get; set; }
        public string Gender { get; set; } = "Female";
        public string PAddress { get; set; }
        public string MobileNo { get; set; }
  
        public string DrID { get; set; }
   
      
       
        public string UnitNo { get; set; }
        public string NICUType { get; set; }
     
        public string RDate { get; set; }
        public string DOB { get; set; }
        public string RTime { get; set; }
        public string STime { get; set; }
        public string TokenNo { get; set; }
        public int ActionType { get; set; }
        public string District { get; set; }
        public string UserName { get; set; }
 
        public string TAmount { get; set; } = "0";
    }
}