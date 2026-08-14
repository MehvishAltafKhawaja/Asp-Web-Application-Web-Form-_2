<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="ImageUpload.aspx.cs" Inherits="AdvanceProject.ImageUpload" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 54%;
    }
    .auto-style2 {
            width: 228px;
        }
        .auto-style3 {
            width: 228px;
            height: 70px;
        }
        .auto-style4 {
            height: 70px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
    <tr>
        <td class="auto-style2">Upload Image</td>
        <td>
            <asp:FileUpload ID="FileUpload1" runat="server" style="margin-left: 0px" Width="113px" />
        </td>
    </tr>
    <tr>
        <td class="auto-style2">&nbsp;</td>
        <td>
            <br />
            <asp:Button ID="SaveButton" runat="server" Text="Save" OnClick="SaveButton_Click" Width="76px" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Label ID="Label1" runat="server" BackColor="#CCCCCC" Text="Label" Visible="False"></asp:Label>
        </td>
    </tr>
    <tr>
        <td class="auto-style2">&nbsp;</td>
        <td>&nbsp;</td>
    </tr>
    <tr>
        <td class="auto-style3">&nbsp;</td>
        <td class="auto-style4">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" ShowHeader="False">
              <Columns>
                 
              </Columns>
            </asp:GridView>
        </td>
    </tr>
</table>
</asp:Content>
