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
    public partial class Function_BrowseAdmin : Form
    {
        public Function_BrowseAdmin()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;

        private void Function_BrowseAdmin_Load(object sender, EventArgs e)
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select GMID as 管理员账号,GMPassword as 密码,GMType as 管理员类型 from Administrators";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseAdmin.DataSource = dataSet.Tables[0].DefaultView;
                sqlconnection.Close();
            }
            catch(Exception ex)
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

        private void Btn_BrowseAdminModify_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseAdmin.CurrentRow.Index >= 0 && DataGridView_BrowseAdmin.DataSource != null && DataGridView_BrowseAdmin.CurrentCell != null)
            {
                Function_ModifyAdminType function_ModifyAdminType = new Function_ModifyAdminType();
                function_ModifyAdminType.AdminID.Text = dataSet.Tables[0].Rows[DataGridView_BrowseAdmin.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyAdminType.ShowDialog();
                Refresh();
            }
            else
            {
                return;
            }
        }

        private void Btn_BrowseAdminDelect_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseAdmin.CurrentRow.Index >= 0 && DataGridView_BrowseAdmin.DataSource != null && DataGridView_BrowseAdmin.CurrentCell != null)
            {
                try
                {
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    sqlconnection.Open();
                    string CommandText = string.Format("delete from Administrators where GMID='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseAdmin.CurrentCell.RowIndex][0].ToString().Trim());
                    SqlCommand sqlCommand = new SqlCommand(CommandText, sqlconnection);
                    sqlCommand.ExecuteNonQuery();
                    MessageBox.Show("删除管理员成功!", "提示");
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

        private void Btn_BrowseAdminExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public override void Refresh()
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select GMID as 管理员账号,GMPassword as 密码,GMType as 管理员类型 from Administrators";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseAdmin.DataSource = dataSet.Tables[0].DefaultView;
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
