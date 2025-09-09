<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="AddJewelPage.aspx.cs" Inherits="ProjectGroup1.Views.AddJewelPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>Add Jewel</h2>
    </div>


    <%--Jewel name--%>
    <div>
        <asp:Label ID="Label1" runat="server" Text="Jewel Name: "></asp:Label>
        <asp:TextBox ID="JewelNameTextBox" runat="server"></asp:TextBox>
    </div>

    <%--category--%>
    <div>
        <asp:Label ID="Label2" runat="server" Text="Category: "></asp:Label>
        <asp:DropDownList ID="CategoryDDL" runat="server"></asp:DropDownList>
    </div>

    <%--brand--%>
    <div>
        <asp:Label ID="Label3" runat="server" Text="Brand: "></asp:Label>
        <asp:DropDownList ID="BrandDDL" runat="server"></asp:DropDownList>
    </div>

    <%--Price--%>
    <div>
        <asp:Label ID="Label4" runat="server" Text="Price: $"></asp:Label>
        <asp:TextBox ID="PriceTextBox" runat="server" TextMode="Number"></asp:TextBox>
    </div>

    <%--Year--%>
    <div>
        <asp:Label ID="Label5" runat="server" Text="Release Year: "></asp:Label>
        <asp:TextBox ID="YearTextBox" runat="server" TextMode="Number"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="Label6" runat="server" Text=""></asp:Label>
        <br />
        <asp:Label ID="Errorlbl" runat="server" Text="" ForeColor="Red"></asp:Label>
        <br />
        <asp:Button ID="AddJewelButton" runat="server" Text="Add Jewel" OnClick="AddJewelButton_Click" />
        <asp:Button ID="CancelButton" runat="server" Text="Cancel" OnClick="CancelButton_Click" />
    </div>

</asp:Content>
