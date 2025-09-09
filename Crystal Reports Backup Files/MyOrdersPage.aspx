<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="MyOrdersPage.aspx.cs" Inherits="ProjectGroup1.Views.MyOrdersPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>My Orders</h2>
    </div>

    <div>
        <asp:Label ID="InfoLabel" runat="server" Text="There is no transaction yet..." Visible="false"></asp:Label>
    </div>

    <div>
        <asp:GridView ID="TransactionGridView" runat="server" AutoGenerateColumns="False" OnRowDataBound="TransactionGridView_RowDataBound">
            <Columns>
                <asp:BoundField DataField="TransactionID" HeaderText="Transaction ID" SortExpression="TransactionID" />
                <asp:BoundField DataField="TransactionDate" HeaderText="Date" SortExpression="TransactionDate" />
                <asp:BoundField DataField="PaymentMethod" HeaderText="Payment" SortExpression="PaymentMethod" />
                <asp:BoundField DataField="TransactionStatus" HeaderText="Status" SortExpression="TransactionStatus" />


                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="ViewDetailButton" runat="server" Text="View Details" OnCommand="ViewDetailButton_Command" CommandArgument='<%# Eval("TransactionID")%>'/>
                        <asp:Button ID="ConfirmButton" runat="server" Text="Confirm Package" Visible="false" OnCommand="ConfirmButton_Command" CommandArgument='<%# Eval("TransactionID") %>'/>
                        <asp:Button ID="RejectButton" runat="server" Text="Reject Package" Visible="false" OnCommand="RejectButton_Command" CommandArgument='<%# Eval("TransactionID") %>'/>
                    </ItemTemplate>
                </asp:TemplateField>


            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
