<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/SiteMaster.Master" AutoEventWireup="true" CodeBehind="adicionar.aspx.cs" Inherits="WebApp_Firebase.adicionar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Adicionar Produto</h2>

        <asp:Label Text="Nome:" runat="server" /><br />
        <asp:TextBox ID="txtName" runat="server" /><br />

        <asp:Label Text="Preço:" runat="server" /><br />
        <asp:TextBox ID="txtPrice" runat="server" /><br />

        <asp:Label Text="Quantidade:" runat="server" /><br />
        <asp:TextBox ID="txtQuantity" runat="server" /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br />

        <asp:Button ID="btnAdd" runat="server" Text="Adicionar Produto" OnClick="btnAdd_Click" />
    
</asp:Content>
