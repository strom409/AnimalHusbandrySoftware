using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore.Models
{
    public class StockSupplier
    {
        public long SSID { get; set; }
        public string SName { get; set; }
        public string SAliasName { get; set; }
        public string Address { get; set; }
        public string SPhone { get; set; }
        public string SEmail { get; set; }
        public string SAadhar { get; set; }
        public string SPAN { get; set; }
        public string SGST { get; set; }
        public long LIDFK { get; set; }
        public bool IsDeleted { get; set; }
        public string Remarks { get; set; }
        public string UserName { get; set; }
        public DateTime SDate { get; set; }
        public DateTime SUpdatedOn { get; set; }
        public string SUpdatedBy { get; set; }
    }
}