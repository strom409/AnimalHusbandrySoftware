using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.Controllers
{
    public class BrandController : ApiController
    {
        // GET: api/Brand
        public IHttpActionResult Get()
        {
            List<StockBrands> cl = new List<StockBrands>();
            cl = BrandBLL.getBList();
            return Ok(cl);
        }

        // GET: api/Brand/5
        public IHttpActionResult Get(long id)
        {
            return Ok(BrandBLL.getBOnID(id));
        }

        // POST: api/Brand
        public IHttpActionResult Post([FromBody]StockBrands value)
        {
            return Ok(BrandBLL.addNewB(value));
        }

        // PUT: api/Brand/5
        public IHttpActionResult Put([FromBody]StockBrands value)
        {
            return Ok(BrandBLL.updateB(value));
        }

        // DELETE: api/Brand/5
        public IHttpActionResult Delete(long id)
        {
            return Ok(BrandBLL.deleteB(id));
        }
    }
}
