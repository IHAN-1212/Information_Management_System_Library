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
    public partial class SearchBorrow : Form
    {
        public SearchBorrow()
        {
            InitializeComponent();
        }

        DataSet dataSet;
        SqlConnection sqlconnection = null;
        SqlDataAdapter sqlDataAdapter = null;
        string CommandText1 = string.Format("select UserName as 用户姓名,UserTEL as 联系方式,UserAddress as 地址,UserFine as 罚金,UserType as 用户类型 from Users where UserID='{0}'",FormLogin.LoginID);
        //string CommandText2 = string.Format("select BID as 图书编号,(select BName from Books where (select BID from Borring )) as 图书名,'在借' as 借阅状态 from Borrowing where UserID='{1}'",,FormLogin.LoginID);
        string CommandText2 = string.Format("select * from Borrowing where UserID='{0}'",FormLogin.LoginID);
        private void SearchBorrow_Load(object sender, EventArgs e)
        {
            if (FormLogin.LoginType == true)
            {
                return;
            }
            try
            {
                sqlconnection = new SqlConnection(FormLogin.connectionString);
                sqlconnection.Open();
                sqlDataAdapter = new SqlDataAdapter(CommandText1, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                dataGrid1.DataSource = dataSet.Tables[0].DefaultView;
                dataGrid1.CaptionText = "个人信息";
                sqlconnection.Close();
                sqlconnection.Open();
                sqlDataAdapter = new SqlDataAdapter(CommandText2, sqlconnection);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapter.Fill(dataSet);
                dataGrid2.DataSource = dataSet.Tables[0].DefaultView;
                dataGrid2.CaptionText = "借阅信息";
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
