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
    public partial class Function_AddBooks : Form
    {
        public Function_AddBooks()
        {
            InitializeComponent();
        }

        private void Btn_Add_Click(object sender, EventArgs e)
        {
            if(TextBox_BID.Text == ""|| TextBox_BName.Text == "")
            {
                MessageBox.Show("请输入书本ID或书名!", "警告");
            }
            SqlConnection sqlconnection = null;
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                SqlCommand command = sqlconnection.CreateCommand();
                command.CommandText = string.Format("insert into Books(BID,BName,BAuthor,BPrice,BPub,BNumber,BType) values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", TextBox_BID.Text.Trim(), TextBox_BName.Text.Trim(), TextBox_BAuthor.Text.Trim(), TextBox_BPrice.Text.Trim(), TextBox_BPub.Text.Trim(), TextBox_BNumber.Text.Trim(), TextBox_BType.Text.Trim());
                sqlconnection.Open();
                int result = Convert.ToInt32(command.ExecuteNonQuery());
                if (result > 0)
                {
                    sqlconnection.Close();
                    MessageBox.Show("添加成功!");
                    TextBox_BID.Text = "";
                    TextBox_BName.Text = "";
                    TextBox_BAuthor.Text = "";
                    TextBox_BType.Text = "";
                    TextBox_BPub.Text = "";
                    TextBox_BPrice.Text = "";
                    TextBox_BNumber.Text = "";
                }
                else
                {
                    sqlconnection.Close();
                    MessageBox.Show("添加失败,请重新尝试或询问管理员!");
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
