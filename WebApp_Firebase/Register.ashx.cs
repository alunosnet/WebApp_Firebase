using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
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
    /// Summary description for Register
    /// </summary>
    public class Register : HttpTaskAsyncHandler, IRequiresSessionState
    {

        public override async Task ProcessRequestAsync(HttpContext context)
        {
            var body = new StreamReader(context.Request.InputStream).ReadToEnd();
            var data = JsonConvert.DeserializeObject<dynamic>(body);

            string idToken = data.idToken;
            string name = data.name;
            string codigo = data.codigo;

            try
            {
                // Verificar o token
                FirebaseToken decoded = await FirebaseAuth.DefaultInstance
                    .VerifyIdTokenAsync(idToken);

                string uid = decoded.Uid;
                string email = decoded.Claims["email"].ToString();
                string role = "";
                // Definir role de cliente por defeito
                if (codigo != "12345")
                {
                    role = "cliente";
                }
                else
                {
                    role = "admin";
                }
                    await FirebaseAuth.DefaultInstance.SetCustomUserClaimsAsync(uid,
                        new Dictionary<string, object> { { "role", role} });

                

                // Guardar perfil no Firestore
                var db = Global.FirestoreDb;
                await db.Collection("users").Document(uid).SetAsync(new
                {
                    name = name,
                    email = email,
                    role = role,
                    createdAt = Timestamp.GetCurrentTimestamp()
                });

                // Criar sessão
                context.Session["uid"] = uid;
                context.Session["email"] = email;
                context.Session["name"] = name;
                context.Session["role"] = role;

                context.Response.ContentType = "application/json";
                context.Response.Write(JsonConvert.SerializeObject(new { success = true }));
                context.Response.StatusCode = 200;
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.Write(JsonConvert.SerializeObject(new { error = ex.Message }));
                context.Response.StatusCode = 500;
            }
        }

        public override bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}