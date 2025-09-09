<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="RegisterPage.aspx.cs" Inherits="ProjectGroup1.Views.RegisterPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h1>Register Page</h1>
    </div>

    <%--Email--%>
    <div>
        <asp:Label ID="EmailLabel" runat="server" Text="Email: "></asp:Label>
        <asp:TextBox ID="EmailTextBox" runat="server"></asp:TextBox>
    </div>

    <%--Username--%>
    <div>
        <asp:Label ID="UsernameLabel" runat="server" Text="Username: "></asp:Label>
        <asp:TextBox ID="UsernameTextBox" runat="server"></asp:TextBox>
    </div>

    <%--password--%>
    <div>
        <asp:Label ID="PasswordLabel" runat="server" Text="Password: "></asp:Label>
        <asp:TextBox ID="PasswordTextBox" runat="server" TextMode="Password"></asp:TextBox>
    </div>

    <%--confirm--%>
    <div>
        <asp:Label ID="ConfirmLabel" runat="server" Text="Confirm Password: "></asp:Label>
        <asp:TextBox ID="ConfirmTextBox" runat="server" TextMode="Password"></asp:TextBox>
    </div>

    <%--Gender--%>
    <div>
        <asp:Label ID="GenderLabel" runat="server" Text="Gender: "></asp:Label>
        <asp:RadioButton ID="MaleRadioButton" GroupName="gender" runat="server" Text="Male" />
        <asp:RadioButton ID="FemaleRadioButton" GroupName="gender" runat="server" Text="Female" />

    </div>

    <%--DOB--%>
    <div>
        <asp:Label ID="DOBLabel" runat="server" Text="Date of Birth: "></asp:Label>
        <br />
        <asp:Calendar ID="DOBCalendar" runat="server"></asp:Calendar>
    </div>

    <%--error--%>
    <div>
        <asp:Label ID="ErrorLabel" runat="server" Text=""></asp:Label>
    </div>

    <%--Regist button--%>
    <div>
        <asp:Button ID="RegisterButton" runat="server" Text="Register" OnClick="RegisterButton_Click" />
    </div>

</asp:Content>
