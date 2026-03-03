<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/SiteMaster.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApp_Firebase.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:TextBox ID="txtEmail" runat="server" />
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
    <button onclick="login(); return false;">Login</button>

    <script>
        async function login() {
            const email = document.getElementById('<%= txtEmail.ClientID %>').value;
            const password = document.getElementById('<%= txtPassword.ClientID %>').value;

            try {
                const userCredential = await firebase.auth()
                    .signInWithEmailAndPassword(email, password);
                const idToken = await userCredential.user.getIdToken();

                // Send token to server
                const response = await fetch('/VerifyToken.ashx', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ idToken })
                });
                console.log(response);
                const data = await response.json();
                if (response.ok) {
                    if (data.role === 'admin') {
                        window.location.href = 'Admin.aspx';
                    } else {
                        window.location.href = 'Cliente.aspx';
                    }
                } else {
                    alert('Erro ao autenticar. Tenta novamente.');
                }
            } catch (err) {
                alert(err.message);
            }
        }
    </script>
</asp:Content>
