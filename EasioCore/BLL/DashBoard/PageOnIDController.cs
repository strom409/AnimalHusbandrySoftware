using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class PageOnIDController : ApiController
    {
        // GET: api/PageOnID
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/PageOnID/5
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuSubListOnID(id));
        }

        // POST: api/PageOnID
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/PageOnID/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/PageOnID/5
        public void Delete(int id)
        {
        }
    }
}
