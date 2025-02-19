using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    [BasicAuthentication]
    public class doctorController : ApiController
    {
        // GET: api/doctor
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/doctor/5
        [BasicAuthentication]
        public IHttpActionResult Get(string id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                string[] v = id.Split('_');
                int TypeId = int.Parse(v[0]);
                id = v[1];
                switch (TypeId)
                {
                    case 0: // All Doctors List

                        return Ok(DoctorBLL.DrList());

                    case 1:  // On DID PK
                        return Ok(DoctorBLL.GetDrOnDID(id));
                    case 2:  // On DIDType 
                        return Ok(DoctorBLL.GetDrListOnType(id));

                    case 3:  // On Unit ID 
                        return Ok(DoctorBLL.GetDrOnUnitID(id));





                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Get Method: "+ er.ToString();
                return Ok(rp);
            }
        }

        // POST: api/doctor
        public IHttpActionResult Post([FromBody]Doctors value)
        {
            return Ok(DoctorBLL.AddNewDoctor(value));
        }

        // PUT: api/doctor/5
        public IHttpActionResult Put(int id, [FromBody] Doctors value)
        {



            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
               
                switch (id)
                {
                    case 0: // All Doctors List

                        return Ok(DoctorBLL.UpdateDoctor(value));

                   
                }
                return Ok(rp);
            }
            catch (Exception er) 
            {

                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error in Put Medthod data: " + er.ToString();
                return Ok(rp);
            
            
            }
            }

        // DELETE: api/doctor/5
        public IHttpActionResult Delete(int id)
        {
            return Ok("Delete Action Not Allowed at API");
        }
    }
}
