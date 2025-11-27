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
    public partial class Function_AddAdmin : Form
    {
        public Function_AddAdmin()
        {
            InitializeComponent();
        }

        private void Btn_AddAdmin_Click(object sender, EventArgs e)
        {
            if ((CheckBox_AddShowPassword.Checked == false) && (TextBox_AddPassword.Text.Trim() != TextBox_AddAgainPassword.Text.Trim()))
            {
                MessageBox.Show("请正确输入两次密码!", "警告");
                TextBox_AddPassword.Text = "";
                TextBox_AddAgainPassword.Text = "";
            }
            else
            {
                SqlConnection sqlconnection = null;
                try
                {
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    SqlCommand command = sqlconnection.CreateCommand();
                    command.CommandText = "insert into Administrators values(@AdminID,@AdminPassword,@AdminType)";
                    command.Parameters.Add("@AdminID", SqlDbType.Char).Value = TextBox_AddID.Text.Trim();
                    command.Parameters.Add("@AdminPassword", SqlDbType.Char).Value = TextBox_AddPassword.Text.Trim();
                    command.Parameters.Add("@AdminType", SqlDbType.Char).Value = AdminType.Text.Trim();
                    sqlconnection.Open();
                    int result = Convert.ToInt32(command.ExecuteNonQuery());
                    if (result > 0)
                    {
                        sqlconnection.Close();
                        MessageBox.Show("添加成功!");
                        TextBox_AddID.Text = "";
                        TextBox_AddPassword.Text = "";
                        TextBox_AddAgainPassword.Text = "";
                        AdminType.Text = "";
                    }
                    else
                    {
                        sqlconnection.Close();
                        MessageBox.Show("添加失败,请重新检查你的用户名!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (sqlconnection.State == ConnectionState.Open)
                    {
                        sqlconnection.Close();
                    }
                }
            }
        }

        private void Btn_AddAdminExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CheckBox_AddShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_AddShowPassword.Checked == true)
            {
                TextBox_AddPassword.PasswordChar = '\0';
                TextBox_AddAgainPassword.Enabled = false;
            }
            else if (CheckBox_AddShowPassword.Checked == false)
            {
                TextBox_AddPassword.PasswordChar = '*';
                TextBox_AddAgainPassword.Enabled = true;
            }
        }
    }
}
