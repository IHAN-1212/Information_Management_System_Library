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
    public partial class SearchBooks : Form
    {
        public SearchBooks()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;

        private void Btn_Search_Reset_Click(object sender, EventArgs e)
        {
            TextBox_Search_Author.Text = "";
            TextBox_Search_Name.Text = "";
            TextBox_Search_ID.Text = "";
        }

        private void Btn_Search_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            string CommandText = "select BID as 图书编号,BName as 图书名,BAuthor as 作者,BPrice as 价格,BPub as 出版社编号,BNumber as 剩余数量,BType as 图书类型 from Books where ";
            if (TextBox_Search_ID.Text.Trim() != "")
            {
                CommandText += string.Format("BID='{0}'", TextBox_Search_ID.Text.Trim());
            }
            else if (TextBox_Search_Name.Text.Trim() != "")
            {
                CommandText += string.Format("BName like '%{0}%'", TextBox_Search_Name.Text.Trim());
            }
            else if (TextBox_Search_Author.Text.Trim() != "")
            {
                CommandText += string.Format("BAuthor like '%{0}%'", TextBox_Search_Author.Text.Trim());
            }
            else
            {
                MessageBox.Show("请输入查询条件", "提示");
                return;
            }
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                dataGrid.DataSource = dataSet.Tables[0].DefaultView;
                dataGrid.CaptionText = "共有" + dataSet.Tables[0].Rows.Count + "条查询记录";
                sqlconnection.Close();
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
}
