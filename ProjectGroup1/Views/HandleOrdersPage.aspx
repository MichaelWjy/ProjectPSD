<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="HandleOrdersPage.aspx.cs" Inherits="ProjectGroup1.Views.HandleOrdersPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>Handle Orders</h2>
    </div>

    <div>
        <asp:Label ID="InfoLabel" runat="server" Text="There is no data..." Visible="false"></asp:Label>
    </div>

    <div>
        <asp:GridView ID="TransactionGridView" runat="server" AutoGenerateColumns="False" OnRowDataBound="TransactionGridView_RowDataBound">
            <Columns>
                <asp:BoundField DataField="TransactionID" HeaderText="Transaction ID" SortExpression="TransactionID" />
                <asp:BoundField DataField="UserID" HeaderText="User ID" SortExpression="UserID" />
                <asp:BoundField DataField="TransactionStatus" HeaderText="Status" SortExpression="TransactionStatus" />

                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Label ID="WaitingLabel" runat="server" Text=""></asp:Label>
                        <asp:Button ID="ShipPackageButton" runat="server" Text="Ship Package" Visible="false" OnCommand="ShipPackageButton_Command" CommandArgument='<%# Eval("TransactionID")%>' />
                        <asp:Button ID="ConfirmPaymentButton" runat="server" Text="Confirm Payment" Visible="false" OnCommand="ConfirmPaymentButton_Command" CommandArgument='<%# Eval("TransactionID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </div>


</asp:Content>
