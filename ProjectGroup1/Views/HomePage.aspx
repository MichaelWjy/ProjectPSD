<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="ProjectGroup1.Views.HomePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <br />
        <asp:Label ID="WelcomeLabel" runat="server" Text="Welcome Back, " Visible="false"></asp:Label>
    </div>

    <div>
        <asp:Label ID="InfoLabel" runat="server" Text=""></asp:Label>
    </div>

    <div>
        <asp:GridView ID="JewelGridView" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="JewelID" HeaderText="Jewel ID" SortExpression="JewelID" />
                <asp:BoundField DataField="JewelName" HeaderText="Jewel Name" SortExpression="JewelName" />
                <asp:BoundField DataField="JewelPrice" HeaderText="Jewel Price" SortExpression="JewelPrice" />

                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:LinkButton ID="DetailsLinkButton" runat="server" OnCommand="DetailsLinkButton_Command" CommandArgument='<%# Eval("JewelID") %>'>
                        See Details
                        </asp:LinkButton>

                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </div>


</asp:Content>
