using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class StaffInterface : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["LoginStaff"] == null) Response.Redirect("~/Index.aspx");
        Label1.Text = Request.Cookies["LoginStaff"].Value;
    }

    SqlConnection cn = null;
    SqlCommand cmd = null;
    SqlDataReader dr = null;

    protected void A1_ServerClick(object sender, EventArgs e)
    {
        PanelA1.Visible = true;
        PanelA2.Visible = false;
        PanelA3.Visible = false;
        PanelA4.Visible = false;
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select * from  Staff where Staff_ID='{0}'", Label1.Text.Trim());
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Name = dr.GetString(2);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_TEL = dr.GetString(5);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Address = dr.GetString(9);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Sex = dr.GetString(8) == "男" ? "1" : (dr.GetString(8) == "女" ? "2" : "0");
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Birth_set(Convert.ToInt32(dr.GetDateTime(6).Year), Convert.ToInt32(dr.GetDateTime(6).Month), Convert.ToInt32(dr.GetDateTime(6).Day));
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Age = dr.GetInt32(7).ToString();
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

    protected void A2_ServerClick(object sender, EventArgs e)
    {
        PanelA1.Visible = false;
        PanelA2.Visible = true;
        PanelA3.Visible = false;
        PanelA4.Visible = false;

    }

    protected void A3_ServerClick(object sender, EventArgs e)
    {
        PanelA1.Visible = false;
        PanelA2.Visible = false;
        PanelA3.Visible = true;
        PanelA4.Visible = false;
    }

    protected void A4_ServerClick(object sender, EventArgs e)
    {
        PanelA1.Visible = false;
        PanelA2.Visible = false;
        PanelA3.Visible = false;
        PanelA4.Visible = true;
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("update Staff set Name='{0}',Tel='{1}',Sex='{2}',Birth='{3}',Age='{4}',Address='{5}' where Staff_ID='{6}'",
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Name,
                WebUserControl_InformationSheet.Ctrl_InformationSheet_TEL,
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Sex,
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Birth,
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Age,
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Address,
                Label1.Text);
            cmd = new SqlCommand(cmdText, cn);
            if (cmd.ExecuteNonQuery() > 0)
            {
                Response.Write("<script Language=JavaScript>alert('修改个人信息成功！');</script>");
            }
            else
            {
                Response.Write("<script Language=JavaScript>alert('修改个人信息失败！');</script>");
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        WebUserControl_InformationSheet.Ctrl_InformationSheet_Name = "";
        WebUserControl_InformationSheet.Ctrl_InformationSheet_TEL = "";
        WebUserControl_InformationSheet.Ctrl_InformationSheet_Address = "";
        WebUserControl_InformationSheet.Ctrl_InformationSheet_Sex = "0";
        WebUserControl_InformationSheet.Ctrl_InformationSheet_Birth_set();
        WebUserControl_InformationSheet.Ctrl_InformationSheet_Age_set();
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView1.SelectedIndex = -1;
        }
        else if (e.CommandName == "Insert")
        {
            GridView1.DataSourceID = "";
            GridView1.DataBind();
        }
    }

    protected void DetailsView1_ItemCommand(object sender, DetailsViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView1.DataSourceID = "SqlDataSource1";
            GridView1.DataBind();
        }
    }

    protected void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        GridView1.DataSourceID = "SqlDataSource1";
        GridView1.DataBind();
    }

    protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView2.SelectedIndex = -1;
        }
    }

    protected void GridView3_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView3.SelectedIndex = -1;
        }
    }
}