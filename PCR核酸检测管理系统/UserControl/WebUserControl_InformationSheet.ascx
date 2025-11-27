<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WebUserControl_InformationSheet.ascx.cs" Inherits="UserControl_WebUserControl_InformationSheet" %>
<style>
    *{
        margin:0px;
        padding:0px;
    }
    table tr{
        height:36px;
        line-height:36px;
    }
    table .left{
        width:150px;
        padding-right:20px;
        text-align:right;
    }
    table .right{
        width:500px;
    }
</style>
<table>
    <caption>修改个人信息</caption>
    <tr>
        <td class="left">
            <asp:Label ID="Label1" runat="server" Text="姓名:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:TextBox ID="TextBox1" runat="server" Font-Size="Large" Height="26px"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="姓名不为空" ControlToValidate="TextBox1" Display="Dynamic" Font-Size="Small"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td class="left">
            <asp:Label ID="Label2" runat="server" Text="联系方式:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:TextBox ID="TextBox2" runat="server" Font-Size="Large" Height="26px" MaxLength="11"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="联系方式不为空" ControlToValidate="TextBox2" Display="Dynamic" Font-Size="Small"></asp:RequiredFieldValidator>
        </td>
    </tr>
    <tr>
        <td class="left">
            <asp:Label ID="Label3" runat="server" Text="性别:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:DropDownList ID="DropDownList1" runat="server" Font-Size="Large" Height="26px" Width="64px">
                <asp:ListItem Selected="True">保密</asp:ListItem>
                <asp:ListItem>男</asp:ListItem>
                <asp:ListItem>女</asp:ListItem>
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td class="left">
            <asp:Label ID="Label4" runat="server" Text="出生日期:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:DropDownList ID="DropDownList2" runat="server" Font-Size="Large" Height="26px"  Width="72px" AutoPostBack="True" OnInit="DropDownList2_Init" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged"></asp:DropDownList>&nbsp;年
            <asp:DropDownList ID="DropDownList3" runat="server" Font-Size="Large" Height="26px"  Width="48px" AutoPostBack="True" OnInit="DropDownList3_Init" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged"></asp:DropDownList>&nbsp;月
            <asp:DropDownList ID="DropDownList4" runat="server" Font-Size="Large" Height="26px"  Width="48px" AutoPostBack="True" OnInit="DropDownList4_Init" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged"></asp:DropDownList>&nbsp;日
        </td>
    </tr>
    <tr>
        <td class="left">
            <asp:Label ID="Label5" runat="server" Text="年龄:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:TextBox ID="TextBox3" runat="server" Font-Size="Large" Height="26px" Width="80px" MaxLength="3" Enabled="False"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td class="left">
            <asp:Label ID="Label6" runat="server" Text="家庭地址:" Font-Size="Large"></asp:Label>
        </td>
        <td class="right">
            <asp:TextBox ID="TextBox4" runat="server" Font-Size="Large" Width="300px" Height="72px" TextMode="MultiLine"></asp:TextBox>
        </td>
    </tr>
</table>
