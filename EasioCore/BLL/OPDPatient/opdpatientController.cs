using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    [BasicAuthentication]
    public class opdpatientController : ApiController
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
        public IHttpActionResult Post(int id,[FromBody]OPDData value)

        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 1: // Add New Gynea OPD Patient

                        return Ok(OPDPatientBLL.AddNewOPDPatient(value));

                    case 2: // Add New OBS OPD Patient [Fresh Registration]

                        return Ok(OPDPatientBLL.AddNewOBSOPDPatient(value));

                    case 3: // Add FollowUp BOS OPD Patient [OBS Follow Up]

                        return Ok(OPDPatientBLL.AddFollowUPOBSOPDPatient(value));

                    case 4: // Add FollowUp Gyne OPD Patient [ Gyne FollowUp]

                        return Ok(OPDPatientBLL.AddFollowUpGyneOPDPatient(value));


                     case 5: // Get  User Wise  Patient List on User Name and Date , Time Range
                           return Ok(OPDPatientBLL.UserWiseListOfPatientsOnDateANDtimeRange(value));

                    case 6: // Get  Date Range  Patient List on User Name and Date , Time Range
                        return Ok(OPDPatientBLL.DateWiseListOfPatientsOnDateANDtimeRange(value));

                    case 7: // Get  District Wise  Patient List on Date Range & Distric Name
                        return Ok(OPDPatientBLL.DistrictAndDateWiseListOfPatients(value));

                    case 8: // Get  District Wise  Patient List on Date Range & Distric Name
                        return Ok(OPDPatientBLL.AgeAndDateWiseListOfPatients(value));

                    case 9: // Get   New Patient List on Date Range & Distric Name
                        return Ok(OPDPatientBLL.NewRegistration_AgeRangeAndDateWiseListOfOBSPatients(value));

                    case 10: // Get  District Wise New Patient List on Date Range & Distric Name
                        return Ok(OPDPatientBLL.NewRegistration_AgeRangeAndDistrictAndDateWiseListOfOBSPatients(value));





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
