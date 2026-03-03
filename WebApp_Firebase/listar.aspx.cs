using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApp_Firebase
{
    public partial class listar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadProductsAsync));
            }
        }
        private async Task LoadProductsAsync()
        {
            try
            {
                var db = Global.FirestoreDb;
                QuerySnapshot snapshot = await db.Collection("products").GetSnapshotAsync();

                var products = snapshot.Documents.Select(d => new ProductViewModel
                {
                    Name = d.GetValue<string>("name"),
                    Price = d.GetValue<double>("price"),
                    Quantity = d.GetValue<int>("quantity")
                }).ToList();

                gvProducts.DataSource = products;
                gvProducts.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Erro ao carregar produtos: " + ex.Message;
            }
        }
    }
}