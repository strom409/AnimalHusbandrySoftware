using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class MenuController : ApiController
    {
        // GET: api/MainMenu
        public IHttpActionResult Get()
        {
            return Ok(DashBLL.leftMenuList("1")); // Only Active Master Pages
        }

        // GET: api/MainMenu/5
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuListOnIDs(id,"1")); // Only Active Pages , Master Pages
        }

        // POST: api/MainMenu
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/MainMenu/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/MainMenu/5
        public void Delete(int id)
        {
        }
    }
}
