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
    public partial class Function_BrowseBooks : Form
    {
        public Function_BrowseBooks()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;

        private void Function_BrowseBooks_Load(object sender, EventArgs e)
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select BID as 书本编号,BName as 书名,BAuthor as 作者,BPrice as 价格,BPub as 出版社,BNumber as 数量,BType as 类型 from Books";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseBooks.DataSource = dataSet.Tables[0].DefaultView;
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

        private void Btn_BrowseBooksModify_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseBooks.CurrentRow.Index >= 0 && DataGridView_BrowseBooks.DataSource != null && DataGridView_BrowseBooks.CurrentCell != null)
            {
                Function_ModifyBooks function_ModifyBooks = new Function_ModifyBooks();
                function_ModifyBooks.TextBox_BID.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyBooks.TextBox_BName.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][1].ToString().Trim();
                function_ModifyBooks.TextBox_BAuthor.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][2].ToString().Trim();
                function_ModifyBooks.TextBox_BType.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][6].ToString().Trim();
                function_ModifyBooks.TextBox_BPub.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][4].ToString().Trim();
                function_ModifyBooks.TextBox_BPrice.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][3].ToString().Trim();
                function_ModifyBooks.TextBox_BNumber.Text = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][5].ToString().Trim();
                function_ModifyBooks.IDKey = dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyBooks.ShowDialog();
                Refresh();
            }
            else
            {
                return;
            }
        }

        private void Btn_BrowseBooksDelect_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseBooks.CurrentRow.Index >= 0 && DataGridView_BrowseBooks.DataSource != null && DataGridView_BrowseBooks.CurrentCell != null)
            {
                try
                {
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    sqlconnection.Open();
                    string CommandText = string.Format("delete from Books where BID='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseBooks.CurrentCell.RowIndex][0].ToString().Trim());
                    SqlCommand sqlCommand = new SqlCommand(CommandText, sqlconnection);
                    sqlCommand.ExecuteNonQuery();
                    MessageBox.Show("书本删除成功!", "提示");
                    sqlconnection.Close();
                    Refresh();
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
            else
            {
                return;
            }
        }

        private void Btn_BrowseBooksExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public override void Refresh()
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select BID as 书本编号,BName as 书名,BAuthor as 作者,BPrice as 价格,BPub as 出版社,BNumber as 数量,BType as 类型 from Books";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseBooks.DataSource = dataSet.Tables[0].DefaultView;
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
