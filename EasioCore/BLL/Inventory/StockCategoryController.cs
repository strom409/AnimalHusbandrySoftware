using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.Controllers
{
    public class StockCategoryController : ApiController
    {
        // GET: api/StockCategory
        public IHttpActionResult Get()
        {
            List<StockCategory> cl = new List<StockCategory>();
            cl = StockCatagoryBLL.getSCList();
            return Ok(cl);
        }

        // GET: api/StockCategory/5
        public IHttpActionResult Get(long id)
        {
            return Ok(StockCatagoryBLL.getSCOnID(id));
        }

        // POST: api/StockCategory
        public IHttpActionResult Post([FromBody]StockCategory value)
        {
            return Ok(StockCatagoryBLL.addNewSC(value));
        }

        // PUT: api/StockCategory/5
        public IHttpActionResult Put([FromBody]StockCategory value)
        {
            return Ok(StockCatagoryBLL.updateSC(value));
        }

        // DELETE: api/StockCategory/5
        public IHttpActionResult Delete(long id)
        {
            return Ok(StockCatagoryBLL.deleteSC(id));
        }
    }
}
