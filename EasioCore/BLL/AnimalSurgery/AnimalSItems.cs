using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class AnimalSItems
    {
        public long AnimalSItemID { get; set; }

        public long SItemIDFK { get; set; }
        public string SItemName { get; set; }   

        public long UIDIDFK { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedOn { get; set; }

        public string UpdatedBy { get; set; }

        public bool IsDeleted { get; set; }
    }
}