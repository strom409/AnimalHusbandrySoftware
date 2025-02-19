using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class TokenEntity
    {
        public string UserId { get; set; }
        public string IssuedOn { get; set; }
        public string ExpiresOn { get; set; }
        public string AuthToken { get; set; }
       
    }
}