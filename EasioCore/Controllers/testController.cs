using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace EasioCore
{
    public class testController : ApiController
    {
        // GET: api/test
        // [Authorize]
        [BasicAuthentication]
        public IHttpActionResult Get()
        {
            //var result=new string[] { "value1", "value2" };
            //string abc = "cashe data";
            //CasheBLL.Add("addTest", abc);
            string result = "Auth Testing";
           
            // return Ok( result);
            return Ok(DateTime.Now.ToString("ddMMyyhhmmss" ));
        }

        // GET: api/test/5
        public string Get(int id)
        {
            var result = "ok";// CasheBLL.Get("addTest");
            return result.ToString();
        }

        // POST: api/test
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/test/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/test/5
        public void Delete(int id)
        {
        }
    }
}
