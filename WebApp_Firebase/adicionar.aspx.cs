using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using WebApp_Firebase;


namespace WebApp_Firebase
{
    public partial class adicionar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["role"] == null || Session["role"].ToString() != "admin")
                Response.Redirect("login.aspx");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(AddProductAsync));
        }
        private async Task AddProductAsync()
        {
            string name = txtName.Text.Trim();
            string priceText = txtPrice.Text.Trim();
            string quantityText = txtQuantity.Text.Trim();

            // Validação básica
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceText) || string.IsNullOrEmpty(quantityText))
            {
                lblMessage.Text = "Preenche todos os campos.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!double.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out double price) || price < 0)
            {
                lblMessage.Text = "Preço inválido.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!int.TryParse(quantityText, out int quantity) || quantity < 0)
            {
                lblMessage.Text = "Quantidade inválida.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                var db = Global.FirestoreDb;

                await db.Collection("products").AddAsync(new
                {
                    name = name,
                    price = price,
                    quantity = quantity,
                    createdAt = Timestamp.GetCurrentTimestamp(),
                    createdBy = Session["uid"].ToString()
                });

                // Limpar campos após sucesso
                txtName.Text = string.Empty;
                txtPrice.Text = string.Empty;
                txtQuantity.Text = string.Empty;

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Produto adicionado com sucesso!";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Erro ao adicionar produto: " + ex.Message;
            }
        }
    }
}