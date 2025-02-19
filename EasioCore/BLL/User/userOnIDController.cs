using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class userOnIDController : ApiController
    {
        // GET: api/userOnID
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/userOnID/5
        public IHttpActionResult Get(string id)
        {
            return Ok(userBLL.getUserOnUN(id));
        }

        // POST: api/userOnID
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/userOnID/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/userOnID/5
        public void Delete(int id)
        {
        }
    }
}
