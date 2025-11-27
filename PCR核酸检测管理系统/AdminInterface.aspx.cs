using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class AdminInterface : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["LoginAdmin"] == null) Response.Redirect("~/Index.aspx");
        Label1.Text = Request.Cookies["LoginAdmin"].Value;
    }

    protected void A1_ServerClick(object sender, EventArgs e)
    {
        PanelA1.Visible = true;
        PanelA2.Visible = false;
        PanelA3.Visible = false;
        PanelA4.Visible = false;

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

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        GridView2.Visible = false;
        DetailsView2.Visible = true;
        LinkButton1.Visible = false;
    }

    protected void DetailsView2_ItemCommand(object sender, DetailsViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView2.Visible = true;
            DetailsView2.Visible = false;
            LinkButton1.Visible = true;
            GridView2.DataSourceID = "SqlDataSource2";
            GridView2.DataBind();
        }
    }

    protected void DetailsView2_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        GridView2.Visible = true;
        DetailsView2.Visible = false;
        LinkButton1.Visible = true;
        GridView2.DataSourceID = "SqlDataSource2";
        GridView2.DataBind();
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
        else if (e.CommandName == "Insert")
        {
            GridView3.DataSourceID = "";
            GridView3.DataBind();
        }
    }

    protected void DetailsView3_ItemCommand(object sender, DetailsViewCommandEventArgs e)
    {
        if (e.CommandName == "Cancel")
        {
            GridView3.DataSourceID = "SqlDataSource3";
            GridView3.DataBind();
        }
    }

    protected void DetailsView3_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        GridView3.DataSourceID = "SqlDataSource3";
        GridView3.DataBind();
    }

    SqlConnection cn = null;
    SqlCommand cmd = null;

    protected void GridView4_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName == "Cancel")
        {
            GridView4.SelectedIndex = -1;
        }
        else if (e.CommandName == "setUp")
        {
            TextBox1.Text = GridView4.SelectedRow.Cells[0].Text;
            try
            {
                cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
                cn.Open();
                string cmdText = string.Format("update HealthCode set State='{0}',RefreshTime='{1}' where ID_Number='{2}'", DropDownList1.SelectedValue, DateTime.Now.ToString(), TextBox1.Text);
                cmd = new SqlCommand(cmdText, cn);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Response.Write("<script Language=JavaScript>alert('修改健康码状态成功！');</script>");
                }
                else
                {
                    Response.Write("<script Language=JavaScript>alert('修改健康码状态失败！');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write(string.Format("<script Language=JavaScript>alert('{0}');</script>", ex.Message));
            }
            finally
            {
                //if (cn.State == ConnectionState.Open) cn.Close();
            }
            GridView4.DataSourceID = "SqlDataSource4";
            GridView4.DataBind();
        }
    }
}