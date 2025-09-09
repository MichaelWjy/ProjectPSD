<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="TransactionDetailPage.aspx.cs" Inherits="ProjectGroup1.Views.TransactionDetailPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>Transaction Detail</h2>
    </div>

    <div>
        <asp:Label ID="IDLabel" runat="server" Text="Transaction ID: "></asp:Label>
        <br />
        <asp:Label ID="JewelLabel" runat="server" Text="Jewel ID: "></asp:Label>
        <br />
        <asp:Label ID="QuantityLabel" runat="server" Text="Quantity: "></asp:Label>
        <br />
    </div>

</asp:Content>
