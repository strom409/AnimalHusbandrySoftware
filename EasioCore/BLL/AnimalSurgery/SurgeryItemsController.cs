using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore.BLL.AnimalSurgery
{
    public class SurgeryItemsController : ApiController
    {
        // GET: api/SurgeryItems
        public async Task<IHttpActionResult> Get()
        {

            return Ok(await SurgeryItemsBLL.ListOfSurgeryItems());
        }
        // GET: api/SurgeryItems/5
        public async Task<IHttpActionResult> Get(string id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                string[] v = id.Split('_');
                int TypeId = int.Parse(v[0]);
                id = v[1];
                switch (TypeId)
                {
                    case 0: // Get Surgery Item by ID

                        return Ok(await SurgeryItemsBLL.GetSurgeryItemById(long.Parse(id)));

                }
                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Erro:" + er.ToString();
                return Ok(rp);
            }

        }

        // POST: api/SurgeryItems
       // [BasicAuthentication]
        public async Task<IHttpActionResult> Post(int id, [FromBody] SurgeryItem value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };

            try
            {
                switch (id)
                {
                    case 1: // Add New Surgery Item

                        rp = await SurgeryItemsBLL.AddNewSurgeryItem(value);
                        return Ok(rp);

                    case 2: // Update Surgery Item

                        rp = await SurgeryItemsBLL.UpdateSurgeryItem(value);
                        return Ok(rp);

                    case 3: // Delete Surgery Item

                        rp = await SurgeryItemsBLL.DeleteSurgeryItem(value.SItemID, value.UpdatedBy);
                        return Ok(rp);


                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Post Method: " + er.ToString();
                return Ok(rp);
            }
        }
        // PUT: api/SurgeryItems/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/SurgeryItems/5
        public void Delete(int id)
        {
        }
    }
}
