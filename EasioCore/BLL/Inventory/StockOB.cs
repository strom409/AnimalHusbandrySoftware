using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore.Models
{
    public class StockOB
    {
        public long SOBID { get; set; }
        public long ItemIDFK { get; set; }
        public string Quantity { get; set; }
        public decimal Rate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime SOBDate { get; set; }
        public string UserName { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime updatedOn { get; set; }
    }
}