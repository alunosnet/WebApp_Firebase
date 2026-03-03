using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace WebApp_Firebase
{
    public class Global : System.Web.HttpApplication
    {
        public static FirestoreDb FirestoreDb { get; private set; }

        protected void Application_Start(object sender, EventArgs e)
        {
            // Initialize FirebaseAdmin (used for Auth token verification)
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(
                    Server.MapPath("~/App_Data/serviceAccount.json"))
            });

            // Initialize Firestore
            FirestoreDb = new FirestoreDbBuilder
            {
                ProjectId = "webapp-b6795",
                Credential = GoogleCredential.FromFile(
                    Server.MapPath("~/App_Data/serviceAccount.json"))
            }.Build();
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}