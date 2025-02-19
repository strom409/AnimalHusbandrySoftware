using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using EasioCore.Models;
using EasioCore.BLL;

namespace EasioCore.Controllers
{
    public class StockSupplierController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage GetAllSuppliers()
        {
            try
            {
                var suppliers = StockSupplierBLL.GetAllSuppliers();
            
                return Request.CreateResponse(HttpStatusCode.OK, suppliers);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        [HttpGet]
        [Route("api/stocksupplier/{SSID}")]
        public HttpResponseMessage GetAllSupplierByID(long SSID)
        {
            try
            {
                var suppliers = StockSupplierBLL.GetAllSupplierByID(SSID);
                return Request.CreateResponse(HttpStatusCode.OK, suppliers);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        [HttpPost]
        public HttpResponseMessage AddSupplier([FromBody] StockSupplier Supplier)
        {
            try
            {

                string msg = StockSupplierBLL.AddSupplier(Supplier);
                return Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        [HttpPut]
        public HttpResponseMessage UpdateSupplier([FromBody] StockSupplier Supplier)
        {
            try
            {

                string msg = StockSupplierBLL.UpdateSupplier(Supplier);
                return Request.CreateResponse(HttpStatusCode.OK, msg);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        [HttpDelete]
        [Route("api/stocksupplier/{SSID}")]
        public HttpResponseMessage RemoveSupplier(long SSID)
        {
            try
            {
                var suppliers = StockSupplierBLL.deleteSupplier(SSID);
                return Request.CreateResponse(HttpStatusCode.OK, suppliers);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);
            }
        }
    }
}
