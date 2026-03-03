<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/SiteMaster.Master" AutoEventWireup="true" CodeBehind="registo.aspx.cs" Inherits="WebApp_Firebase.registo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:TextBox ID="txtName" runat="server" placeholder="Nome" />
    <asp:TextBox ID="txtEmail" runat="server" />
    <asp:TextBox ID="txtCodigo" runat="server" placeholder="código de registo" />
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
    <button onclick="register(); return false;">Register</button>

    <script>
        async function register() {
            const name = document.getElementById('<%= txtName.ClientID %>').value;
            const email = document.getElementById('<%= txtEmail.ClientID %>').value;
            const codigo = document.getElementById('<%= txtCodigo.ClientID %>').value;
            const password = document.getElementById('<%= txtPassword.ClientID %>').value;

            try {
                const userCredential = await firebase.auth()
                    .createUserWithEmailAndPassword(email, password);
                const idToken = await userCredential.user.getIdToken();

                const response = await fetch('/Register.ashx', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ idToken, name, codigo })
                });

                const data = await response.json();

                if (response.ok) {
                    window.location.href = '/cliente.aspx';
                } else {
                    alert('Erro ao registar.');
                }

            } catch (err) {
                alert(err.message);
            }
        }
    </script>
</asp:Content>
