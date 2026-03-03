<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/SiteMaster.Master" AutoEventWireup="true" CodeBehind="listar.aspx.cs" Inherits="WebApp_Firebase.listar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:GridView ID="gvProducts" runat="server"></asp:GridView>
    <asp:Label ID="lblMessage" runat="server"></asp:Label>
</asp:Content>
