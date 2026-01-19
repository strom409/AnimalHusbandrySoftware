using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore
{
    public class SurgeryController : ApiController
    {
        // GET: api/Surgery
        public async Task<IHttpActionResult> Get()
        {

            return Ok(await SurgeryBLL.ListOfSeurgerTypes());
        }
        // GET: api/Surgery/5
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
                    case 0: // Get Surgery Dates on OpndNo

                        return Ok(await SurgeryBLL.SurgeryAppointOnOPDNo(id));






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

        // POST: api/Surgery
        [BasicAuthentication]
        public async Task<IHttpActionResult> Post(int id, [FromBody] SurgeryData value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };

            try
            {
                switch (id)
                {
                    case 1: // Add New Animal Surgery Appoinment Registration

                        rp = await SurgeryBLL.AddNewSurgeryDateAsync(value);
                        return Ok(rp);

                    case 2: // Update Surgery Appoinment 

                        rp = await SurgeryBLL.ChangeSurgeryDate(value);
                        return Ok(rp);

                    case 3: // Cancel Surgery Appoinment 

                        rp = await SurgeryBLL.CancelSurgeryAppointment(value);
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
        // PUT: api/Surgery/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Surgery/5
        public void Delete(int id)
        {
        }
    }
}
