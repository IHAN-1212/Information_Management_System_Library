<%@ Page Title="" Language="C#" MasterPageFile="Master/MasterPage.master" AutoEventWireup="true" CodeFile="Index.aspx.cs" Inherits="Index" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" href="CssStyle/IndexStyleSheet.css" />
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" Runat="Server">
    泉州医院PCR检测管理系统
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" Runat="Server">
    
    <div id="Cont">
        
        <div class="Entrance">
            <div style="width:1200px;margin:0 auto;">
                <a class="Adiv" style="margin-left:40px;" href="Login.aspx?entrance=Patient">
                    <asp:Image ID="Image1" runat="server" CssClass="AdivLeft" ImageAlign="AbsMiddle" Width="68" Height="48" ImageUrl="~/Image/PublicIO.png" />
                    <div class="AdivRight">
                        <h2>公众入口</h2>
                        <span>PATIENT ENTRANCE</span>
                    </div>
                </a>
                <a class="Adiv" style="margin: 0 34px;" href="Login.aspx?entrance=Staff">
                    <asp:Image ID="Image2" runat="server" CssClass="AdivLeft" ImageAlign="AbsMiddle" Width="68" Height="48" ImageUrl="~/Image/StaffIO.png" />
                    <div class="AdivRight">
                        <h2>员工入口</h2>
                        <span>STAFF ENTRANCE</span>
                    </div>
                </a>
                <a class="Adiv Adiv3" href="Login.aspx?entrance=Admin">
                    <asp:Image ID="Image3" runat="server" CssClass="AdivLeft" ImageAlign="AbsMiddle" Width="68" Height="48" ImageUrl="~/Image/AdminIO.png" />
                    <div class="AdivRight">
                        <h2>管理员入口</h2>
                        <span>ADMIN ENTRANCE</span>
                    </div>
                </a>
            </div>
        </div>
    </div>
</asp:Content>


