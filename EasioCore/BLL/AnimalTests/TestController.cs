using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    [RoutePrefix("api/Tests")]
    public class TestsController : ApiController
    {
        // GET: api/Test

       
        public IHttpActionResult Get()
        {
            // Get All Test & Categories
            return Ok(TestBLL.GetAllTestsAndCatgsList());
        }

        // GET: api/Test/5/1
     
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
                    case 0: // Test ID Prmary Key

                        return Ok(TestBLL.GetTestOnID(id));

                    case 1:  // On Category ID

                        return Ok(TestBLL.GetTestListOnCatID(id));

                    case 2:  // On Category ID But Only Descriptive Result Type

                        return Ok(TestBLL.GetTestListOnCatIDOnlyDescriptive(id));

                    case 3:  // On Test List On LabID

                        return Ok(TestBLL.GetTestListOnLabID(id));

                    case 4:  // Get All Tests

                        return Ok(TestBLL.GetAllTestList());




                }
                return Ok(rp);
            }
            catch(Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Erro:"+er.ToString();
                return Ok(rp);
            }
            
        }

        // POST: api/Test
       
        public IHttpActionResult Post([FromBody]Test value)
        {
            return Ok(TestBLL.AddNewTest(value));
        }

        // PUT: api/Test/5
        
        public IHttpActionResult Put(int id, [FromBody] Test value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                
                switch (id)
                {
                    case 0: // Update Test 

                        return Ok(TestBLL.UpdateNewTest(value));


                    case 1:  // Delete Test

                        return Ok(TestBLL.DeleteTest(value));

                    case 2:  // Update Test Report Template

                        return Ok(TestBLL.UpdateTestReportTemplate(value));




                }

                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Erro:" + er.ToString();
                return Ok(rp);
            }

            
          
            return Ok(rp);
            
        }

        // DELETE: api/Test/5
       
        public void Delete(int id)
        {
        }
    }
}
