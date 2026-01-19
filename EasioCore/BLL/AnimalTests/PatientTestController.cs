using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore.BLL.AnimalTests
{
  
    public class PatientTestController : ApiController
    {
        // GET: api/PatientTest
        [HttpGet]
   
        public IHttpActionResult Get()
        {
            return Ok("PatientTest API working");
        }

        // GET: api/PatientTest/0_123 or 1_456
        [HttpGet]

        public async Task<IHttpActionResult> Get(string id)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "Invalid Type ID",
                ResponseData = null
            };

            try
            {
                if (string.IsNullOrEmpty(id))
                    return Ok(rp);

                string[] v = id.Split('_');
                if (v.Length < 2)
                    return Ok(rp);

                int TypeId = int.Parse(v[0]);
                id = v[1];

                switch (TypeId)
                {
                    case 0: // Get Patient Test by PTID
                        return Ok(await PatientTestBLL.GetPatientTestsByUIDIDFK(long.Parse(id)));

                    case 1: // Get Patient Tests by TestIDFK
                        return Ok(await PatientTestBLL.GetPatientTestsByTestIDFK(long.Parse(id)));

                    default:
                        rp.Message = "Invalid Type";
                        break;
                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                return Ok(rp);
            }
        }


        // POST: api/PatientTest
        [HttpPost]
      
        public IHttpActionResult Post([FromBody] PatientTest value)
        {
            return Ok(PatientTestBLL.AddNewPatientTest(value));
        }

        // DELETE: api/PatientTest/123
        [HttpDelete]
        public IHttpActionResult Delete(long id, string updatedBy)
        {
            Response rp = new Response
            {
                IsSuccess = true,
                Status = 0,
                Message = "Invalid Request",
                ResponseData = null
            };

            try
            {
                if (id <= 0)
                {
                    rp.Message = "Invalid Patient Test ID";
                    return Ok(rp);
                }

                if (string.IsNullOrEmpty(updatedBy))
                {
                    rp.Message = "UpdatedBy is required";
                    return Ok(rp);
                }

                return Ok(PatientTestBLL.DeletePatientTest(id, updatedBy));
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                return Ok(rp);
            }
        }
    }
}
