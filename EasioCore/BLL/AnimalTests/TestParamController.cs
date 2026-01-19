using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EasioCore.BLL.AnimalTests
{
    public class TestParamController : ApiController
    {

        public async Task<IHttpActionResult> Get()
        {

            return Ok(await TestParamBLL.GetAllTestParams());
        }

        // GET: api/TestParam/{id}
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

                string[] parts = id.Split('_');
                if (parts.Length < 2)
                    return Ok(rp);

                int typeId = Convert.ToInt32(parts[0]);

                switch (typeId)
                {
                    case 1: // TPID → 1_TPID
                        {
                            long tpid = Convert.ToInt64(parts[1]);
                            rp = await TestParamBLL.GetTestParamsByTPID(tpid);
                            break;
                        }

                    case 2: // TestIDFK → 2_TestIDFK
                        {
                            long testIdFk = Convert.ToInt64(parts[1]);
                            rp = await TestParamBLL.GetTestParamsByTestIDFK(testIdFk);
                            break;
                        }

                    case 3: // TestIDFK + ACIDFK → 3_TestIDFK_ACIDFK
                        {
                            if (parts.Length != 3)
                                return Ok(rp);

                            long testIdFk = Convert.ToInt64(parts[1]);
                            long acidFk = Convert.ToInt64(parts[2]);

                            rp = await TestParamBLL.GetTestParamsByTestIDFKAndACIDFK(testIdFk, acidFk);
                            break;
                        }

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
                rp.Message = "API Technical Error";
                rp.Error = er.ToString();

                ErrorBLL.CreateErrorLog(new ErrorLog
                {
                    Title = "Get TestParam",
                    PageName = "TestParam Controller",
                    Error = er.ToString()
                });

                return Ok(rp);
            }
        }



        // POST: api/TestParam
        [BasicAuthentication]
        public async Task<IHttpActionResult> Post(int id, [FromBody] TestParam value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };

            try
            {
                switch (id)
                {
                    case 1: // Add New TestParam
                        rp = await TestParamBLL.AddNewTestParamAsync(value);
                        break;

                    case 2: // Update TestParam
                        rp = await TestParamBLL.UpdateTestParamAsync(value);
                        break;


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


        // DELETE: api/TestParam/5
        [BasicAuthentication]
        public async Task<IHttpActionResult> Delete(long id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0 };

            try
            {
                rp = await TestParamBLL.DeleteTestParamAsync(id);
                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Delete Method: " + er;
                return Ok(rp);
            }
        }

        // PUT: api/TestParam/5
        public void Put(int id, [FromBody] string value)
        {
        }

    }
}
