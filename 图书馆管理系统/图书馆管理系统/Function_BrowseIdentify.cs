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
    public partial class Function_BrowseIdentify : Form
    {
        public Function_BrowseIdentify()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;

        private void Function_BrowseIdentify_Load(object sender, EventArgs e)
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select IType as 身份类型,LongDay as 允许最长借阅时间,MaxNum as 允许最大借阅数量 from Identify";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseIdentify.DataSource = dataSet.Tables[0].DefaultView;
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

        private void Btn_BrowseIdentifyModify_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseIdentify.CurrentRow.Index >= 0 && DataGridView_BrowseIdentify.DataSource != null && DataGridView_BrowseIdentify.CurrentCell != null)
            {
                Function_ModifyIdentify function_ModifyIdentify = new Function_ModifyIdentify();
                function_ModifyIdentify.TextBox_IType.Text= dataSet.Tables[0].Rows[DataGridView_BrowseIdentify.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyIdentify.TextBox_LongDay.Text = dataSet.Tables[0].Rows[DataGridView_BrowseIdentify.CurrentCell.RowIndex][1].ToString().Trim();
                function_ModifyIdentify.TextBox_MaxNum.Text = dataSet.Tables[0].Rows[DataGridView_BrowseIdentify.CurrentCell.RowIndex][2].ToString().Trim();
                function_ModifyIdentify.ShowDialog();
                Refresh();
            }
            else
            {
                return;
            }
        }

        private void Btn_BrowseIdentifyDelect_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseIdentify.CurrentRow.Index >= 0 && DataGridView_BrowseIdentify.DataSource != null && DataGridView_BrowseIdentify.CurrentCell != null)
            {
                try
                {
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    sqlconnection.Open();
                    string CommandText = string.Format("delete from Identify where IType='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseIdentify.CurrentCell.RowIndex][0].ToString().Trim());
                    SqlCommand sqlCommand = new SqlCommand(CommandText, sqlconnection);
                    sqlCommand.ExecuteNonQuery();
                    MessageBox.Show("删除成功!", "提示");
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

        private void Btn_BrowseIdentifyExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public override void Refresh()
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select IType as 身份类型,LongDay as 允许最长借阅时间,MaxNum as 允许最大借阅数量 from Identify";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseIdentify.DataSource = dataSet.Tables[0].DefaultView;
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
