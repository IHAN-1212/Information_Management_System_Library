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
    public partial class Function_ModifyBooks : Form
    {
        public Function_ModifyBooks()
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
                command.CommandText = string.Format("update Books set BID='{0}',BName='{1}',BAuthor='{2}',BPrice='{3}',BPub='{4}',BNumber='{5}',BType='{6}' where BID='{7}'", TextBox_BID.Text.Trim(), TextBox_BName.Text.Trim(), TextBox_BAuthor.Text.Trim(), TextBox_BPrice.Text.Trim(), TextBox_BPub.Text.Trim(), TextBox_BNumber.Text.Trim(), TextBox_BType.Text.Trim(), IDKey);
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
            TextBox_BID.Text = "";
            TextBox_BName.Text = "";
            TextBox_BAuthor.Text = "";
            TextBox_BType.Text = "";
            TextBox_BPub.Text = "";
            TextBox_BPrice.Text = "";
            TextBox_BNumber.Text = "";
        }

        private void Btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
