using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Rigister : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    SqlConnection cn = null;
    SqlCommand cmd = null;

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = "";
            cmdText = string.Format("insert into Patients(ID_Number,Name,Tel,Pwd,Sex,Birth,Age,Address) values('{0}','{1}','{2}','{3}','保密','2021-1-1','0','中华人民共和国')", TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox3.Text.Trim(), TextBox4.Text.Trim());
            cmd = new SqlCommand(cmdText, cn);
            int result = Convert.ToInt32(cmd.ExecuteNonQuery());
            if (result > 0)
            {
                cmdText = string.Format("insert into HealthCode(ID_Number,State,RefreshTime) values('{0}','未更新','{1}')", TextBox1.Text.Trim(), DateTime.Now);
                cmd = new SqlCommand(cmdText, cn);
                int result2 = Convert.ToInt32(cmd.ExecuteNonQuery());
                if (result2 > 0)
                {
                    Response.Write("<script Language=JavaScript>alert('注册成功!');</script>");
                    Response.Redirect("~/Login.aspx?entrance=Patient");
                }
                else
                {
                    Response.Write("<script Language=JavaScript>alert('账号注册成功!但健康码接口出错,请联系医院管理员进行处理!');</script>");
                    Response.Redirect("~/Login.aspx?entrance=Patient");
                }
            }
            else
            {
                Response.Write("<script Language=JavaScript>alert('注册失败');</script>");
            }

        }
        catch (Exception ex)
        {
            Response.Write("<script Language=JavaScript>alert('"+ ex.Message + "');</script>");
        }
        finally
        {
            if (cn.State == ConnectionState.Open) cn.Close();
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox4.Text = "";
        TextBox5.Text = "";
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Login.aspx?entrance=Patient");
    }
}