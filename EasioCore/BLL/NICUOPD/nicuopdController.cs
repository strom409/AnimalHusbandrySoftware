using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    [BasicAuthentication]
    public class nicuopdController : ApiController
    {
        // GET: api/opdpatient
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/opdpatient/5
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
                    case "1": // Get OBS Patient Details On OBSBookNo
                        return Ok(OPDPatientBLL.OPDListOfPatienstOnOBSBookNo(ID));

                    case "2": // Get Patient Details On MobileNo
                        return Ok(OPDPatientBLL.OPDListOfPatienstOnMobileNo(ID));

                    case "3": // Get OBS Patient Details On PatientID
                        return Ok(OPDPatientBLL.OPDPatienstDeatilsOnPatientID(ID));

                    case "4": // Get  Patient Details On PatientID For DUPLICATE TICKET
                        return Ok(OPDPatientBLL.DuplicateOPDTicketOnPatientID(ID));

                    //case "5": // Get  User Wise  Patient List on User Name and Date , Time Range
                    //    return Ok(OPDPatientBLL.UserWiseListOfPatientsOnDateANDtimeRange(ID));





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

        // POST: api/opdpatient
        public IHttpActionResult Post(int id,[FromBody]NICUOPDData value)

        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 1: // Add New NiCu OPD

                        return Ok(NICUPatientBLL.AddNewNICUOPDPatient(value));

                    case 2: // Report User on Date Range With Time

                        return Ok(NICUOPDReportsBLL.UserWiseListOfPatientsOnDateANDtimeRange(value));

                    case 3: // NICU Report On Date & Time Range

                        return Ok(NICUOPDReportsBLL.DateWiseListOfPatientsOnDateANDtimeRange(value));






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

        // PUT: api/opdpatient/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/opdpatient/5
        public void Delete(int id)
        {
        }
    }
}
