using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EasioCore
{
    public class IPGController : ApiController
    {
        // GET: api/IPG
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/IPG/5
        public IHttpActionResult Get(string id)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Issue at Controller Level !" };
            try
            {


                string[] Ids = id.Split('_');

                int ID = int.Parse(Ids[0]);

                id = Ids[1];
                switch (ID)
                {

                    case 0: // Get Status And Deatils Of Transaction ON RefNo And Amount
                        return Ok(IPGBLL.GetTrsanctionStatusOnMerchantRefNoAndAmount(id));

           



                }
                rp.Message = "Invalid Action Type";
                return Ok(rp);

            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();
                return Ok(rp);
            }
        }

        // POST: api/IPG
        public IHttpActionResult Post([FromBody] IPGTransactions value)
        {
            Response rp = new Response { IsSuccess = true, Status = 0, Message = "Issue at Controller Level !" };
            try
            {



                switch (value.ActionType)
                {

                    case 0: // Create And Get TID form Fee
                        return Ok(IPGBLL.CreateAndGetTID(value));

                    case 1: // Update Form Fee Transaction of Rs50, GR Creation & Set Application Status 1
                        return Ok(IPGBLL.UpdateTransactionOfNewTradeRegistrationAndCreateGR(value));

                    case 2: // Create & TID for Trade Tax transaction
                        return Ok(IPGTradeTaxTransactionBLL.CreateAndGetTIDForTradeTaxOnlinePayment(value));

                    case 3: // Update Trade Tax transaction With IPG Ref. No.
                        return Ok(IPGTradeTaxTransactionBLL.UpdateTransactionWithIPGGeneratedRefNo(value));

                    case 4: // Update Trade Tax transaction When payment Successfull/Un Successfull
                        return Ok(IPGTradeTaxTransactionBLL.UpdateTransactionOFTradeTaxOnlineAndCreateGR(value));






                }
                rp.Message = "Invalid Action Type";
                return Ok(rp);
            }
            catch (Exception er)
            {
                rp.IsSuccess = false;
                rp.Status = -1;
                rp.Message = "Error: " + er.ToString();

                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "IPG Controler Post Method";
                el.PageName = "IPG Status";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                //if( erLog.Length>1) // IF Error in ErrorLogBLL
                // rp.Error =  " ErrorLog: " + erLog;
                #endregion


                return Ok(rp);
            }
        }

        // PUT: api/IPG/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/IPG/5
        public void Delete(int id)
        {
        }
    }
}
