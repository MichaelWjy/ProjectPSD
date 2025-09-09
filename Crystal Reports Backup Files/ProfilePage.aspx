<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Navbar.Master" AutoEventWireup="true" CodeBehind="ProfilePage.aspx.cs" Inherits="ProjectGroup1.Views.ProfilePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <h2>
            <asp:Label ID="WelcomeLabel" runat="server" Text="Welcome, "></asp:Label>
        </h2>
    </div>

    <div>
        <asp:Label ID="EmailLabel" runat="server" Text="Email: "></asp:Label>
        <br />
        <asp:Label ID="GenderLabel" runat="server" Text="Gender: "></asp:Label>
        <br />
        <asp:Label ID="RoleLabel" runat="server" Text="Role: "></asp:Label>
        <br />
        <asp:LinkButton ID="ChangePassLinkButton" runat="server" OnClick="ChangePassLinkButton_Click">Change My Password</asp:LinkButton>
    </div>

    <div>
        <asp:Label ID="OldLabel" runat="server" Text="Old Password: " Visible="false"></asp:Label>
        <asp:TextBox ID="OldTextBox" runat="server" Visible="false" TextMode="Password"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="NewLabel" runat="server" Text="New Password: " Visible="false"></asp:Label>
        <asp:TextBox ID="NewTextBox" runat="server" Visible="false" TextMode="Password"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="ConfirmLabel" runat="server" Text="Confirm Password: " Visible="false"></asp:Label>
        <asp:TextBox ID="ConfirmTextBox" runat="server" Visible="false" TextMode="Password"></asp:TextBox>
    </div>

    <div>
        <asp:Label ID="ErrorLabel" runat="server" Text="" ForeColor="Red"></asp:Label>
        <br />
        <asp:Button ID="ChangeButton" runat="server" Text="Change Password" OnClick="ChangeButton_Click" Visible="false" />
    </div>


</asp:Content>
