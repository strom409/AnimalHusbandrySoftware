using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{

    public class HTController : ApiController
    {
        // GET: api/HT
        public IHttpActionResult Get()
        {
            return Ok(HTBLL.getHT());
        }

        // GET: api/HT/5
        public IHttpActionResult Get(string id)
        {
            try
            {
                DateTime dt = Convert.ToDateTime(id);
                return Ok(HTBLL.FYearOfCurrentDate(dt));
            }
            catch
            {
                return Ok("Invalid date");
            }
        }

        // POST: api/HT
        public void Post([FromBody] string value)
        {
        }

        // PUT: api/HT/5
        [BasicAuthentication ]
        public IHttpActionResult Put( [FromBody]HT value)
        {
            return Ok(HTBLL.updateHT(value));
        }

        // DELETE: api/HT/5
        public void Delete(int id)
        {

        }
    }
}
