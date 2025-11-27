<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WebUserControl_TestReport.ascx.cs" Inherits="UserControl_WebUserControl_TestReport" %>
<table style="width: auto; margin: 0 auto;">
    <caption>
        <p style="font-size: 22px; font-weight: 600;">泉州医院PCR核酸检验报告单</p>
        <p style="font-size: 18px;">COVID-19 PCR Test Report from Quanzhou hospital</p>
    </caption>
    <tr>
        <td>姓名(Name):<asp:Label ID="ReportName" runat="server" Text=""></asp:Label></td>
        <td>性别(Sex):<asp:Label ID="ReportSex" runat="server" Text=""></asp:Label></td>
        <td>证件号(ID No.):<asp:Label ID="ReportID_Number" runat="server" Text=""></asp:Label></td>
    </tr>
    <tr>
        <td>年龄(Age):<asp:Label ID="ReportAge" runat="server" Text=""></asp:Label></td>
        <td>科室(Department):核酸检测点</td>
        <td>标本种类(Spcimen Type):咽拭子</td>
    </tr>
    <tr>
        <td>样本号(Sample No.):<asp:Label ID="ReportSample" runat="server" Text=""></asp:Label></td>
        <td>条形码号(Spcimen No.):<asp:Label ID="ReportSpcimen" runat="server" Text=""></asp:Label></td>
        <td></td>
    </tr>
    <tr>
        <td colspan="3" style="border-top: 1px solid #000;">
            <ul style="margin: 0px; padding: 0px; list-style: none;">
                <li style="width: 5%; margin: 0px; padding: 0px; float: left;">No</li>
                <li style="width: 30%; margin: 0px; padding: 0px; float: left;">项目名称(Item Name)</li>
                <li style="width: 15%; margin: 0px; padding: 0px; float: left;">结果(Result)</li>
                <li style="width: 20%; margin: 0px; padding: 0px; float: left;">检测下限</li>
                <li style="width: 20%; margin: 0px; padding: 0px; float: left;">参考范围(Reference)</li>
            </ul>
        </td>
    </tr>
    <tr>
        <td colspan="3" style="border-top: 1px solid #000; border-bottom: 1px solid #000;">
            <ul style="margin: 0px; padding: 0px; list-style: none; padding-bottom: 150px;">
                <li style="width: 5%; margin: 0px; padding: 0px; float: left;">1</li>
                <li style="width: 30%; margin: 0px; padding: 0px; float: left;">新冠病毒2019nCov核酸检测</li>
                <li style="width: 15%; margin: 0px; padding: 0px; float: left;">
                    <asp:Label ID="ReportResult" runat="server" Text=""></asp:Label>
                </li>
                <li style="width: 20%; margin: 0px; padding: 0px; float: left;">
                    <asp:Label ID="ReportRange" runat="server" Text=""></asp:Label>
                    
                </li>
                <li style="width: 20%; margin: 0px; padding: 0px; float: left;">
                    <asp:Label ID="ReportReference" runat="server" Text=""></asp:Label></li>
            </ul>
        </td>
    </tr>
    <tr>
        <td colspan="3">
            检验仪器(Instrument):<asp:Label ID="ReportInstrument" runat="server" Text=""></asp:Label>&nbsp;&nbsp;
            检测方法(Method):荧光RT-PCR(检测靶点:ORFlab、N基因)
        </td>
    </tr>
    <tr>
        <td colspan="3">
            采样日期(Date of sampling):<asp:Label ID="Reportsampling" runat="server" Text=""></asp:Label>
            &nbsp;&nbsp;
            接收时间(Date of receipt):<asp:Label ID="Reportreceipt" runat="server" Text=""></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="3">
            申请医生(Ordering physician):<asp:Label ID="ReportOrdering" runat="server" Text=""></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="3">
            检验者(Tesing technician):<asp:Label ID="ReportTesing" runat="server" Text=""></asp:Label>&nbsp;&nbsp;
            核对者(Reviewer):<asp:Label ID="ReportReviewer" runat="server" Text=""></asp:Label>
        </td>
    </tr>
    <tr>
        <td colspan="3">本结果只对此份样本负责</td>
    </tr>
</table>
