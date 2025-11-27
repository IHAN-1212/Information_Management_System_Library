using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Forget : System.Web.UI.Page
{
    SqlConnection cn = null;
    SqlCommand cmd = null;

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Login.aspx?entrance=Patient");
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            string cmdText = "";
            cmdText = string.Format("select Count(*) from Patients where ID_Number='{0}' and Name='{1}' and Tel='{2}'", TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox3.Text.Trim());
            cmd = new SqlCommand(cmdText, cn);
            cn.Open();
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
            {
                Response.Write("<script Language=JavaScript>alert('验证成功');</script>");
                Panel1.Visible = false;
                Panel2.Visible = true;
            }
            else
            {
                Response.Write("<script Language=JavaScript>alert('验证失败');</script>");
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
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            string cmdText = "";
            cmdText = string.Format("update Patients set Pwd='{0}' where ID_Number='{1}'", TextBox5.Text.Trim(), TextBox1.Text.Trim());
            cmd = new SqlCommand(cmdText, cn);
            cn.Open();
            if (Convert.ToInt32(cmd.ExecuteNonQuery()) > 0)
            {
                Response.Write("<script Language=JavaScript>alert('密码修改成功!');</script>");
                Response.Redirect("~/Login.aspx?entrance=Patient");
            }
            else
            {
                Response.Write("<script Language=JavaScript>alert('密码修改失败!');</script>");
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