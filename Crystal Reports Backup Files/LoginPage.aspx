<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="ProjectGroup1.Views.LoginPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h1>Login Page</h1>
    </div>

    <%--Email--%>
    <div>
        <asp:Label ID="EmailLabel" runat="server" Text="Email: "></asp:Label>
        <asp:TextBox ID="EmailTextBox" runat="server"></asp:TextBox>
    </div>

    <%--PASSWORD--%>
    <div>
        <asp:Label ID="PasswordLabel" runat="server" Text="Password: "></asp:Label>
        <asp:TextBox ID="PasswordTextBox" runat="server" TextMode="Password"></asp:TextBox>
    </div>

    <%--Remember Me--%>
    <div>
        <asp:CheckBox ID="RememberMeCheckBox" runat="server" />
        <asp:Label ID="RememberMeLabel" runat="server" Text="Remember Me"></asp:Label>
    </div>

    <%--Error label--%>
    <div>
        <asp:Label ID="ErrorLabel" runat="server" Text=""></asp:Label>
    </div>

    <%--Login button--%>
    <div>
        <asp:Button ID="LoginButton" runat="server" Text="Login" OnClick="LoginButton_Click" />
    </div>

    <div>
        <asp:Label ID="Label1" runat="server" Text="Dont have account?"></asp:Label>
        <asp:LinkButton ID="RegisterLinkButton" runat="server" OnClick="RegisterLinkButton_Click">Register here</asp:LinkButton>
    </div>

</asp:Content>
