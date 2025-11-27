using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;

public partial class UserControl_WebUserControl_TestReport : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    SqlConnection cn = null;
    SqlCommand cmd = null;
    SqlDataReader dr = null;
    public void Ctrl_TestResport_Refresh(string ID_Number)
    {
        ReportID_Number.Text = ID_Number;
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select * from Patients where ID_Number = '{0}'", ID_Number);
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ReportName.Text = dr.GetString(1);
                ReportSex.Text = dr.GetString(7);
                ReportAge.Text = dr.GetInt32(6).ToString();
            }
            if (cn.State == ConnectionState.Open) cn.Close();
            cn.Open();
            cmdText = string.Format("select top(1) * from Report where ID_Number = '{0}' and Flag = 'true' order by ReceiptDate desc", ID_Number);
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ReportSample.Text = dr.GetString(1);
                ReportSpcimen.Text = dr.GetString(0);
                ReportResult.Text = dr.GetString(6);
                ReportReference.Text = dr.GetString(6);
                ReportRange.Text = (dr.GetString(6) == "阴性" ? "<500copied/ml" : ">500copied/ml");
                ReportInstrument.Text = dr.GetString(4);
                Reportreceipt.Text = dr.GetDateTime(3).ToString();
                ReportTesing.Text = dr.GetString(5);
                ReportReviewer.Text = dr.GetString(7);
            }
            if (cn.State == ConnectionState.Open) cn.Close();
            cn.Open();
            cmdText = string.Format("select * from Sample where SampleNo = '{0}'", ReportSample.Text);
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Reportsampling.Text = dr.GetDateTime(2).ToString();
                ReportOrdering.Text = dr.GetString(3);
            }
        }
        catch (Exception ex)
        {
            Response.Write(string.Format("<script Language=JavaScript>alert('{0}');</script>", ex.Message));
        }
        finally
        {
            if (cn.State == ConnectionState.Open) cn.Close();
        }
    }

}