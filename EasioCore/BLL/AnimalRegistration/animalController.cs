using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore
{
    public class animalController : ApiController
    {
        // GET: api/animal
        public async Task<IHttpActionResult> Get()
        {

            return Ok(await AnimalDashBBLL.GetDBCountByDateAsync());
        }

        // GET: api/animal/5
        public async Task<IHttpActionResult> Get(string ID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {

                string[] v = ID.Split('_');
                string TypeId = v[0];
                ID = v[1];
                switch (TypeId)
                {
                    case "0": // Animal Species List All
                        return Ok(await AnimalDashBBLL.TotalDBCountByDateAsync());

                    case "1": // AnimalData on UID/OPD Number
                        return Ok(await AnimalBLL.GetDataonOPDNo(ID));


                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Get Method: " + er.ToString();
                return Ok(rp);
            }
        }


        [BasicAuthentication]
        public async Task<IHttpActionResult> Post(int id, [FromBody] AnimalRegistration value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };

            try
            {
                switch (id)
                {
                    case 1: // Add Animal Registration
                        
                            rp = await AnimalBLL.AddAnimalRegistrationAsync(value);
                            return Ok(rp);
                        
                    case 2: // Add Animal Treatement

                        rp = await AnimalTreatmentBLL.AnimalTreatmentAsync(value);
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
        // PUT: api/animal/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/animal/5
        public void Delete(int id)
        {
        }
    }
}
