using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.User
{
    public class userAccessDataController : ApiController
    {
        // GET: api/userAccessData
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/userAccessData/5
        public IHttpActionResult Get(string id) // UID not UserName
        {
            // Get User Access Data from UserAccess Table on UID(UIDFK)
            return Ok(userBLL.getUserAccessData(id)); 
        }

        // POST: api/userAccessData
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/userAccessData/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/userAccessData/5
        public void Delete(int id)
        {
        }
    }
}
