using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class DashController : ApiController
    {
        // GET: api/Dash
        public IHttpActionResult  Get()
        {
            return Ok(DashBLL.leftMenuList("0")); // Both Active In Active
        }

        // GET: api/Dash/5
        public IHttpActionResult Get(string id)
        {
            return Ok(DashBLL.leftMenuOnID(id));
        }

        // POST: api/Dash
        public IHttpActionResult Post([FromBody]LeftMenu value)
        {
            return Ok(DashBLL.addLeftMenu(value));
        }

        // PUT: api/Dash/5
        public IHttpActionResult Put([FromBody]LeftMenu value)
        {
            return Ok(DashBLL.updateLeftMenu(value));
        }

        // DELETE: api/Dash/5
        public IHttpActionResult Delete(string ID)
        {
            return Ok(DashBLL.deleteLeftMenue(ID));
        }
    }
}
