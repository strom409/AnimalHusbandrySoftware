using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class ErrorController : ApiController
    {
        // GET: api/Error
        public IHttpActionResult Get()
        {
            // return Ok(ErrorBLL.CreateFileOnSharedPath());
            abc a = new abc();
            return Ok(a.FileUpload());
        }

        // GET: api/Error/5
        public IHttpActionResult Get(string id)
        {
            return Ok(ErrorBLL.CreateLog(id));
        }

        // POST: api/Error
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/Error/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Error/5
        public void Delete(int id)
        {
        }
    }
}
