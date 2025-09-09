<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="DetailPage.aspx.cs" Inherits="ProjectGroup1.Views.DetailPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h1>Jewel Details</h1>
        <br />

        <asp:GridView ID="DetailGridView" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="JewelName" HeaderText="Jewel Name" SortExpression="JewelName" />
                <asp:BoundField DataField="MsCategory.CategoryName" HeaderText="Jewel Category Name" SortExpression="MsCategory.CategoryName" />
                <asp:BoundField DataField="MsBrand.BrandName" HeaderText="Jewel Brand Name" SortExpression="MsBrand.BrandName" />
                <asp:BoundField DataField="MsBrand.BrandCountry" HeaderText="Country of Origin" SortExpression="MsBrand.BrandCountry" />
                <asp:BoundField DataField="MsBrand.BrandClass" HeaderText="Class" SortExpression="MsBrand.BrandClass" />
                <asp:BoundField DataField="JewelPrice" HeaderText="Price" SortExpression="JewelPrice" />
                <asp:BoundField DataField="JewelReleaseYear" HeaderText="ReleaseYear" SortExpression="JewelReleaseYear" />

            </Columns>
        </asp:GridView>
    </div>

    <div>
        <br />
        <br />
        <asp:Label ID="InfoLabel" runat="server" Text=""></asp:Label>
        <br />

        <asp:Button ID="CartButton" runat="server" Text="Add To Cart" OnClick="CartButton_Click" />
        <asp:Button ID="EditButton" runat="server" Text="Edit" OnClick="EditButton_Click" />
        <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnClick="DeleteButton_Click" />
    </div>

</asp:Content>
