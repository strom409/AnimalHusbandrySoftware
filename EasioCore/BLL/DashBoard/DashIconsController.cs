using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class DashIconsController : ApiController
    {
        // GET: api/DashIcons
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/DashIcons/5
        public IHttpActionResult Get(string id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                string[] v = id.Split('|');
                int TypeId = int.Parse(v[0]);
                id = v[1];
                switch (TypeId)
                {
                    case 0: // All Un Analysed List

                        return Ok(DashBLL.GetDBIcons());

                    //case 1:  // On DID PK
                    //    return Ok(reportBLL.GetAnalyseListOnCatID(id)); // Test Cat ID
                    //case 2:  // On DIDType 
                    //    return Ok(DoctorBLL.GetDrListOnType(id));





                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                DashBoard db = new DashBoard();
                db.TotalCanceleed = "0";
                db.MRIpt= "0";
                db.CTpt= "0";
                db.XrayPt= "0"; 
                db.USGPt= "0";
                db.OPGpt= "0"; 
                db.TotalPt= "0";
                db.BMDPt= "0";

                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Get Method: " + er.ToString();
                return Ok(rp);
            }
        }

        // POST: api/DashIcons
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/DashIcons/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/DashIcons/5
        public void Delete(int id)
        {
        }
    }
}
