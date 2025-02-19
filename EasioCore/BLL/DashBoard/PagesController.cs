using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class PagesController : ApiController
    {
        // GET: api/Pages
        
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Pages/5
        [BasicAuthentication]
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuSubList(id,"0"));
        }

        // POST: api/Pages
        [BasicAuthentication]
        public IHttpActionResult Post([FromBody]LeftMenuSub value)
        {
            return Ok(DashBLL.addLeftMenuSub(value));
        }

        [BasicAuthentication]
        // PUT: api/Pages/5
        public IHttpActionResult Put([FromBody]LeftMenuSub value)
        {
            return Ok(DashBLL.updateLeftMenuSub(value));
        }

        // DELETE: api/Pages/5
        [BasicAuthentication]
        public IHttpActionResult Delete(string id)
        {
            return Ok(DashBLL.deletePage(id));
        }
    }
}
