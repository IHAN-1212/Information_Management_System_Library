using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class UserControl_WebUserControl_HealthCode : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Ctrl_HealthCode_ID_Number(ID_Number.Text);
    }

    SqlConnection cn = null;
    SqlCommand cmd = null;
    SqlDataReader dr = null;
    protected void GetHealthCode(string ID)
    {
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select * from HealthCode where ID_Number = '{0}'",ID);
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                State.Text = dr.GetString(1);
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

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        RefreshTime.Text = DateTime.Now.ToString();
    }

    public void Ctrl_HealthCode_ID_Number(string ID)
    {
        ID_Number.Text = ID;
        GetHealthCode(ID);
        State.ForeColor = State.Text == "红码" ? System.Drawing.Color.Red : (State.Text == "橙码" ? System.Drawing.Color.Orange : System.Drawing.Color.FromArgb(74, 193, 113));
        Image1.ImageUrl = State.Text == "红码" ? "~/HealthCode/RedCode.aspx" : (State.Text == "橙码" ? "~/HealthCode/OrangeCode.aspx" : "~/HealthCode/GreenCode.aspx");
    }

    public string Ctrl_HealthCode_State
    {
        get
        {
            return State.Text;
        }
    }

}