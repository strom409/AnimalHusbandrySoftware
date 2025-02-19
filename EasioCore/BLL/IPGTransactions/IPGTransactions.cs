using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class IPGTransactions
    {
        public string TID { get; set; }
        public string TDate { get; set; }
        public string TTime { get; set; }
        public string Amount { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string IPGRefNo { get; set; }
        public string TransactionStatusValue { get; set; }
        public string TransactionStatus { get; set; }
        public string IPGType { get; set; }
        public string THIDFK { get; set; }
        public string AppIDFK { get; set; }
        public string UIDFK { get; set; }
        public string UserName { get; set; }
        public int ActionType { get; set; }

    }
}