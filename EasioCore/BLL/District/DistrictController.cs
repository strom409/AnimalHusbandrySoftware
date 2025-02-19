using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.District
{
    [BasicAuthentication]
    public class DistrictController : ApiController
    {
        // GET: api/District
        public IHttpActionResult Get()
        {
            return Ok(DisctrictBLL.ListOfDistricts());
        }

        // GET: api/District/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/District
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/District/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/District/5
        public void Delete(int id)
        {
        }
    }
}
