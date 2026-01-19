using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json.Linq;

namespace EasioCore.BLL.AnimalMaster
{
    public class acController : ApiController
    {
        // GET: api/animalcatergory
        public IHttpActionResult Get()
        {

            return Ok(ACBLL.ACList());
        }

        // GET: api/drUints/5
        [BasicAuthentication]
        public async Task<IHttpActionResult> Get(string ID)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {
                
                string[] v = ID.Split('_');
                string TypeId = v[0];
                ID = v[1];
                switch (TypeId)
                {
                    case "0": // Animal Species List All
                        return Ok(ACBLL.ASList());

                    case "1": // Animal Species List On ACID
                        return Ok(ACBLL.ASListOnACIDFK(ID));

                    case "2": // Animal Breeds List On ACID
                        return Ok(ACBLL.BreedListOnACIDFK(ID));

               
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

        // GET: api/drUints/5
        [BasicAuthentication]
        public IHttpActionResult Post(int id, [FromBody] ACDTO value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Action Type", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 1: // Add New Species
                        return Ok(ACBLL.AddNewSpecies(value));

                    case 2: // Add New Breed
                        return Ok(ACBLL.AddNewBreed(value));

                    case 3: // Update Delete Species
                        return Ok(ACBLL.UpdateORDeleteSpecies(value));

                    case 4: // Update Delete Breeds
                        return Ok(ACBLL.UpdateORDeleteBreeds(value));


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

        // PUT: api/animalcatergory/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/animalcatergory/5
        public void Delete(int id)
        {
        }
    }
}
