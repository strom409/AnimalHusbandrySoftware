using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    [BasicAuthentication]
    public class IPDController : ApiController
    {
        // GET: api/IPD
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/IPD/5
        public IHttpActionResult Get(string ID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                ;
                string[] v = ID.Split('_');
                string TypeId = v[0];
                ID = v[1];
                switch (TypeId)
                {
                    case "1": // Search IPD Patients on MRD No
                        return Ok(IPDBLL.SearchPatientOnMRDNo(ID));

                 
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

                    case 7: // Discharge OBS Patient With Baby Details
                        return Ok(IPDBLL.DISCHARGE_OBSIPDPatientPatient(value));

                    case 8: // Discharge Gyne Patient 
                        return Ok(IPDBLL.DISCHARGE_GyneIPDPatientPatient(value));

                    case 9: // Get IPD Patient List on  Dates [with Time] for Registration User [Full Stay Gynae & OBS]
                        return Ok(IPDBLL.DateAndTimeWiseListOfIPDPatients(value));

                    case 10: // Get Dischaged List Of Patient on  Dates [with Time] for Registration User [Full Stay Gynae & OBS]
                        return Ok(IPDBLL.DischargeListOnDateAndTimeWiseListOfIPDPatients(value));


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
        public IHttpActionResult Put(int id, [FromBody]IPDCorrectionData value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 1: // Correction In IPD Patient (OBS)
                        return Ok(IPDBLL.CorrectionOBSIPDPatient(value));

                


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

        // DELETE: api/IPD/5
        public void Delete(int id)
        {
        }
    }
}
