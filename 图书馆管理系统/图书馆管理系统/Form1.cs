using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace 图书馆管理系统
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        
        public static string connectionString = null;
        public static Boolean LoginType;//true 为管理员权限,false 为用户权限
        public static string LoginID;
        public static string LoginPassword;
        private void FormLogin_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        }

        private void Btn_Login_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnection = new SqlConnection(connectionString);
            LoginID = TextBox_LoginID.Text.Trim();
            LoginPassword = TextBox_LoginPassword.Text.Trim();
            if (RadioBtn_AdminLogin.Checked == true)
            {
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = "select count(*) from Administrators where GMID=@LoginID and GMPassword=@LoginPassword";
                command.Parameters.Add("@LoginID", SqlDbType.Char).Value = LoginID;
                command.Parameters.Add("@LoginPassword", SqlDbType.Char).Value = LoginPassword;
                sqlconnection.Open();
                int result = Convert.ToInt32(command.ExecuteScalar());
                if (result > 0)
                {
                    LoginType = true;
                    sqlconnection.Close();
                    FormSwitch();
                }
                else
                {
                    sqlconnection.Close();
                    MessageBox.Show("登录失败,请重新检查你的用户名或密码!");
                }                    
            }
            else if (RadioBtn_UserLogin.Checked == true)
            {
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = "select count(*) from Users where UserID=@LoginID and UserPassword=@LoginPassword";
                command.Parameters.Add("@LoginID", SqlDbType.Char).Value = LoginID;
                command.Parameters.Add("@LoginPassword", SqlDbType.Char).Value = LoginPassword;
                sqlconnection.Open();
                int result = Convert.ToInt32(command.ExecuteScalar());
                if (result > 0)
                {
                    LoginType = false;
                    sqlconnection.Close();
                    FormSwitch();
                }
                else
                {
                    sqlconnection.Close();
                    MessageBox.Show("登录失败,请重新检查你的用户名或密码!");
                }
            }
        }

        public void FormSwitch()
        {
            FormOperation formOperation = new FormOperation();
            this.Hide();
            formOperation.Show();
        }

        private void Check_ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (Check_ShowPassword.Checked == true)
            {
                TextBox_LoginPassword.PasswordChar = '\0';
            }
            else if (Check_ShowPassword.Checked == false) 
            {
                TextBox_LoginPassword.PasswordChar = '*';
            }
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
