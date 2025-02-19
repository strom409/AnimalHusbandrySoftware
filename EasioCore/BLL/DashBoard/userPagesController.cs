using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.DashBoard
{
    public class userPagesController : ApiController
    {
        // GET: api/userPages
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/userPages/5
        [BasicAuthentication]
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuSubListOnMPIDandPIDs(id,"1")); // Pages ON MasterID and PID
        }

        // POST: api/userPages
        public void Post([FromBody]UserAccess value)
        {
        }

        // PUT: api/userPages/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/userPages/5
        public void Delete(int id)
        {
        }
    }
}
