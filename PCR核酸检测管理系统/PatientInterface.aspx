<%@ Page Title="" Language="C#" MasterPageFile="Master/MasterPage2.master" AutoEventWireup="true" CodeFile="PatientInterface.aspx.cs" Inherits="PatientInterface" %>

<%@ Register Src="~/UserControl/WebUserControl_InformationSheet.ascx" TagPrefix="uc1" TagName="WebUserControl_InformationSheet" %>
<%@ Register Src="~/UserControl/WebUserControl_HealthCode.ascx" TagPrefix="uc1" TagName="WebUserControl_HealthCode" %>
<%@ Register Src="~/UserControl/WebUserControl_TestReport.ascx" TagPrefix="uc1" TagName="WebUserControl_TestReport" %>




<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" type="text/css" href="../CssStyle/PatientStyleSheet.css" />
    <link rel="stylesheet" type="text/css" href="../CssStyle/StyleSheetIndex.css" />
    <script type="text/javascript" src="Scripts/index.js"></script>
    <script type="text/javascript" src="Scripts/Patient.js"></script>
    <script type="text/javascript" src="Scripts/ContHeight.js"></script>
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" runat="Server">
    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/PatientInterface.aspx" Font-Size="Larger" ForeColor="White">泉州医院PCR检测管理系统——公众界面</asp:HyperLink>
