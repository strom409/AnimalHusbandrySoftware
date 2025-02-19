using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EasioCore
{
    public class Response
    {
        public bool IsSuccess { set; get; }
        public string Message { get; set; }
        public int Status { get; set; }
        public object ResponseData { get; set; } = null;
        public string Error { get; set; }

    }
}