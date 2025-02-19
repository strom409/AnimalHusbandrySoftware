using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace EasioCore
{
    public class BasicAuthentication : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            try { 
            //base.OnAuthorization(actionContext);
            if(actionContext.Request.Headers.Authorization==null)
            {
                  
                // If accessed without Providing Base Authorization
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            }
            else
            {

                string AuthToken = actionContext.Request.Headers.Authorization.Parameter;
                // Decode The Token Bellow
                string DecodedAuthToken = Encoding.UTF8.GetString(Convert.FromBase64String(AuthToken));
                // Split username & password on ":"
                string[] usernameANDpassword = DecodedAuthToken.Split(':');
                string UN = usernameANDpassword[0]; // User Name
                string PW = usernameANDpassword[1]; // Password
                string UserType = usernameANDpassword[2]; // User Type
                string TokenID = usernameANDpassword[3]; // Token ID Created in TokenBLL

              if(TokenBLL.ValidateTokenExpiry(TokenID))// Token Expiry
                    {
                        Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(UN), null);

                        //if (UN == "javeed" && PW == "123456!@#" && UserType == "1")
                        //{
                        //    Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(UN), null);
                        //}
                        //else
                        //{
                        //    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        //}

                    }

                   else
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);

                    }


              
               }

            }
            catch (Exception er)
            {
                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Authentication Validation";
                el.PageName = "OnAuthorization Method of BasicAuthentication Class";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);
                
                #endregion

                // If accessed without Providing Base Authorization
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
               
            }
        }
    }

    public class AuthenticationWithGUIDvalue : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            try
            {
                // APP SETTINGS IN WEB.CONFIG
                string Security = ConfigurationManager.AppSettings["Security"].ToString();
                if (Security == "true")
                {
                    //base.OnAuthorization(actionContext);
                    if (actionContext.Request.Headers.Authorization == null)
                    {
                        // If accessed without Providing Base Authorization
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                    }
                    else
                    {

                        string AuthToken = actionContext.Request.Headers.Authorization.Parameter;
                        // Decode The Token Bellow
                        string DecodedAuthToken = Encoding.UTF8.GetString(Convert.FromBase64String(AuthToken));
                        // Split username & password on ":"
                        string[] usernameANDpassword = DecodedAuthToken.Split(':');
                        string UN = usernameANDpassword[0]; // User Name
                        string PW = usernameANDpassword[1]; // Password
                        string UserType = usernameANDpassword[2]; // User Type
                        string TokenID = usernameANDpassword[3]; // Token ID Created in TokenBLL

                        if (TokenBLL.ValidateTokenExpiry(TokenID))// Token Expiry
                        {
                            Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(UN), null);

                            ////if (UN == "javeed" && PW == "123456!@#" && UserType == "1") // Check In Database
                            ////{
                            ////    Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(UN), null);
                            ////}
                            ////else
                            ////{
                            ////    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                            ////}

                        }
                        else
                        {
                            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);

                        }



                    }
                }
                else
                {
                    Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity("ok"), null);
                }
            }
            catch (Exception er)
            {
                #region Error Logs
                ErrorLog el = new ErrorLog();
                el.Title = "Authentication Validation";
                el.PageName = "OnAuthorization Method of BasicAuthentication Class";
                el.Error = er.ToString();
                string erLog = ErrorBLL.CreateErrorLog(el);

                #endregion

                // If accessed without Providing Base Authorization
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);

            }

        }
    }
}