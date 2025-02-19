using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.User
{
    public class UserAccessController : ApiController
    {
        // GET: api/UserAccess
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/UserAccess/5
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuSubListOnPMIDs(id,"0"));
        }

        // POST: api/UserAccess
        public IHttpActionResult Post([FromBody]UserAccess value)
        {
            return Ok(userBLL.addToUserAccess(value));
        }

        // PUT: api/UserAccess/5
        public IHttpActionResult Put( [FromBody]UserAccess value)
        {
            return Ok(userBLL.updateUserAccess(value));
        }

        // DELETE: api/UserAccess/5
        public IHttpActionResult Delete(string id)
        {
            return Ok(userBLL.deleteUserAccess(id));
        }
    }
}
