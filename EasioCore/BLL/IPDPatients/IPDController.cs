using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class IPDController : ApiController
    {
        // GET: api/IPD
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/IPD/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/IPD
        public IHttpActionResult Post(int id,[FromBody]IPDData value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 1: // OBS IPD New Patient Entry
                        return Ok(IPDBLL.AddNewOBSIPDPatientPatient(value));

                    case 2: // Gnae  New Patient Entry
                        return Ok(IPDBLL.AddNewGynaeIPDPatientPatient(value));

                        // KEEP 3 to 5 Action Types Reserved for ShortStay Etc

                    case 6: // Get IPD Patient List on UserName & Dates [with Time] for Registration User [Full Stay Gynae & OBS]
                        return Ok(IPDBLL.UserWiseListOfIPDPatientsOnDateANDtimeRange(value));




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

        // PUT: api/IPD/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/IPD/5
        public void Delete(int id)
        {
        }
    }
}
