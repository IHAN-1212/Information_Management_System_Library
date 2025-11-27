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
    public partial class Function_ModifyUsers : Form
    {
        public Function_ModifyUsers()
        {
            InitializeComponent();
        }

        public string IDKey;

        private void Btn_Modify_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnection = null;
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = string.Format("update Users set UserID='{0}',UserName='{1}',UserTEL='{2}',UserAddress='{3}',UserFine='{4}',UserPassword='{5}',UserType='{6}' where UserID='{7}'", TextBox_UID.Text.Trim(), TextBox_UName.Text.Trim(), TextBox_UTEL.Text.Trim(), TextBox_UAddress.Text.Trim(), TextBox_UFine.Text.Trim(), TextBox_UPD.Text.Trim(), UsersType.Text.Trim(), IDKey);
                sqlconnection.Open();
                int result = Convert.ToInt32(command.ExecuteNonQuery());
                if (result > 0)
                {
                    sqlconnection.Close();
                    MessageBox.Show("修改成功!");
                    this.Close();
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

        private void Btn_Reset_Click(object sender, EventArgs e)
        {
            TextBox_UID.Text = "";
            TextBox_UPD.Text = "";
            TextBox_UFine.Text = "";
            UsersType.Text = "";
            TextBox_UName.Text = "";
            TextBox_UTEL.Text = "";
            TextBox_UAddress.Text = "";
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
