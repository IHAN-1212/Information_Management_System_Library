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
    public partial class Function_ModifyIdentify : Form
    {
        public Function_ModifyIdentify()
        {
            InitializeComponent();
        }

        private void Btn_IdentifyModify_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnection = null;
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = string.Format("update Identify set LongDay='{0}',MaxNum='{1}' where IType='{2}'", TextBox_LongDay.Text.Trim(), TextBox_MaxNum.Text.Trim(), TextBox_IType.Text.Trim());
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

        private void Btn_IdentifyExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
