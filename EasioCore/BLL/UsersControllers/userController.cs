using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore.Controllers
{
   // [BasicAuthentication]
    public class userController : ApiController
    {
        // GET: api/user
        //public IHttpActionResult Get()
        //{
        //    return Ok(userBLL.GetUserTypes());
        //}

        // GET: api/user/5

        //public IHttpActionResult Get()
        //{
        //    return Ok(userBLL.AllUsers());
        //}
        //public IHttpActionResult Get([FromBody]User Us)
        //{
        //    return Ok(userBLL.getLoginAccess(Us));
        //}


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
                    case "0": // Get All Users
                          return Ok(userBLL.AllUsers());

                    case "1": // Get All Users On User Type ID
                        return Ok(userBLL.AllUsersOnUserType(ID));

                    case "2": // Get All Users On Ward No for SMC
                        return Ok(userBLL.AllUsersOnWardNo(ID));

                    case "3": // Get All Users On Ward No And UserTpeID
                        return Ok(userBLL.AllUsersOnWardNoAndUserType(ID));

                    case "4": // Get Only Ward Officer User For Particular Ward
                        return Ok(userBLL.AllUsersOnWardNoForWardOfficersOnlyForParticularWard(ID));


                    case "5": // Get  Ward Officer  Of Particular Ward And CRO Users On Type For ARO User
                        return Ok(userBLL.AllUsersOnWardNoAndUserTypeForARO(ID));


                    case "6": // Get  Ward Officer  Of Particular Ward And CRO Users On Type For ARO User
                        return Ok(userBLL.AllAROUsers());

                    case "7": // Get  Users And PW
                        return Ok(userBLL.AllUsersANPW(ID));
                        //case 1:  // On Date Range
                        //    return Ok(ReceiptBLL.GetReceiptListOnDates(id)); // Test Cat ID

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

        // POST: api/user
        //[BasicAuthentication]
       // [BasicAuthentication]
        public IHttpActionResult Post([FromBody]User value)
        {
            return Ok(userBLL.addNewUSer(value));
        }

        // PUT: api/user/5
       // [BasicAuthentication]
        public IHttpActionResult Put(int id, [FromBody] User value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Invalid Type ID", ResponseData = null };
            try
            {

                switch (id)
                {
                    case 0: // Change Password

                        return Ok(userBLL.ChnageUserPassword(value));

                    case 1: // Update Users Profile
                        return Ok(userBLL.updateUserProfile(value));

                    case 2: // Update Users To De Activate
                        return Ok(userBLL.updateUserActivationToDeActivate(value));

                    case 3: // Update Users To De Activate
                        return Ok(userBLL.updateUserActivationToActivate(value));

                    case 4: // Reset User's Password
                        return Ok(userBLL.ReSetUsersPassword(value));

                        //case 1:  // On Date Range
                        //    return Ok(ReceiptBLL.GetReceiptListOnDates(id)); // Test Cat ID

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

        // DELETE: api/user/5
        public void Delete(int id)
        {
        }
    }
}
