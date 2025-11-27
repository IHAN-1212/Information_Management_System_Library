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
    public partial class Function_BrowseUsers : Form
    {
        public Function_BrowseUsers()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;

        private void Function_BrowseUsers_Load(object sender, EventArgs e)
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select UserID as 用户ID,UserPassword as 密码,UserType as 用户类型,UserName as 用户姓名,UserTEL as 联系方式,UserAddress as 地址,UserFine as 罚金 from Users";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseUsers.DataSource = dataSet.Tables[0].DefaultView;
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

        private void Btn_BrowseUsersExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_BrowseUsersModify_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseUsers.CurrentRow.Index >= 0 && DataGridView_BrowseUsers.DataSource != null && DataGridView_BrowseUsers.CurrentCell != null)
            {
                Function_ModifyUsers function_ModifyUsers = new Function_ModifyUsers();
                function_ModifyUsers.TextBox_UID.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyUsers.TextBox_UPD.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][1].ToString().Trim();
                function_ModifyUsers.TextBox_UFine.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][6].ToString().Trim();
                function_ModifyUsers.UsersType.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][2].ToString().Trim();
                function_ModifyUsers.TextBox_UName.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][3].ToString().Trim();
                function_ModifyUsers.TextBox_UTEL.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][4].ToString().Trim();
                function_ModifyUsers.TextBox_UAddress.Text = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][5].ToString().Trim();
                function_ModifyUsers.IDKey = dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][0].ToString().Trim();
                function_ModifyUsers.ShowDialog();
                Refresh();
            }
            else
            {
                return;
            }
        }

        private void Btn_BrowseUsersDelect_Click(object sender, EventArgs e)
        {
            if (DataGridView_BrowseUsers.CurrentRow.Index >= 0 && DataGridView_BrowseUsers.DataSource != null && DataGridView_BrowseUsers.CurrentCell != null)
            {
                try
                {
                    double Fine = 0;
                    sqlconnection = new SqlConnection(FormLogin.connectionString);
                    SqlCommand command = sqlconnection.CreateCommand();
                    string CommandText1 = string.Format("select count(*) from Borrowing where UserID='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][0].ToString().Trim());
                    string CommandText2 = string.Format("select * from Users where UserID='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][0].ToString().Trim());
                    string CommandText3 = string.Format("delete from Users where UserID='{0}'", dataSet.Tables[0].Rows[DataGridView_BrowseUsers.CurrentCell.RowIndex][0].ToString().Trim());
                    command.CommandText = CommandText1;
                    sqlconnection.Open();
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    sqlconnection.Close();
                    if (result == 0)
                    {
                        command.CommandText = CommandText2;
                        sqlconnection.Open();
                        result = Convert.ToInt32(command.ExecuteScalar());
                        if (result > 0)
                        {
                            SqlDataReader dataReader;
                            dataReader = command.ExecuteReader();
                            while (dataReader.Read())
                            {
                                Fine = double.Parse(dataReader.GetDecimal(5).ToString().Trim());
                            }
                            sqlconnection.Close();
                            if (Fine == 0)
                            {
                                sqlconnection.Open();
                                SqlCommand sqlCommanddel = new SqlCommand(CommandText3, sqlconnection);
                                sqlCommanddel.ExecuteNonQuery();
                                MessageBox.Show("删除读者成功!", "提示");
                                sqlconnection.Close();
                                Refresh();
                            }
                            else
                            {
                                MessageBox.Show("该用户有罚款未交!", "提示");
                                return;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("该用户有未归还的图书!", "提示");
                        return;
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
            else
            {
                return;
            }
        }

        public override void Refresh()
        {
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                string CommandText = "select UserID as 用户ID,UserPassword as 密码,UserType as 用户类型,UserName as 用户姓名,UserTEL as 联系方式,UserAddress as 地址,UserFine as 罚金 from Users";
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(CommandText, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                DataGridView_BrowseUsers.DataSource = dataSet.Tables[0].DefaultView;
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
