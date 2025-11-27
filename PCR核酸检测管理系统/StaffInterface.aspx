<%@ Page Title="" Language="C#" MasterPageFile="Master/MasterPage2.master" AutoEventWireup="true" CodeFile="StaffInterface.aspx.cs" Inherits="StaffInterface" %>

<%@ Register Src="~/UserControl/WebUserControl_InformationSheet.ascx" TagPrefix="uc1" TagName="WebUserControl_InformationSheet" %>


<asp:Content ID="ContentHead" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" href="../CssStyle/StaffStyleSheet.css" />
    <script type="text/javascript" src="Scripts/ContHeight.js"></script>
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" Runat="Server">
    泉州医院PCR检测管理系统——员工界面
</asp:Content>
<asp:Content ID="ContentUser" ContentPlaceHolderID="ContentPlaceHolderUser" runat="Server">
    <asp:Label ID="Label1" runat="server" Text="非法用户" ForeColor="#DDFFFF"></asp:Label>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" Runat="Server">
    <div id="Cont">
        <div class="left">
            <asp:Panel ID="Panel1" runat="server" HorizontalAlign="Center" Width="280" Height="448">
                <a class="Adiv" runat="Server" onserverclick="A1_ServerClick" causesvalidation="False">
                    <h2>修改个人信息</h2>
                    <span>Modify Personal Information</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A2_ServerClick" causesvalidation="False">
                    <h2>核酸检测取样登记</h2>
                    <span>Nucleic Acid Detection Sampling Registration</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A3_ServerClick" causesvalidation="False">
                    <h2>核酸检测结果登记</h2>
                    <span>Registration of Nucleic Acid Test Results</span>
                </a>
                <a class="Adiv" runat="Server" onserverclick="A4_ServerClick" causesvalidation="False">
                    <h2>查询用户预约表</h2>
                    <span>Example Query The Patient Reservation Table</span>
                </a>
            </asp:Panel>
        </div>
        <div class="right">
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
                            <asp:Button ID="Button1" runat="server" Text="修改" Font-Size="20px" Height="40px" Width="120px" OnClick="Button1_Click"/>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button2" runat="server" Text="重置" Font-Size="20px" Height="40px" Width="120px" CausesValidation="False" OnClick="Button2_Click"/>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            </center>
            <center class="panelA">
            <asp:Panel ID="PanelA2" runat="server" Visible="False">
                <h2>核酸检测取样登记</h2>
                <span>Nucleic Acid Detection Sampling Registration</span>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" DeleteCommand="DELETE FROM [Sample] WHERE [SampleNo] = @SampleNo" InsertCommand="  INSERT INTO [Sample] ([SampleNo], [ID_Number], [SamplingDate], [Ordering]) VALUES (@SampleNo, @ID_Number, CONVERT(varchar(100), GETDATE(), 20), @Ordering)
  INSERT INTO [Report] ([SpecimenNo], [SampleNo],[ID_Number], [Flag]) VALUES (CONVERT(varchar(8), GETDATE(), 112) + @SampleNo,@SampleNo,@ID_Number, 'false')" ProviderName="System.Data.SqlClient" SelectCommand="SELECT * FROM [Sample]" UpdateCommand="UPDATE [Sample] SET [ID_Number] = @ID_Number, [SamplingDate] = @SamplingDate, [Ordering] = @Ordering WHERE [SampleNo] = @SampleNo">
                    <DeleteParameters>
                        <asp:Parameter Name="SampleNo" Type="String" />
                    </DeleteParameters>
                    <InsertParameters>
                        <asp:Parameter Name="SampleNo" Type="String" />
                        <asp:Parameter Name="ID_Number" Type="String" />
                        <asp:Parameter Name="SamplingDate" Type="DateTime" />
                        <asp:Parameter Name="Ordering" Type="String" />
                    </InsertParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="ID_Number" Type="String" />
                        <asp:Parameter Name="SamplingDate" Type="DateTime" />
                        <asp:Parameter Name="Ordering" Type="String" />
                        <asp:Parameter Name="SampleNo" Type="String" />
                    </UpdateParameters>
                </asp:SqlDataSource>
                <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="SampleNo" DataSourceID="SqlDataSource1" EnableModelValidation="True" ForeColor="#333333" GridLines="None" OnRowCommand="GridView1_RowCommand">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="SampleNo" HeaderText="样本号" ReadOnly="True" SortExpression="SampleNo">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="96px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" SortExpression="ID_Number">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="160px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SamplingDate" HeaderText="采样时间" SortExpression="SamplingDate">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="180px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Ordering" HeaderText="申请医生" SortExpression="Ordering">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="120px" />
                        </asp:BoundField>
                        <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="选择" ShowCancelButton="False" ShowSelectButton="True">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:CommandField>
                        <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="编辑" ShowCancelButton="False" ShowEditButton="True">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:CommandField>
                        <asp:ButtonField ButtonType="Button" CommandName="Cancel" HeaderText="取消" Text="取消">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:ButtonField>
                        <asp:ButtonField ButtonType="Button" CommandName="Insert" HeaderText="新建" Text="新建">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:ButtonField>
                    </Columns>
                    <EditRowStyle BackColor="#999999" />
                    <EmptyDataTemplate>
                        <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" CellPadding="4" DataKeyNames="SampleNo" DataSourceID="SqlDataSource1" DefaultMode="Insert" EnableModelValidation="True" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" OnItemCommand="DetailsView1_ItemCommand" OnItemInserted="DetailsView1_ItemInserted" Width="500px">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <CommandRowStyle BackColor="#E2DED6" Font-Bold="True" />
                            <EditRowStyle BackColor="#999999" />
                            <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" />
                            <Fields>
                                <asp:BoundField DataField="SampleNo" HeaderText="样本号" ReadOnly="True" SortExpression="SampleNo">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" SortExpression="ID_Number">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Ordering" HeaderText="申请医生" SortExpression="Ordering">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:CommandField ButtonType="Button" ShowInsertButton="True">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:CommandField>
                            </Fields>
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                        </asp:DetailsView>
                    </EmptyDataTemplate>
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                </asp:GridView>
            </asp:Panel>
            </center>
            <center class="panelA">
            <asp:Panel ID="PanelA3" runat="server" Visible="False">
                <h2>核酸检测结果登记</h2>
                <span>Registration of Nucleic Acid Test Results</span>
                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" DeleteCommand="DELETE FROM [Report] WHERE [SpecimenNo] = @SpecimenNo" InsertCommand="INSERT INTO [Report] ([SpecimenNo], [SampleNo], [ID_Number], [ReceiptDate], [Instrument], [Tesing], [Result], [Reviewer], [Flag]) VALUES (@SpecimenNo, @SampleNo, @ID_Number, @ReceiptDate, @Instrument, @Tesing, @Result, @Reviewer, @Flag)" ProviderName="System.Data.SqlClient" SelectCommand="SELECT SpecimenNo, SampleNo, ID_Number, ReceiptDate, Instrument, Tesing, Result, Reviewer,Flag FROM Report WHERE (Flag = 'false')" UpdateCommand="UPDATE [Report] SET [SampleNo] = @SampleNo, [ID_Number] = @ID_Number, [ReceiptDate] = CONVERT(varchar(100), GETDATE(), 20), [Instrument] = @Instrument, [Tesing] = @Tesing, [Result] = @Result, [Reviewer] = @Reviewer, [Flag] = 'true'  WHERE [SpecimenNo] = @SpecimenNo">
                    <DeleteParameters>
                        <asp:Parameter Name="SpecimenNo" Type="String" />
                    </DeleteParameters>
                    <InsertParameters>
                        <asp:Parameter Name="SpecimenNo" Type="String" />
                        <asp:Parameter Name="SampleNo" Type="String" />
                        <asp:Parameter Name="ID_Number" Type="String" />
                        <asp:Parameter Name="ReceiptDate" Type="DateTime" />
                        <asp:Parameter Name="Instrument" Type="String" />
                        <asp:Parameter Name="Tesing" Type="String" />
                        <asp:Parameter Name="Result" Type="String" />
                        <asp:Parameter Name="Reviewer" Type="String" />
                        <asp:Parameter Name="Flag" Type="String" />
                    </InsertParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="SampleNo" Type="String" />
                        <asp:Parameter Name="ID_Number" Type="String" />
                        <asp:Parameter Name="ReceiptDate" Type="DateTime" />
                        <asp:Parameter Name="Instrument" Type="String" />
                        <asp:Parameter Name="Tesing" Type="String" />
                        <asp:Parameter Name="Result" Type="String" />
                        <asp:Parameter Name="Reviewer" Type="String" />
                        <asp:Parameter Name="Flag" Type="String" />
                        <asp:Parameter Name="SpecimenNo" Type="String" />
                    </UpdateParameters>
                </asp:SqlDataSource>
                <asp:GridView ID="GridView2" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="SpecimenNo" DataSourceID="SqlDataSource2" EnableModelValidation="True" ForeColor="#333333" GridLines="None" OnRowCommand="GridView2_RowCommand">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="SpecimenNo" HeaderText="条形码号" ReadOnly="True" SortExpression="SpecimenNo">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="SampleNo" HeaderText="样本号" SortExpression="SampleNo">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" SortExpression="ID_Number">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="160px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Instrument" HeaderText="检测设备" SortExpression="Instrument">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="80px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Tesing" HeaderText="检测者" SortExpression="Tesing">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Result" HeaderText="检测结果" SortExpression="Result">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Reviewer" HeaderText="核对者" SortExpression="Reviewer">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="120px" />
                        </asp:BoundField>
                        <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="选择" ShowSelectButton="True">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:CommandField>
                        <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="编辑" ShowCancelButton="False" ShowEditButton="True">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:CommandField>
                        <asp:ButtonField ButtonType="Button" CommandName="Cancel" HeaderText="取消" Text="取消">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                        </asp:ButtonField>
                    </Columns>
                    <EditRowStyle BackColor="#999999" />
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                </asp:GridView>
            </asp:Panel>
            </center>
            <center class="panelA">
            <asp:Panel ID="PanelA4" runat="server" Visible="False">
                <h2>查询用户预约表</h2>
                <span>Example Query The Patient Reservation Table</span>
                <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" ProviderName="System.Data.SqlClient" SelectCommand="SELECT * FROM [Reservation]"></asp:SqlDataSource>
                <asp:GridView ID="GridView3" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Appointment" DataSourceID="SqlDataSource3" EnableModelValidation="True" ForeColor="#333333" GridLines="None" OnRowCommand="GridView3_RowCommand" PageSize="8" Width="800px">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                    <Columns>
                        <asp:BoundField DataField="Appointment" HeaderText="预约时间" ReadOnly="True" SortExpression="Appointment">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" SortExpression="ID_Number">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:BoundField>
                        <asp:CommandField ButtonType="Button" HeaderText="选择" ShowCancelButton="False" ShowSelectButton="True">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:CommandField>
                        <asp:ButtonField ButtonType="Button" CommandName="Cancel" HeaderText="取消" Text="取消">
                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:ButtonField>
                    </Columns>
                    <EditRowStyle BackColor="#999999" />
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                </asp:GridView>
            </asp:Panel>
            </center>
        </div> 
    </div>
</asp:Content>


