<%@ Page Title="" Language="C#" MasterPageFile="Master/MasterPage.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" type="text/css" href="CssStyle/LoginStyleSheet.css" />
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" runat="Server">
    泉州医院PCR检测管理系统
    <asp:Label ID="Label3" runat="server" Text="单击返回引导页" Font-Size="XX-Small"></asp:Label>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" runat="Server">
    <div id="Cont">
        <div class="LoginBlock">
            <table id="table">
                <tr>
                    <td class="left">用户类型:</td>
                    <td class="right">
                        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td class="left">用户名:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox1" runat="server" Height="30px" Wrap="False" Width="260px" Font-Size="18px" MaxLength="18" placeholder="身份证号码/员工编号"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="用户名不为空" ControlToValidate="TextBox1" Font-Size="14px"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="left">密码:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox2" runat="server" Height="30px" Wrap="False" Width="260px" Font-Size="18px" MaxLength="18" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="密码不为空" ControlToValidate="TextBox2" Font-Size="14px"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="left">验证码:</td>
                    <td class="right">
                        <asp:TextBox ID="TextBox3" runat="server" Height="30px" Wrap="False" Width="100px" Font-Size="18px" MaxLength="4"></asp:TextBox>
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/ValidateNum.aspx" Width="80px" Height="30px" ImageAlign="AbsMiddle" CausesValidation="False" ToolTip="点击更换验证码" OnClick="ImageButton1_Click" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="验证码不为空" ControlToValidate="TextBox3" Font-Size="14px"></asp:RequiredFieldValidator>
                        <asp:Label ID="Label2" runat="server" Font-Size="14px" ForeColor="#CC0000"></asp:Label>
                    </td>
                </tr>
                <tr class="atr">
                    <td class="left"></td>
                    <td class="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" CausesValidation="False" Visible="false">还没有账号?前往注册</asp:LinkButton></td>
                                <td>
                                    <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click" CausesValidation="False" Visible="false">忘记密码</asp:LinkButton></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td class="left"></td>
                    <td class="right">
                        <asp:Button ID="Button1" runat="server" Text="登录" Font-Size="20px" Height="40px" Width="120px" OnClick="Button1_Click" />
                        <asp:Button ID="Button2" runat="server" Text="清空" Font-Size="20px" Height="40px" Width="120px" CausesValidation="False" OnClick="Button2_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>