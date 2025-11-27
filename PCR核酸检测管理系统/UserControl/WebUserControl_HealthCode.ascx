<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WebUserControl_HealthCode.ascx.cs" Inherits="UserControl_WebUserControl_HealthCode" %>
<style>
    *{
        margin:0px;
        padding:0px;
    }
    .code{
        padding:10px;
        border-radius:17px;
    }
    #Code{
        text-align:center;
    }

</style>
<div id="Code">
    <asp:Label ID="Label1" runat="server" Text="身份证号:" Font-Size="Large"></asp:Label>
    <asp:Label ID="ID_Number" runat="server" Font-Size="Large"></asp:Label><br />
    <!--AJAX-->
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Timer ID="Timer1" runat="server" Interval="1000" OnTick="Timer1_Tick"></asp:Timer>
            <asp:Label ID="RefreshTime" runat="server" Text="yyyy-mm-dd hh:mm:ss" Font-Size="Large"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Label ID="State" runat="server" Text="绿码" Font-Size="Larger"></asp:Label>
    <br />
    <asp:Image ID="Image1" runat="server" Height="200px" ImageAlign="AbsMiddle" ImageUrl="~/HealthCode/GreenCode.aspx" Width="200px" BorderColor="#F4CF74" BorderStyle="solid" BorderWidth="8px" CssClass="code"/><br />
    </div>  

