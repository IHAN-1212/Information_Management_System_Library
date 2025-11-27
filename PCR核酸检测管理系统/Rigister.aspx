<%@ Page Title="" Language="C#" MasterPageFile="~/Master/MasterPage.master" AutoEventWireup="true" CodeFile="Rigister.aspx.cs" Inherits="Rigister" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" href="CssStyle/RigisterStyleSheet.css" />
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" Runat="Server">
    泉州医院PCR检测管理系统
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" Runat="Server">
    <div id="Cont">
        <div class="LoginBlock">
            <table id="table">
                <caption>用户注册界面</caption>
                <tr><td colspan="2" style="text-align:right;"><asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" OnClick="LinkButton1_Click">返回登录界面</asp:LinkButton></td></tr>
                <tr>
                    <td class="left">身份证号:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox1" runat="server" Height="24px" Wrap="False" Width="200px" Font-Size="16px" MaxLength="18"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="用户名不为空" ControlToValidate="TextBox1" Font-Size="14px"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="left">姓名:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox2" runat="server" Height="24px" Wrap="False" Width="200px" Font-Size="16px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="姓名不为空" ControlToValidate="TextBox2" Font-Size="14px"></asp:RequiredFieldValidator>                        
                    </td>
                </tr>
                <tr>
                    <td class="left">手机号码:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox3" runat="server" Height="24px" Wrap="False" Width="200px" Font-Size="16px" MaxLength="11"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="手机号码不为空" ControlToValidate="TextBox3" Font-Size="14px"></asp:RequiredFieldValidator>                        
                    </td>
                </tr>
                <tr>
                    <td class="left">密码:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox4" runat="server" Height="24px" Wrap="False" Width="200px" Font-Size="16px" MaxLength="18" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="密码不为空" ControlToValidate="TextBox4" Font-Size="14px"></asp:RequiredFieldValidator>                        
                    </td>
                </tr>
                <tr>
                    <td class="left">确认密码:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox5" runat="server" Height="24px" Wrap="False" Width="200px" Font-Size="16px" MaxLength="18" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="确认密码不为空" ControlToValidate="TextBox5" Font-Size="14px"></asp:RequiredFieldValidator>                        
                    </td>
                </tr>
                <tr>
                    <td class="left"></td>
                    <td class="right">
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="TextBox4" ControlToValidate="TextBox5" Display="Dynamic" ErrorMessage="密码与确认密码不一致"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td class="left"></td>
                    <td class="right">
                        <asp:Button ID="Button1" runat="server" Text="注册" Font-Size="18px" Height="32px" Width="72px" OnClick="Button1_Click"/>
                        <asp:Button ID="Button2" runat="server" Text="清空" Font-Size="18px" Height="32px" Width="72px" CausesValidation="False" OnClick="Button2_Click"/>
                    </td>
                </tr>
                
            </table>
        </div>
    </div>
</asp:Content>

