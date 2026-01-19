using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore.BLL.AnimalSurgery
{
    public class AnimalSItemsController : ApiController
    {
        // GET: api/AnimalSItems
        public async Task<IHttpActionResult> Get()
        {

            return Ok(await AnimalSItemsBLL.ListOfAnimalSItems());
        }
        // GET: api/AnimalSItems/5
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
                    case 0: // Get Animal Surgery Item by ID

                        return Ok(await AnimalSItemsBLL.GetAnimalSItemById(long.Parse(id)));

                    case 1: // Get Animal Surgery Items by OPD ID

                        return Ok(await AnimalSItemsBLL.GetAnimalSItemsByUIDIDFK(long.Parse(id)));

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

        // POST: api/AnimalSItems
       // [BasicAuthentication]
        public async Task<IHttpActionResult> Post(int id, [FromBody] List<AnimalSItems> value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };

            try
            {
                switch (id)
                {
                    case 1: // Save Animal Surgery Items (Add or Update based on AnimalSItemID)

                        rp = await AnimalSItemsBLL.SaveAnimalSItems(value);
                        return Ok(rp);

                    case 2: // Delete Animal Surgery Item

                        if (value != null && value.Count > 0)
                        {
                            rp = await AnimalSItemsBLL.DeleteAnimalSItem(value[0].AnimalSItemID, value[0].UpdatedBy);
                        }
                        else
                        {
                            rp.Message = "Animal Surgery Item data is required!";
                        }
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
        // PUT: api/AnimalSItems/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/AnimalSItems/5
        public void Delete(int id)
        {
        }
    }
}
