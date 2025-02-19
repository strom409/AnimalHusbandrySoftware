using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.BLL.OPDPatient
{
    [BasicAuthentication]
    public class drUnitsController : ApiController
    {
        // GET: api/drUints
        public IHttpActionResult  Get()
        {
            return Ok(DrUnitBLL.GetLiveUnit());
        }

        // GET: api/drUints/5
        [BasicAuthentication]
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
                    case "0": // Live Unit
                        return Ok(DrUnitBLL.GetLiveUnitTimeAndDay());

        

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

        // POST: api/drUints
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/drUints/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/drUints/5
        public void Delete(int id)
        {
        }
    }
}
