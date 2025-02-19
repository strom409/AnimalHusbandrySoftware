using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Microsoft.Owin.Security.OAuth;
using WebApiContrib.Formatting.Jsonp;
using Newtonsoft.Json.Serialization;
using System.Web.Http.Cors;
namespace EasioCore
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            //http://localhost:4200,http://localhost:55315,http://localhost:82,http://valleybooks.in,http://ng.easio.in,http://localhost:12818,http://127.0.0.1:5500,http://localhost:32009,

           config.EnableCors(new EnableCorsAttribute("http://localhost:4200,http://localhost:55315,http://localhost:82,http://valleybooks.in,http://ng.easio.in,http://localhost:12818,http://127.0.0.1:5500", headers: "*", methods: "*"));

           // EnableCorsAttribute cors = new EnableCorsAttribute("http://localhost:32009/jq.html", "*", "GET,POST");
           // config.EnableCors(cors);
            // Web API configuration and services
            // Configure Web API to use only bearer token authentication.
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            // For JSON Data
            config.Formatters.JsonFormatter.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();


            // FOR JQUERY CORS ISSUE OF PUT/DELETE
            //  var jsonpFormatter = new JsonpMediaTypeFormatter(config.Formatters.JsonFormatter);
            //  config.Formatters.Insert(0,jsonpFormatter);

            // TO SET  AUTHENTICATION GLOBALY TO THIS PROJECT UN COMMIT BELLOW LINE
            // config.Filters.Add(new BasicAuthentication());

        }


    }
}
