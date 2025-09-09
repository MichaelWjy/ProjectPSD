<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="CartPage.aspx.cs" Inherits="ProjectGroup1.Views.CartPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>My Cart</h2>
    </div>

    <div>
        <asp:Label ID="InfoLabel" runat="server" Text="There is no item yet..." Visible="false"></asp:Label>
    </div>

    <div>
        <asp:GridView ID="CartGridView" runat="server" AutoGenerateColumns="False" OnRowDataBound="CartGridView_RowDataBound">
            <Columns>
                <asp:BoundField DataField="JewelID" HeaderText="Id" SortExpression="JewelID" />
                <asp:BoundField DataField="MsJewel.JewelName" HeaderText="Name" SortExpression="MsJewel.JewelName" />
                <asp:BoundField DataField="MsJewel.JewelPrice" HeaderText="Price" SortExpression="MsJewel.JewelPrice" />
                <asp:BoundField DataField="MsJewel.MsBrand.BrandName" HeaderText="Brand" SortExpression="MsJewel.MsBrand.BrandName" />

                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <asp:TextBox ID="QuantityTextBox" runat="server" TextMode="Number" Text=""></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Subtotal">
                    <ItemTemplate>
                        <asp:Label ID="SubtotalLabel" runat="server" Text=""></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="UpdateButton" runat="server" Text="Update" OnCommand="UpdateButton_Command" CommandArgument='<%# Eval("JewelID")%>' />
                        <asp:Button ID="DeleteButton" runat="server" Text="Delete" OnCommand="DeleteButton_Command" CommandArgument='<%# Eval("JewelID")%>' />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </div>

    <div>
        <asp:Label ID="ErrorLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
        <br />
        <br />
    </div>

    <div>
        <asp:Label ID="TotalLabel" runat="server" Text=""></asp:Label>
    </div>

    <div>
        <asp:DropDownList ID="PaymentDDL" runat="server"></asp:DropDownList>
    </div>

    <div>
        <asp:Button ID="CheckoutButton" runat="server" Text="Proceed To Checkout" OnClick="CheckoutButton_Click"/>
        <asp:Button ID="ClearButton" runat="server" Text="Clear Cart" OnClick="ClearButton_Click"/>
    </div>


</asp:Content>
