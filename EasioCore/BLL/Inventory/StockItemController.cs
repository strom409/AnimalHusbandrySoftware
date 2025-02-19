using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using EasioCore;

namespace EasioCore.Controllers
{
    public class StockItemController : ApiController
    {
        // GET: api/StockItem
        public IHttpActionResult Get()
        {
            
            return Ok(StockItemBLL.getAllStockItems());
        }

        // GET: api/StockItem/5
        public IHttpActionResult Get(string id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            try {


                //if (ValidateModel.IsNumeric(id))
                //{

                    string[] v = id.Split('|');
                    int TypeId = int.Parse(v[0]);
                    id = v[1];
                    switch (TypeId)
                    {
                        case 0: // All Un Analysed List

                            return Ok(StockItemBLL.getAllStockItems());

                        case 1:  // On StockItemID PK
                            return Ok(StockItemBLL.getStockItemByID(Convert.ToInt64(id))); //  ID
                    //case 2:  // On DIDType 
                    //        return Ok(DoctorBLL.GetDrListOnType(id));





                    }



                    rp.Status = 0;
                    rp.Message = "Invalid TypeID";
                    rp.ResponseData = null;
                    return Ok(rp);
                //}
                //else
                //{
                //    rp.Status = 1;
                //    rp.Message = "Invalid id";
                //    return Ok(rp);
                //}
                //else
                //{
                //    List<StockItem> stockitem = new List<StockItem>();
                //    stockitem = StockItemBLL.SearchStockItems(id);
                //    return stockitem);
                //}


            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controler: " + er.ToString();
                return Ok(rp);

            }

         
        }
        // POST: api/StockItem
        public IHttpActionResult Post([FromBody]StockItem stockItem)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            try
            {
                return Ok(StockItemBLL.addStockItem(stockItem));
            }
            catch (Exception er) 
            {
                rp.Status = -1;
                rp.Message="Error "+er.ToString();
                return Ok(rp);
            }
        }

        // PUT: api/StockItem/5
        public IHttpActionResult Put(int id, [FromBody]StockItem stockItem)
        {
            // id==0
            return Ok(StockItemBLL.updateStockItem(stockItem));
        }

        // DELETE: api/StockItem/5
        public IHttpActionResult Delete(int id)
        {

            Response rp = new Response { IsSuccess = true, Status = 0, Message = "No Action" };
            try
            {
                // return Ok(StockItemBLL.addStockItem(stockItem));
                //return Ok("Request Received but not allowed at API Level");

                rp.Message = "Request Received but not allowed at API Level";
                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.Status = -1;
                rp.Message = "Error " + er.ToString();
                return Ok(rp);
            }
            //return Ok(StockItemBLL.deleteStockItem(id));
        }
    }
}
