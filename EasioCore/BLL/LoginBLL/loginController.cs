using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Routing;
namespace EasioCore.Controllers
{
    public class loginController : ApiController
    {
        // GET: api/login
        public string Get()
        {
            return "NA";
        }

        // GET: api/login/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/login
        [Route("api/login")]
        [HttpPost]
        public IHttpActionResult Post([FromBody]User Us)
        {
            // return Ok(userBLL.getLoginAccess(Us));
            //return Ok(userBLL.getLogin(Us));

            return Ok(LoginBLL.LoginToGetAccess(Us));
            
        }

        // PUT: api/login/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/login/5
        public void Delete(int id)
        {
        }
    }
}
