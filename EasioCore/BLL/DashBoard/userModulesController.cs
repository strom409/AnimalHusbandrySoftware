using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.DashBoard
{
    public class userModulesController : ApiController
    {
        // GET: api/userModules
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/userModules/5
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuListOnIDs(id,"1")); // Only Active Ones
        }

        // POST: api/userModules
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/userModules/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/userModules/5
        public void Delete(int id)
        {
        }
    }
}