</asp:Content>
<asp:Content ID="ContentUser" ContentPlaceHolderID="ContentPlaceHolderUser" runat="Server">
    <asp:Label ID="Label1" runat="server" Text="非法用户" ForeColor="#DDFFFF"></asp:Label>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" runat="Server">
    <div id="Cont">
        <div class="left">
            <asp:Panel ID="Panel1" runat="server" HorizontalAlign="Center" Width="280" Height="448">
                <a class="Adiv" runat="Server" onserverclick="A1_ServerClick" causesvalidation="False">
                    <h2>修改个人信息</h2>
                    <span>Modify Personal Information</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A2_ServerClick" causesvalidation="False">
                    <h2>同步健康码状态</h2>
                    <span>Sync Health Code Status</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A3_ServerClick" causesvalidation="False">
                    <h2>预约核酸检测</h2>
                    <span>Scheduled COVID-19 PCR Test</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A4_ServerClick" causesvalidation="False">
                    <h2>查询检测报告/打印检测报告</h2>
                    <span>Query Test Report / Print Test Report</span>
                </a>
            </asp:Panel>
        </div>
        <div class="right">
            <asp:Panel ID="PanelCont" runat="server" ScrollBars="Auto" Height="600px" Width="1120px">
                <div id="homepage_content_left">
                    <div id="content_one">
                        <div id="content_one_menu">
                            <table>
                                <tr>
                                    <td class="content_one_title">焦点&nbsp;<em>Focus</em></td>
                                </tr>
                                <tr>
                                    <td class="blue">未来的医院 是科学与人文的共同体</td>
                                </tr>
                                <tr>
                                    <td>学习贯彻党的十九届六中全会精神</td>
                                </tr>
                                <tr>
                                    <td>人大副委员长率队来泉开展执法检查</td>
                                </tr>
                                <tr>
                                    <td>共建全国文明城市 拥抱文明健康生</td>
                                </tr>
                            </table>
                        </div>
                        <div id="content_one_screen">
                            <div class="one_pic">
                                <asp:Image ID="Image5" runat="server" ImageUrl="~/Image/nav (4).jpg" Width="640px" Height="380px" ImageAlign="AbsMiddle" />
                            </div>
                            <div class="one_pic_hide">
                                <asp:Image ID="Image6" runat="server" ImageUrl="~/Image/nav (3).jpg" Width="640px" Height="380px" ImageAlign="AbsMiddle"  />
                            </div>
                            <div class="one_pic_hide">
                                <asp:Image ID="Image7" runat="server" ImageUrl="~/Image/nav (2).jpg" Width="640px" Height="380px" ImageAlign="AbsMiddle"  />
                            </div>
                            <div class="one_pic_hide">
                                <asp:Image ID="Image8" runat="server" ImageUrl="~/Image/nav (1).jpg" Width="640px" Height="380px" ImageAlign="AbsMiddle"  />
                            </div>
                        </div>
                    </div>
                    <div id="content_three">
                        <div id="content_three_menu">
                            <table>
                                <tr>
                                    <td class="content_three_title">公益 &nbsp;<em>Public Benefit</em></td>
                                </tr>
                            </table>
                        </div>
                        <div id="content_three_screen">
                            <div id="content_three_screen_center">
                                <div class="cfsbo_div">
                                    <div class="cfsbo_div_text">
                                        <h2>&gt;无偿献血&lt;</h2>
                                        <div>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Image/投稿.png" />
                                            <asp:LinkButton ID="LinkButton3" runat="server">了解</asp:LinkButton>
                                        </div>
                                    </div>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Image/a (1).jpg" Width="300px" Height="160px" ImageAlign="Middle" />

                                </div>
                                <div class="cfsbo_div">
                                    <div class="cfsbo_div_text">
                                        <h2>&gt;公益捐赠&lt;</h2>
                                        <div>
                                            <asp:Image ID="Image2" runat="server" ImageUrl="~/Image/投稿.png" />
                                            <asp:LinkButton ID="LinkButton4" runat="server">了解</asp:LinkButton>
                                        </div>
                                    </div>
                                    <asp:Image ID="Image4" runat="server" ImageUrl="~/Image/a (2).jpg" Width="300px" Height="160px" ImageAlign="Middle" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <center class="panelA">
                <asp:Panel ID="PanelA1" runat="server" Visible="False">
                    <table>
                        <tr>
                            <td>
                                <uc1:WebUserControl_InformationSheet runat="server" ID="WebUserControl_InformationSheet" />
                            </td>
                        </tr>
                        <tr style="height: 36px; line-height: 36px;">
                            <td style="text-align: center;">
                                <asp:Button ID="Button1" runat="server" Text="修改" Font-Size="20px" Height="40px" Width="120px" OnClick="Button1_Click" />
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button2" runat="server" Text="重置" Font-Size="20px" Height="40px" Width="120px" CausesValidation="False" OnClick="Button2_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </center>
            <center class="panelA">
                <asp:Panel ID="PanelA2" runat="server" Visible="False">
                    <div style="text-align: right; padding-right: 10%; padding-top: 10px">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" CausesValidation="False">更改健康码状态</asp:LinkButton>
                    </div>
                    <table id="Table1" runat="server" visible="False" class="UpdateCode">
                        <tr>
                            <td>状态情况:
                            <asp:DropDownList ID="DropDownList1" runat="server" Font-Size="Large">
                                <asp:ListItem>绿码</asp:ListItem>
                                <asp:ListItem>橙码</asp:ListItem>
                                <asp:ListItem>红码</asp:ListItem>
                            </asp:DropDownList>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="LinkButton2" runat="server" Font-Size="Large" ForeColor="Black" Font-Underline="False" BorderStyle="Solid" BorderWidth="1px" CausesValidation="False" OnClick="LinkButton2_Click">&nbsp;&nbsp;更改状态&nbsp;&nbsp;</asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td>请您根据闽政通的福建八闽健康码进行更改，伪造或谎报影响疫情防控者后果自负。</td>
                        </tr>
                    </table>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <uc1:WebUserControl_HealthCode runat="server" ID="WebUserControl_HealthCode" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </center>
            <center class="panelA">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="PanelA3" runat="server" Visible="False">
                            <table>
                                <caption>核酸检测预约登记表</caption>
                                <tr>
                                    <td style="width: 96px;">预约时间:</td>
                                    <td style="width: 120px; text-align: right; padding-right: 10px;">
                                        <asp:Label ID="Label2" runat="server" Text="YYYY-MM-DD"></asp:Label></td>
                                    <td style="width: 300px; text-align: left;">
                                        <asp:Label ID="Label3" runat="server" Text="HH:MM"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>预约时间:</td>
                                    <td style="width: 120px; text-align: right; padding-right: 10px;">
                                        <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                                            <asp:ListItem>今天</asp:ListItem>
                                            <asp:ListItem>明天</asp:ListItem>
                                            <asp:ListItem>后天</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td style="width: 300px; text-align: left;">
                                        <asp:DropDownList ID="DropDownList3" runat="server" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged" AutoPostBack="True">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>09</asp:ListItem>
                                            <asp:ListItem>10</asp:ListItem>
                                            <asp:ListItem>11</asp:ListItem>
                                            <asp:ListItem>14</asp:ListItem>
                                            <asp:ListItem>15</asp:ListItem>
                                            <asp:ListItem>16</asp:ListItem>
                                            <asp:ListItem>17</asp:ListItem>
                                        </asp:DropDownList>
                                        &nbsp;:&nbsp;
                                <asp:DropDownList ID="DropDownList4" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                    <td colspan="2">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="请填写预约时间" ControlToValidate="DropDownList3" Display="Dynamic" Font-Size="Small"></asp:RequiredFieldValidator>
                                        <asp:Label ID="Label4" runat="server" Text="" ForeColor="#CC0000" Font-Size="Small"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                    <td colspan="2">
                                        <asp:Button ID="Button3" runat="server" Text="检验预约时间" OnClick="Button3_Click" />
                                        <asp:Button ID="Button4" runat="server" Text="进行预约" OnClick="Button4_Click" />
                                    </td>
                                </tr>
                            </table>
                            <table runat="server" id="view" visible="false">
                                <caption>预约列表</caption>
                                <tr>
                                    <td valign="top">
                                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" ProviderName="System.Data.SqlClient" SelectCommand="SELECT [Appointment] FROM [Reservation] WHERE CONVERT(date, Appointment) = CONVERT(date,@DateString)">
                                            <SelectParameters>
                                                <asp:CookieParameter CookieName="DateString" DbType="Date" DefaultValue="2021-12-01" Name="DateString" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Appointment" DataSourceID="SqlDataSource1" EnableModelValidation="True" ForeColor="#333333" GridLines="None" PageSize="8">
                                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                            <Columns>
                                                <asp:BoundField DataField="Appointment" HeaderText="今天所有已预约时段" ReadOnly="True" SortExpression="Appointment">
                                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="300px" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#999999" />
                                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                        </asp:GridView>
                                    </td>
                                    <td valign="top">
                                        <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" ProviderName="System.Data.SqlClient" SelectCommand="SELECT * FROM [Reservation] WHERE ID_Number=@ID_Number">
                                            <SelectParameters>
                                                <asp:CookieParameter CookieName="LoginUser" Name="ID_Number" />
                                            </SelectParameters>
                                        </asp:SqlDataSource>
                                        <asp:GridView ID="GridView2" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Appointment" DataSourceID="SqlDataSource2" EnableModelValidation="True" ForeColor="#333333" GridLines="None">
                                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                            <Columns>
                                                <asp:BoundField DataField="ID_Number" HeaderText="我的预约表" SortExpression="ID_Number">
                                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="120px" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Appointment" HeaderText="预约时间" ReadOnly="True" SortExpression="Appointment">
                                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="280px" />
                                                </asp:BoundField>
                                            </Columns>
                                            <EditRowStyle BackColor="#999999" />
                                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                                            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </center>
            <center class="panelA">
                <asp:Panel ID="PanelA4" runat="server" Visible="False">
                    <!--startprint-->
                    <uc1:WebUserControl_TestReport runat="server" ID="WebUserControl_TestReport" />
                    <!--endprint-->
                    <div id="divBtnPrint" style="text-align: right; padding-right: 10%;">
                        <input id="BtnPrint" type="button" value="打 印…" onclick="doPrint();" />
                    </div>
                </asp:Panel>
            </center>
        </div>

    </div>
</asp:Content>


