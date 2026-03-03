using FirebaseAdmin.Auth;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace WebApp_Firebase
{
    /// <summary>
    /// Summary description for VerifyToken1
    /// </summary>
    public class VerifyToken : HttpTaskAsyncHandler, IRequiresSessionState
    {

        public override bool IsReusable
        {
            // Return false in case your Managed Handler cannot be reused for another request.
            // Usually this would be false in case you have some state information preserved per request.
            get { return false; }
        }

        public override async Task ProcessRequestAsync(HttpContext context)
        {
            var body = new StreamReader(context.Request.InputStream).ReadToEnd();
            var data = JsonConvert.DeserializeObject<dynamic>(body);
            string idToken = data.idToken;

            try
            {
                FirebaseToken decoded = await FirebaseAuth.DefaultInstance
                    .VerifyIdTokenAsync(idToken);
                
                string role = decoded.Claims.ContainsKey("role")
               ? decoded.Claims["role"].ToString()
               : "client";

                context.Session["uid"] = decoded.Uid;
                context.Session["email"] = decoded.Claims["email"].ToString();
                context.Session["role"] = role;

                context.Response.ContentType = "application/json";
                context.Response.Write(JsonConvert.SerializeObject(new { role }));
                context.Response.StatusCode = 200;
            }
            catch
            {
                context.Response.StatusCode = 401;
            }
        }


    }
}