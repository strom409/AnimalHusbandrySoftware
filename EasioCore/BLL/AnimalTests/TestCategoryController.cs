using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class TestCategoryController : ApiController
    {
        // GET: api/TestCategory
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/TestCategory/5

       
        public IHttpActionResult Get(string  id)
        {
            string[] v = id.Split('_');
            int TypeId = int.Parse(v[0]);
            id = v[1];
            switch (TypeId)
            {
                case 0: // TestCatgory ID Prmary Key

                    return Ok(TestBLLMaster.GetTestCategoryOnID(id));

                case 1:  // On On Test GroupID ID

                    return Ok(TestBLLMaster.GetTestCategoryList());
                case 2:  // On On Test TestCatIDs

                    return Ok(TestBLLMaster.GetTestCategoryOnIDs(id));

                case 3:  // Get Test Category List On Lab ID
                     return Ok(TestBLLMaster.GetTestCategoryListOnLabID(id));

                case 4:  // Get All Test Category List 4|0
                    return Ok(TestBLLMaster.GetAllTestCategoryList());




            }
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            return Ok(rp);

            

        }

        // POST: api/TestCategory
        public IHttpActionResult Post([FromBody]TestCategory tc)
        {
            return Ok(TestBLLMaster.AddTestCategory(tc));
        }

        // PUT: api/TestCategory/5
        public IHttpActionResult Put(int id, [FromBody]TestCategory value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };

            try
            {

                switch (id)
                {
                    case 0: // Update Test Category

                        return Ok(TestBLLMaster.UpdateTestCategory(value));

                    case 1: // Delete Test Category

                        return Ok(TestBLLMaster.DeleteTestCategory(value));





                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error at Controller Put Method: " + er.ToString();
                return Ok(rp);
            }
        }

        // DELETE: api/TestCategory/5
        public void Delete(int id)
        {
        }
    }
}
