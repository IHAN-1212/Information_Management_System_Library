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
    public partial class Function_ModifyAdminType : Form
    {
        public Function_ModifyAdminType()
        {
            InitializeComponent();
        }

        private void Btn_AddAdmin_Click(object sender, EventArgs e)
        {
            if (AdminType.Text.Trim() == "")
            {
                MessageBox.Show("请选择管理员类型!", "提示");
                return;
            }
            SqlConnection sqlconnection = null;
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = "update Administrators set GMType=@GMType where GMID=@GMID";
                command.Parameters.Add("@GMID", SqlDbType.Char).Value = AdminID.Text.Trim();
                command.Parameters.Add("@GMType", SqlDbType.Char).Value = AdminType.Text.Trim();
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

        private void Btn_AddAdminExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
