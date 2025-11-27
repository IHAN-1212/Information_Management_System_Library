<%@ Page Title="" Language="C#" MasterPageFile="Master/MasterPage2.master" AutoEventWireup="true" CodeFile="AdminInterface.aspx.cs" Inherits="AdminInterface" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" type="text/css" href="../CssStyle/AdminStyleSheet.css" />
    <script type="text/javascript" src="Scripts/ContHeight.js"></script>
</asp:Content>
<asp:Content ID="ContentAText" ContentPlaceHolderID="ContentPlaceHolderAText" runat="Server">
    泉州医院PCR检测管理系统——管理员界面
</asp:Content>
<asp:Content ID="ContentUser" ContentPlaceHolderID="ContentPlaceHolderUser" runat="Server">
    <asp:Label ID="Label1" runat="server" Text="非法用户" ForeColor="#DDFFFF"></asp:Label>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolderContent" runat="Server">
    <div id="Cont">
        <div class="cont">
            <div class="left">
                <asp:Panel ID="Panel2" runat="server" HorizontalAlign="Center" Width="280" Height="448">
                    <a class="Adiv" runat="Server" onserverclick="A1_ServerClick" causesvalidation="False">
                        <h2>同步用户健康码</h2>
                        <span>Synchronize Patient Health Code</span>
                    </a>
                    <a class="Adiv" runat="Server" onserverclick="A2_ServerClick" causesvalidation="False">
                        <h2>管理用户表</h2>
                        <span>Manage Patient Table</span>
                    </a>
                    <a class="Adiv" runat="Server" onserverclick="A3_ServerClick" causesvalidation="False">
                        <h2>管理职员表</h2>
                        <span>Management Staff Table</span>
                    </a>
                    <a class="Adiv" runat="Server" onserverclick="A4_ServerClick" causesvalidation="False">
                        <h2>管理管理员表</h2>
                        <span>Manage Administrator Table</span>
                    </a>
                </asp:Panel>
            </div>
            <div class="right">
                <center class="panelA">
                    <asp:Panel ID="PanelA1" runat="server" Visible="false">
                        <h2>同步用户健康码</h2>
                        <span>Synchronize Patient Health Code</span>
                        <asp:SqlDataSource ID="SqlDataSource4" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" ProviderName="System.Data.SqlClient" SelectCommand="SELECT ID_Number, ReceiptDate, Result FROM Report WHERE (ReceiptDate &gt;= CONVERT (varchar(10), DATEADD(day, - 28, GETDATE()), 120)) AND (Flag = 'true')"></asp:SqlDataSource>
                        <p align="right" style="padding-right: 100px;">
                            身份证号码:
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            更新状态为:<asp:DropDownList ID="DropDownList1" runat="server">
                                <asp:ListItem>绿码</asp:ListItem>
                                <asp:ListItem>橙码</asp:ListItem>
                                <asp:ListItem>红码</asp:ListItem>
                            </asp:DropDownList>
                        </p>
                        <p align="right" style="padding-right: 100px;">先选择-再更改</p>
                        <asp:GridView ID="GridView4" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataSourceID="SqlDataSource4" EnableModelValidation="True" ForeColor="#333333" GridLines="None" OnRowCommand="GridView4_RowCommand" PageSize="8" Width="800px">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" SortExpression="ID_Number">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ReceiptDate" HeaderText="报告日期" SortExpression="ReceiptDate">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Result" HeaderText="检测结果" SortExpression="Result">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="选择" ShowCancelButton="False" ShowSelectButton="True">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:CommandField>
                                <asp:ButtonField ButtonType="Button" CommandName="Cancel" HeaderText="取消" Text="取消">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:ButtonField>
                                <asp:ButtonField ButtonType="Button" CommandName="setUp" HeaderText="更改健康码" Text="更改健康码">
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
                <center class="panelA">
                    <asp:Panel ID="PanelA2" runat="server" Visible="false">
                        <h2>管理用户表</h2>
                        <span>Manage Patient Table</span>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" DeleteCommand="DELETE FROM [Patients] WHERE [ID_Number] = @ID_Number" InsertCommand="INSERT INTO [Patients] ([ID_Number], [Name], [Pwd], [Tel], [Money]) VALUES (@ID_Number, @Name, @Pwd, @Tel, @Money)" ProviderName="System.Data.SqlClient" SelectCommand="SELECT [ID_Number], [Name], [Pwd], [Tel], [Money] FROM [Patients]" UpdateCommand="UPDATE [Patients] SET [Name] = @Name, [Pwd] = @Pwd, [Tel] = @Tel, [Money] = @Money WHERE [ID_Number] = @ID_Number">
                            <DeleteParameters>
                                <asp:Parameter Name="ID_Number" Type="String" />
                            </DeleteParameters>
                            <InsertParameters>
                                <asp:Parameter Name="ID_Number" Type="String" />
                                <asp:Parameter Name="Name" Type="String" />
                                <asp:Parameter Name="Pwd" Type="String" />
                                <asp:Parameter Name="Tel" Type="String" />
                                <asp:Parameter Name="Money" Type="Decimal" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Name" Type="String" />
                                <asp:Parameter Name="Pwd" Type="String" />
                                <asp:Parameter Name="Tel" Type="String" />
                                <asp:Parameter Name="Money" Type="Decimal" />
                                <asp:Parameter Name="ID_Number" Type="String" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="ID_Number" DataSourceID="SqlDataSource1" EnableModelValidation="True" ForeColor="#333333" GridLines="None" PageSize="8" Width="800px" OnRowCommand="GridView1_RowCommand" HorizontalAlign="Center">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" ReadOnly="True" SortExpression="ID_Number">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Name" HeaderText="姓名" SortExpression="Name">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Tel" HeaderText="联系方式" SortExpression="Tel">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Money" HeaderText="余额" SortExpression="Money">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="编辑" ShowEditButton="True" ShowCancelButton="False">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                                </asp:CommandField>
                                <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="删除" ShowDeleteButton="True">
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
                                <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="False" CellPadding="4" DataKeyNames="ID_Number" DataSourceID="SqlDataSource1" DefaultMode="Insert" EnableModelValidation="True" ForeColor="#333333" GridLines="None" Height="50px" OnItemCommand="DetailsView1_ItemCommand" OnItemInserted="DetailsView1_ItemInserted" Width="500px">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <CommandRowStyle BackColor="#E2DED6" Font-Bold="True" />
                                    <EditRowStyle BackColor="#999999" />
                                    <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" />
                                    <Fields>
                                        <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" ReadOnly="True" SortExpression="ID_Number">
                                            <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Name" HeaderText="姓名" SortExpression="Name">
                                            <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                            <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Tel" HeaderText="联系方式" SortExpression="Tel">
                                            <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Money" HeaderText="余额" SortExpression="Money">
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
                    <asp:Panel ID="PanelA3" runat="server" Visible="false">
                        <h2>管理职员表</h2>
                        <span>Management Staff Table</span>
                        <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" DeleteCommand="DELETE FROM [Staff] WHERE [Staff_ID] = @Staff_ID AND [ID_Number] = @ID_Number" InsertCommand="INSERT INTO [Staff] ([Staff_ID], [ID_Number], [Name], [Pwd], [StaffType], [Tel]) VALUES (@Staff_ID, @ID_Number, @Name, @Pwd, @StaffType, @Tel)" ProviderName="System.Data.SqlClient" SelectCommand="SELECT [Staff_ID], [ID_Number], [Name], [Pwd], [StaffType], [Tel] FROM [Staff]" UpdateCommand="UPDATE [Staff] SET [Name] = @Name, [Pwd] = @Pwd, [StaffType] = @StaffType, [Tel] = @Tel WHERE [Staff_ID] = @Staff_ID AND [ID_Number] = @ID_Number">
                            <DeleteParameters>
                                <asp:Parameter Name="Staff_ID" Type="String" />
                                <asp:Parameter Name="ID_Number" Type="String" />
                            </DeleteParameters>
                            <InsertParameters>
                                <asp:Parameter Name="Staff_ID" Type="String" />
                                <asp:Parameter Name="ID_Number" Type="String" />
                                <asp:Parameter Name="Name" Type="String" />
                                <asp:Parameter Name="Pwd" Type="String" />
                                <asp:Parameter Name="StaffType" Type="String" />
                                <asp:Parameter Name="Tel" Type="String" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Name" Type="String" />
                                <asp:Parameter Name="Pwd" Type="String" />
                                <asp:Parameter Name="StaffType" Type="String" />
                                <asp:Parameter Name="Tel" Type="String" />
                                <asp:Parameter Name="Staff_ID" Type="String" />
                                <asp:Parameter Name="ID_Number" Type="String" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <p align="right" style="padding-right: 100px;">
                            <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">新建</asp:LinkButton></p>
                        <asp:GridView ID="GridView2" runat="server" AllowPaging="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Staff_ID,ID_Number" DataSourceID="SqlDataSource2" EnableModelValidation="True" ForeColor="#333333" GridLines="None" PageSize="8" Width="800px" AllowSorting="True" HorizontalAlign="Center" OnRowCommand="GridView2_RowCommand">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="Staff_ID" HeaderText="职员号" ReadOnly="True" SortExpression="Staff_ID">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" ReadOnly="True" SortExpression="ID_Number">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Name" HeaderText="姓名" SortExpression="Name">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="StaffType" HeaderText="职员类型" SortExpression="StaffType">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Tel" HeaderText="联系方式" SortExpression="Tel">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:CommandField ShowEditButton="True" ButtonType="Button" HeaderText="编辑" ShowCancelButton="False" />
                                <asp:CommandField ShowDeleteButton="True" ButtonType="Button" HeaderText="删除" />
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
                        <asp:DetailsView ID="DetailsView2" runat="server" Height="50px" Width="500px" AutoGenerateRows="False" CellPadding="4" DataKeyNames="Staff_ID,ID_Number" DataSourceID="SqlDataSource2" DefaultMode="Insert" EnableModelValidation="True" ForeColor="#333333" GridLines="None" OnItemCommand="DetailsView2_ItemCommand" OnItemInserted="DetailsView2_ItemInserted" Visible="False">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <CommandRowStyle BackColor="#E2DED6" Font-Bold="True" />
                            <EditRowStyle BackColor="#999999" />
                            <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" />
                            <Fields>
                                <asp:BoundField DataField="Staff_ID" HeaderText="职员号" ReadOnly="True" SortExpression="Staff_ID">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ID_Number" HeaderText="身份证号码" ReadOnly="True" SortExpression="ID_Number">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Name" HeaderText="姓名" SortExpression="Name">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="StaffType" HeaderText="职员类型" SortExpression="StaffType">
                                    <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Tel" HeaderText="联系方式" SortExpression="Tel">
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
                    </asp:Panel>
                </center>
                <center class="panelA">
                    <asp:Panel ID="PanelA4" runat="server" Visible="false">
                        <h2>管理管理员表</h2>
                        <span>Manage Administrator Table</span>
                        <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="Data Source=(local);Initial Catalog=PCR_MS;Integrated Security=True" DeleteCommand="DELETE FROM [Admins] WHERE [Admins_ID] = @Admins_ID AND [Staff_ID] = @Staff_ID" InsertCommand="INSERT INTO [Admins] ([Admins_ID], [Staff_ID], [Pwd]) VALUES (@Admins_ID, @Staff_ID, @Pwd)" ProviderName="System.Data.SqlClient" SelectCommand="SELECT * FROM [Admins]" UpdateCommand="UPDATE [Admins] SET [Pwd] = @Pwd WHERE [Admins_ID] = @Admins_ID AND [Staff_ID] = @Staff_ID">
                            <DeleteParameters>
                                <asp:Parameter Name="Admins_ID" Type="String" />
                                <asp:Parameter Name="Staff_ID" Type="String" />
                            </DeleteParameters>
                            <InsertParameters>
                                <asp:Parameter Name="Admins_ID" Type="String" />
                                <asp:Parameter Name="Staff_ID" Type="String" />
                                <asp:Parameter Name="Pwd" Type="String" />
                            </InsertParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Pwd" Type="String" />
                                <asp:Parameter Name="Admins_ID" Type="String" />
                                <asp:Parameter Name="Staff_ID" Type="String" />
                            </UpdateParameters>
                        </asp:SqlDataSource>
                        <asp:GridView ID="GridView3" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Admins_ID,Staff_ID" DataSourceID="SqlDataSource3" EnableModelValidation="True" ForeColor="#333333" GridLines="None" HorizontalAlign="Center" PageSize="8" Width="800px" OnRowCommand="GridView3_RowCommand">
                            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="Admins_ID" HeaderText="管理员账号" ReadOnly="True" SortExpression="Admins_ID">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Staff_ID" HeaderText="职员号" ReadOnly="True" SortExpression="Staff_ID">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                </asp:BoundField>
                                <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="编辑" ShowCancelButton="False" ShowEditButton="True">
                                <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" Width="64px" />
                                </asp:CommandField>
                                <asp:CommandField ButtonType="Button" CausesValidation="False" HeaderText="删除" ShowCancelButton="False" ShowDeleteButton="True">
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
                                <asp:DetailsView ID="DetailsView3" runat="server" AutoGenerateRows="False" CellPadding="4" DataKeyNames="Admins_ID,Staff_ID" DataSourceID="SqlDataSource3" DefaultMode="Insert" EnableModelValidation="True" ForeColor="#333333" GridLines="None" Height="50px" OnItemCommand="DetailsView3_ItemCommand" OnItemInserted="DetailsView3_ItemInserted" Width="500px">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                                    <CommandRowStyle BackColor="#E2DED6" Font-Bold="True" />
                                    <EditRowStyle BackColor="#999999" />
                                    <FieldHeaderStyle BackColor="#E9ECF1" Font-Bold="True" />
                                    <Fields>
                                        <asp:BoundField DataField="Admins_ID" HeaderText="管理员账号" ReadOnly="True" SortExpression="Admins_ID">
                                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Staff_ID" HeaderText="职员号" ReadOnly="True" SortExpression="Staff_ID">
                                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Pwd" HeaderText="密码" SortExpression="Pwd">
                                        <ItemStyle Height="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:CommandField ButtonType="Button" CausesValidation="False" ShowInsertButton="True">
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
            </div>
        </div>
    </div>
</asp:Content>

