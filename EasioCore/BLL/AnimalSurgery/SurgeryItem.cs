using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class SurgeryItem
    {
        public long SItemID { get; set; }

        public string SItemName { get; set; }

        public bool IsDeleted { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
    }

}