using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Login : System.Web.UI.Page
{
    string entrance="ERROR";
    
    protected void Page_Load(object sender, EventArgs e)
    {
        
        entrance = Request.QueryString["entrance"];
        Label1.Text = entrance == "Patient" ? "公众" : (entrance == "Staff" ? "员工" : (entrance == "Admin" ? "管理员" : "ERROR"));
        if (Label1.Text == "ERROR")
        {
            Response.Redirect("~/Index.aspx");
        }
        else if(Label1.Text== "公众")
        {
            LinkButton1.Visible = true;
            LinkButton2.Visible = true;
        }
        TextBox2.Attributes["value"] = "";
        Label2.Text = "";
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        TextBox2.Attributes["value"] = TextBox2.Text;
    }
    SqlConnection cn = null;
    SqlCommand cmd = null;

    protected void Button1_Click(object sender, EventArgs e)
    {
        Label2.Text = "";
        if (TextBox3.Text.Trim().ToUpper() == Session["ValidateNum"].ToString())
        {
            try
            {
                cn = new SqlConnection(ConfigurationManager.ConnectionStrings["PCR_MSConnectionString"].ToString());
                string cmdText = "";
                switch (entrance)
                {
                    case "Patient":
                        {
                            cmdText = string.Format("select Count(*) from Patients where ID_Number='{0}' and Patients.Pwd='{1}' ", TextBox1.Text.Trim(), TextBox2.Text.Trim());
                            break;
                        }
                    case "Staff":
                        {
                            cmdText = string.Format("select Count(*) from Staff where Staff_ID='{0}' and Staff.Pwd='{1}' ", TextBox1.Text.Trim(), TextBox2.Text.Trim());
                            break;
                        }
                    case "Admin":
                        {
                            cmdText = string.Format("select Count(*) from Admins where Admins_ID='{0}' and Admins.Pwd='{1}' ", TextBox1.Text.Trim(), TextBox2.Text.Trim());
                            break;
                        }
                    default:
                        {
                            cmdText = "";
                            break;
                        }
                }
                cmd = new SqlCommand(cmdText, cn);
                cn.Open();
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                {
                    HttpCookie cookie = new HttpCookie("LoginUser");
                    switch (entrance)
                    {
                        case "Patient":
                            {
                                Response.Cookies["LoginUser"].Value = TextBox1.Text;
                                Response.Cookies["LoginUser"].Expires = DateTime.MinValue;
                                Response.Redirect("~/PatientInterface.aspx");
                                break;
                            }
                        case "Staff":
                            {
                                Response.Cookies["LoginStaff"].Value = TextBox1.Text;
                                Response.Cookies["LoginStaff"].Expires = DateTime.MinValue;
                                Response.Redirect("~/StaffInterface.aspx");
                                break;
                            }
                        case "Admin":
                            {
                                Response.Cookies["LoginAdmin"].Value = TextBox1.Text;
                                Response.Cookies["LoginAdmin"].Expires = DateTime.MinValue;
                                Response.Redirect("~/AdminInterface.aspx");
                                break;
                            }
                        default:
                            {
                                break;
                            }
                    }
                }
                else
                {
                    Response.Write("<script Language=JavaScript>alert('登录失败');</script>");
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
        else
        {
            Label2.Text = "验证码错误,请重新输入";
            TextBox2.Attributes["value"] = TextBox2.Text;
            TextBox3.Text = "";
        }
        

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox2.Attributes["value"] = "";
        Label2.Text = "";
        TextBox3.Text = "";
    }


    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Rigister.aspx");
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Forget.aspx");
    }
}