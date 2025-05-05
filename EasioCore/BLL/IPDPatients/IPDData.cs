using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class IPDData
    {
        public string IPDID { get; set; }
        public string MRDNo { get; set; }
        public string PatientName { get; set; }
        public string Age { get; set; }
        public string AgeUnit { get; set; }
        public string Gender { get; set; } = "Female";
        
        public string MobileNo { get; set; }
        public string PhoneNo { get; set; }
        public string UserName { get; set; }

        public string Parentage { get; set; }
        public string AadhaarNo { get; set; }
        public string ABHANo { get; set; }
        public string Address { get; set; }

        public string DeletedBy { get; set; }
         public string FYear { get; set; }
        public string SystemYear { get; set; }
        public string SystemMonth { get; set; }
        
       
       

        public string DoctorID { get; set; }
        public string OBSBookNo { get; set; }
        public string OPDIDFK { get; set; }
        public string UID { get; set; }
        public string IsEmergency { get; set; } = "0";
        public string UnitIDFK { get; set; }
        public string PatientType { get; set; } // OBS/Gynea [1: OBS , 2:Gynae]
        public string IsMLC { get; set; }
        public string MLCRemarks { get; set; }
        public string StayType { get; set; } // Full/SSA
   
        public string RefferedFrom { get; set; }
         public int ActionType { get; set; }
        public string District { get; set; }
        public string TSNo { get; set; } = "0";
        public string TAmount { get; set; } = "0";
        public string IsDeath { get; set; } = "0";

        #region DOA/Discharge Properties
        
        public string DOA { get; set; }
        public string DOASystem { get; set; }
        public string AdmissionTime { get; set; }
        public string IsDischarged { get; set; }
        public string DOD { get; set; }
        public string DODSystem { get; set; }
        public string DODTime { get; set; }
        public string DischargeRemarks { get; set; } = "0";
        public string DischargedBy { get; set; } = "0";
        public string CauseOfDeath { get; set; } = "0";
        public string DischargedType { get; set; } = "0";
        public string DateOfDeath { get; set; } = "0";
        public string TimeOfDeath { get; set; } = "0";
        public string DeliveryDate { get; set; } = "0";
        public string DeliveryTime { get; set; } = "0";
        public string DeliveryType { get; set; } = "NA";
        public string BabyGender { get; set; } 
        #endregion
    }
}