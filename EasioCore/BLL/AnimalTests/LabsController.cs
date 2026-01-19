using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.LAB.TestMaster
{
    public class LabsController : ApiController
    {
        // GET: api/Labs
        public IHttpActionResult Get()
        {
            return Ok(TestBLLMaster.GetLabs());
        }

        // GET: api/Labs/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Labs
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/Labs/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Labs/5
        public void Delete(int id)
        {
        }
    }
}
