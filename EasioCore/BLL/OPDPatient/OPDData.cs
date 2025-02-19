using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class OPDData
    {
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string Age { get; set; }
        public string AgeUnit { get; set; }
        public string Gender { get; set; } = "Female";
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string PhoneNo { get; set; }
        public string DateOfRegistration { get; set; }
        public string FUDate { get; set; }
        public string UserName { get; set; }
        public string PatientCategory { get; set; }
        public string DeletedBy { get; set; }
        public string UnitID { get; set; }
        public string FYear { get; set; }
        public string SystemYear { get; set; }
        public string SystemMonth { get; set; }
        public string DoctorID { get; set; }
        public string RegTime { get; set; }
        public string Parentage { get; set; }
        public string AadhaarNo { get; set; }
        public string ABHANo { get; set; }
        public string SystemTime { get; set; }
        public string OBSBookNo { get; set; }
        public string OPDID { get; set; }
        public string UID { get; set; }
        public string OPDNo { get; set; }
        public string IsFollowup { get; set; } = "0";
        public string IsEmergency { get; set; } = "0";
        public string UnitIDFK { get; set; }
        public string OPDTypeIDFK { get; set; }
        public string IsMLC { get; set; }
        public string MLCRemarks { get; set; }
        public string CabinNo { get; set; }
        public string RefferedFrom { get; set; }
        public string RDate { get; set; }
        public string RTime { get; set; }
        public string STime { get; set; }
        public string TokenNo { get; set; }
        public int ActionType { get; set; }
        public string District { get; set; }
        public string TSNo { get; set; } = "0";
        public string TAmount { get; set; } = "0";
    }
}