using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class UserMenueModel
    {
        public long ID { get; set; }
        public string TypeID { get; set; }
        public string TypeName { get; set; }
        public string RoutePath { get; set; }
    }
}