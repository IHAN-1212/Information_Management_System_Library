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
    public partial class Function_ModifyUsersPassword : Form
    {
        public Function_ModifyUsersPassword()
        {
            InitializeComponent();
        }

        private void Function_ModifyUsersPassword_Load(object sender, EventArgs e)
        {
            if (FormLogin.LoginType == false)
            {
                TextBox_ModifyUsersPasswordID.Text = FormLogin.LoginID;
                TextBox_ModifyUsersPasswordID.Enabled = false;
            }
        }

        private void Btn_ModifyUsersPassword_Click(object sender, EventArgs e)
        {
            if ((CheckBox_ModifyUsersPasswordShow.Checked == false) && (TextBox_ModifyUsersPasswordNew.Text.Trim() != TextBox_ModifyUsersPasswordAgain.Text.Trim()))
            {
                MessageBox.Show("请正确输入两次新密码!", "警告");
                TextBox_ModifyUsersPasswordNew.Text = "";
                TextBox_ModifyUsersPasswordAgain.Text = "";
            }
            else if (TextBox_ModifyUsersPasswordOld.Text.Trim() != FormLogin.LoginPassword)
            {
                MessageBox.Show("旧密码错误!", "警告");
                TextBox_ModifyUsersPasswordOld.Text = "";
            }
            else
            {
                SqlConnection sqlconnection = null;
                try
                {
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    SqlCommand command = sqlconnection.CreateCommand();
                    command.CommandText = "update Users set UserPassword=@UserPassword where UserID=@UserID";
                    command.Parameters.Add("@UserID", SqlDbType.Char).Value = TextBox_ModifyUsersPasswordID.Text.Trim();
                    command.Parameters.Add("@UserPassword", SqlDbType.Char).Value = TextBox_ModifyUsersPasswordNew.Text.Trim();
                    sqlconnection.Open();
                    int result = Convert.ToInt32(command.ExecuteNonQuery());
                    if (result > 0)
                    {
                        sqlconnection.Close();
                        TextBox_ModifyUsersPasswordNew.Text = "";
                        TextBox_ModifyUsersPasswordAgain.Text = "";
                        TextBox_ModifyUsersPasswordOld.Text = "";
                        if(TextBox_ModifyUsersPasswordID.Text == FormLogin.LoginID)
                        {
                            MessageBox.Show("修改成功,请重新登入!");
                        }
                        else
                        {
                            MessageBox.Show("修改成功!");
                        }
                    }
                    else
                    {
                        sqlconnection.Close();
                        MessageBox.Show("修改失败,请重新尝试或询问管理员!");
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

        private void CheckBox_ModifyUsersPasswordShow_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_ModifyUsersPasswordShow.Checked == true)
            {
                TextBox_ModifyUsersPasswordNew.PasswordChar = '\0';
                TextBox_ModifyUsersPasswordAgain.Enabled = false;
            }
            else if (CheckBox_ModifyUsersPasswordShow.Checked == false)
            {
                TextBox_ModifyUsersPasswordNew.PasswordChar = '*';
                TextBox_ModifyUsersPasswordAgain.Enabled = true;
            }
        }

        private void Btn_ModifyUsersPasswordExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
