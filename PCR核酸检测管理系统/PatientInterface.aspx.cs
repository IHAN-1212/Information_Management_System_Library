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


public partial class PatientInterface : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["LoginUser"] == null) Response.Redirect("~/Index.aspx");
        Label1.Text = Request.Cookies["LoginUser"].Value;
        if (!Page.IsPostBack)
        {
            HealthMessage();
        }
        
    }

    SqlConnection cn = null;
    SqlCommand cmd = null;
    SqlDataReader dr = null;

    protected void HealthMessage()
    {
        string state = "";
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select * from HealthCode where ID_Number = '{0}'", Label1.Text);
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                state = dr.GetString(1);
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
        if (state == "红码")
        {
            Response.Write("<script Language=JavaScript>alert('你的健康码为红码，请进行自我居家隔离，并通知医院，村委会！');</script>");
        }
        else if (state == "橙码")
        {
            Response.Write("<script Language=JavaScript>alert('你的健康码为橙码，请尽快到就近医院进行核酸检测，如有身体不适请尽快就医！');</script>");
        }
    }

    protected void A1_ServerClick(object sender, EventArgs e)
    {
        PanelCont.Visible = false;
        PanelA1.Visible = true;
        PanelA2.Visible = false;
        PanelA3.Visible = false;
        PanelA4.Visible = false;
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select * from  Patients where ID_Number='{0}'", Label1.Text.Trim());
            cmd = new SqlCommand(cmdText, cn);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Name = dr.GetString(1);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_TEL = dr.GetString(3);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Address = dr.GetString(8);
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Sex = dr.GetString(7) == "男" ? "1" : (dr.GetString(7) == "女" ? "2" : "0");
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Birth_set(Convert.ToInt32(dr.GetDateTime(5).Year), Convert.ToInt32(dr.GetDateTime(5).Month), Convert.ToInt32(dr.GetDateTime(5).Day));
                WebUserControl_InformationSheet.Ctrl_InformationSheet_Age = dr.GetInt32(6).ToString();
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
        PanelCont.Visible = false;
        PanelA1.Visible = false;
        PanelA2.Visible = true;
        PanelA3.Visible = false;
        PanelA4.Visible = false;
        Table1.Visible = false;
        WebUserControl_HealthCode.Ctrl_HealthCode_ID_Number(Label1.Text);
    }

    protected void A3_ServerClick(object sender, EventArgs e)
    {
        PanelCont.Visible = false;
        PanelA1.Visible = false;
        PanelA2.Visible = false;
        PanelA3.Visible = true;
        PanelA4.Visible = false;
        view.Visible = false;
        Button4.Enabled = false;
        updateDate();
    }

    protected void A4_ServerClick(object sender, EventArgs e)
    {
        PanelCont.Visible = false;
        PanelA1.Visible = false;
        PanelA2.Visible = false;
        PanelA3.Visible = false;
        PanelA4.Visible = true;
        WebUserControl_TestReport.Ctrl_TestResport_Refresh(Label1.Text);
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("update Patients set Name='{0}',Tel='{1}',Sex='{2}',Birth='{3}',Age='{4}',Address='{5}' where ID_Number='{6}'", 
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

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Table1.Visible = true;
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("update HealthCode set State='{0}',RefreshTime='{1}' where ID_Number='{2}'",DropDownList1.SelectedValue,DateTime.Now.ToString(),Label1.Text);
            cmd = new SqlCommand(cmdText, cn);
            if (cmd.ExecuteNonQuery() > 0)
            {
                //Response.Write("<script Language=JavaScript>alert('修改健康码状态成功！');</script>");
                Table1.Visible = false;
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
            if (cn.State == ConnectionState.Open) cn.Close();
        }
    }

    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        view.Visible = false;
        DropDownList3.SelectedIndex = 0;
        DropDownList4.Items.Clear();
        updateDate();
    }

    protected void updateDate()
    {
        int m = Convert.ToInt32(DateTime.Now.Month);
        int d = Convert.ToInt32(DateTime.Now.Day);
        int y = Convert.ToInt32(DateTime.Now.Year);
        int dm = (y % 4 == 0 && y % 100 != 0 || y % 400 == 0) ? 29 : 28;
        switch (DropDownList2.SelectedValue)
        {
            case "今天":
                {
                    Label2.Text = m.ToString() + "-" + d.ToString();
                    break;
                }
            case "明天":
                {

                    if (m == 2 && d == dm) d = 0;
                    if ((m == 4 || m == 6 || m == 9 || m == 11) && d == 30) d = 0;
                    if ((m == 1 || m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12) && d == 31) d = 0;
                    Label2.Text = m.ToString() + "-" + (d + 1).ToString();
                    break;
                }
            case "后天":
                {
                    if (m == 2 && d == (dm - 1)) d = 0;
                    if ((m == 4 || m == 6 || m == 9 || m == 11) && d == 29) d = 0;
                    if ((m == 1 || m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12) && d == 30) d = 0;
                    Label2.Text = m.ToString() + "-" + (d + 2).ToString();
                    break;
                }
        }
        Response.Cookies["DateString"].Value = Label2.Text;
        Response.Cookies["DateString"].Expires = DateTime.MinValue;
    }

    protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
    {
        Button4.Enabled = false;
        view.Visible = true;
        switch (DropDownList3.SelectedValue)
        {
            case "09":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i < 60;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "10":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i < 60;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "11":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i <= 30;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "14":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 30; i < 60;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "15":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i < 60;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "16":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i < 60;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            case "17":
                {
                    DropDownList4.Items.Clear();
                    for (int i = 0; i <= 30;)
                    {
                        DropDownList4.Items.Add(new ListItem(i.ToString("00"), i.ToString("00")));
                        i += 3;
                    }
                    break;
                }
            default:{
                    DropDownList4.Items.Clear();
                    break;
                }
        }
        Label3.Text = DropDownList3.SelectedValue + ":" + DropDownList4.SelectedValue;

    }

    protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
    {
        Button4.Enabled = false;
        Label3.Text = DropDownList3.SelectedValue + ":" + DropDownList4.SelectedValue;        
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        Button4.Enabled = false;
        string selecttime = DateTime.Now.Year.ToString() + "-" + Label2.Text + " " + Label3.Text;
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("select Count(*) from Reservation where Appointment = '{0}'", selecttime);
            cmd = new SqlCommand(cmdText, cn);
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
            {
                Label4.Text = "该时间段已有人预约";
            }
            else
            {
                Label4.Text = "该时间段无人预约,可以进行预约操作";
                Button4.Enabled = true;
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

    protected void Button4_Click(object sender, EventArgs e)
    {
        string selecttime = DateTime.Now.Year.ToString() + "-" + Label2.Text + " " + Label3.Text;
        try
        {
            cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
            cn.Open();
            string cmdText = string.Format("insert into Reservation(Appointment,ID_Number) values('{0}','{1}')", selecttime, Label1.Text);
            cmd = new SqlCommand(cmdText, cn);
            if (Convert.ToInt32(cmd.ExecuteNonQuery()) > 0)
            {
                Response.Write("<script Language=JavaScript>alert('预约成功');</script>");
            }
            else
            {
                Response.Write("<script Language=JavaScript>alert('预约失败');</script>");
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