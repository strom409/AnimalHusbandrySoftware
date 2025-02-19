using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class getUTCDateController : ApiController
    {
        // GET: api/getUTDate
        public IHttpActionResult Get()
        {
            return Ok(getUTCBLL.getUTCDateddMMyyyy());
        }

        // GET: api/getUTDate/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/getUTDate
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/getUTDate/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/getUTDate/5
        public void Delete(int id)
        {
        }
    }
}
