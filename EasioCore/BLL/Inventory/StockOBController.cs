using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using EasioCore.Models;
using EasioCore.BLL;

namespace EasioCore.Controllers
{
    public class StockOBController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage GetAllSOB()
        {
            try
            {
                var SOB = StockBOBLL.GetAllSOB();

            return Request.CreateResponse(HttpStatusCode.OK, SOB);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.ToString());
            }
        }
        [HttpPost]
        public HttpResponseMessage AddStockOB([FromBody] List<StockOB> OB)
        {
            try
            {
                string msg = StockBOBLL.AddStockOB(OB);
              return  Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.ToString());
            }
        }
        [HttpPut]
        public HttpResponseMessage UpdateStockOB([FromBody] List<StockOB> OB)
        {
            try
            {
                string msg = StockBOBLL.UpdateSupplier(OB);
                return Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.ToString());
            }
        }
        [HttpDelete]
        [Route("api/StockOB/{SOBID}")]
        public HttpResponseMessage DeleteStockOB(long SOBID)
        {
            try
            {
                string msg = StockBOBLL.deleteSupplier(SOBID);
                return Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.ToString());
            }
        }
    }
}
