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
    public partial class BookBorrowingManagement : Form
    {
        public BookBorrowingManagement()
        {
            InitializeComponent();
        }

        Boolean readflag = false, bookflag = false;
        public int BookNumber = -1;

        public void UpdateBorrowingGridView()
        {
            DataSet dataSet;
            SqlConnection sqlconnectionView = null;
            try
            {
                sqlconnectionView = new SqlConnection(FormLogin.connectionString);
                sqlconnectionView.Open();
                string CommandText = "select * from Borrowing";
                SqlDataAdapter sqlDataAdapterView = new SqlDataAdapter(CommandText, sqlconnectionView);
                dataSet = new DataSet();
                dataSet.Clear();
                sqlDataAdapterView.Fill(dataSet);
                BorrowingGridView.DataSource = dataSet.Tables[0].DefaultView;
                sqlconnectionView.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionView.State == ConnectionState.Open)
                {
                    sqlconnectionView.Close();
                }
            }
        }

        public void UpdateNumber()
        {
            BookNumber--;
            SqlConnection sqlconnectionUpdate = null;
            try
            {
                sqlconnectionUpdate = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandUpdate = sqlconnectionUpdate.CreateCommand();
                commandUpdate.CommandText = "update Books set BNumber=@BNumber where BID=@BID";
                commandUpdate.Parameters.Add("@BID", SqlDbType.Char).Value = TextBox_Borrowing_BookID.Text.Trim();
                commandUpdate.Parameters.Add("@BNumber", SqlDbType.Int).Value = BookNumber;
                sqlconnectionUpdate.Open();
                int result = Convert.ToInt32(commandUpdate.ExecuteNonQuery());
                if (result > 0)
                {
                    sqlconnectionUpdate.Close();
                    Label_BookNumber.Text = BookNumber.ToString().Trim();
                    MessageBox.Show("借阅成功!");
                }
                else
                {
                    sqlconnectionUpdate.Close();
                    MessageBox.Show("书本数量统计系统出错,请重新尝试、询问管理员或检查系统!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionUpdate.State == ConnectionState.Open)
                {
                    sqlconnectionUpdate.Close();
                }
            }
        }

        private void BookBorrowingManagement_Load(object sender, EventArgs e)
        {
            UpdateBorrowingGridView();
        }

        private void Btn_Borrowing_QueryReaders_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnectionReader = null;
            try
            {
                sqlconnectionReader = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandReader = sqlconnectionReader.CreateCommand();
                commandReader.CommandText = "select * from Users where UserID=@UserID and UserPassword=@UserPassword";
                commandReader.Parameters.Add("@UserID", SqlDbType.Char).Value = TextBox_Borrowing_ReaderID.Text.Trim();
                commandReader.Parameters.Add("@UserPassword", SqlDbType.Char).Value = TextBox_Borrowing_ReaderPassword.Text.Trim();
                sqlconnectionReader.Open();
                int result = Convert.ToInt32(commandReader.ExecuteScalar());
                if (result > 0)
                {
                    SqlDataReader dataReaderReader;
                    dataReaderReader = commandReader.ExecuteReader();
                    while (dataReaderReader.Read())
                    {
                        Label_ReaderName.Text = dataReaderReader.GetString(1).Trim();
                        Label_ReaderType.Text = dataReaderReader.GetString(6).Trim();
                        Label_ReaderFine.Text = "￥" + dataReaderReader.GetDecimal(5).ToString().Trim();
                    }
                    readflag = true;
                    sqlconnectionReader.Close();
                }
                else
                {
                    sqlconnectionReader.Close();
                    MessageBox.Show("用户名ID或密码错误!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionReader.State == ConnectionState.Open)
                {
                    sqlconnectionReader.Close();
                }
            }
        }

        private void Btn_Borrowing_BookSeek_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnectionBook = null;
            try
            {
                sqlconnectionBook = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandBook = sqlconnectionBook.CreateCommand();
                commandBook.CommandText = "select * from Books where BID=@BID";
                commandBook.Parameters.Add("@BID", SqlDbType.Char).Value = TextBox_Borrowing_BookID.Text.Trim();
                sqlconnectionBook.Open();
                int result = Convert.ToInt32(commandBook.ExecuteScalar());
                if (result > 0)
                {
                    SqlDataReader dataReaderBook;
                    dataReaderBook = commandBook.ExecuteReader();
                    while (dataReaderBook.Read())
                    {
                        Label_BookName.Text = dataReaderBook.GetString(1).Trim();
                        Label_BookAuthor.Text = dataReaderBook.GetString(2).Trim();
                        Label_BookPublish.Text = dataReaderBook.GetString(4).Trim();
                        Label_BookType.Text = dataReaderBook.GetString(6).Trim();
                        Label_BookPrice.Text = "￥" + dataReaderBook.GetDecimal(3).ToString().Trim();
                        BookNumber = dataReaderBook.GetInt32(5);
                        Label_BookNumber.Text = BookNumber.ToString().Trim();
                    }
                    bookflag = true;
                    sqlconnectionBook.Close();
                }
                else
                {
                    sqlconnectionBook.Close();
                    MessageBox.Show("书本ID错误!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionBook.State == ConnectionState.Open)
                {
                    sqlconnectionBook.Close();
                }
            }
        }

        private void Btn_Borrowing_Reset_Click(object sender, EventArgs e)
        {
            TextBox_Borrowing_ReaderID.Text = "";
            TextBox_Borrowing_ReaderPassword.Text = "";
            Label_ReaderName.Text = "***";
            Label_ReaderType.Text = "教师/学生";
            Label_ReaderFine.Text = "￥0.00";
            TextBox_Borrowing_BookID.Text = "";
            Label_BookName.Text = "***";
            Label_BookAuthor.Text = "***";
            Label_BookType.Text = "***";
            Label_BookPublish.Text = "***";
            Label_BookPrice.Text = "￥0.00";
            Label_BookNumber.Text = "***";

        }

        private void Btn_Borrowing_Out_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnectionOut = new SqlConnection(FormLogin.connectionString);
            try
            {
                if (readflag && bookflag && BookNumber>0)
                {
                    SqlCommand commandOut = sqlconnectionOut.CreateCommand();
                    commandOut.CommandText = "insert into Borrowing(UserID,BID,BDateTime) values(@UserID,@BID,@BDateTime)";
                    commandOut.Parameters.Add("@UserID", SqlDbType.Char).Value = TextBox_Borrowing_ReaderID.Text.Trim();
                    commandOut.Parameters.Add("@BID", SqlDbType.Char).Value = TextBox_Borrowing_BookID.Text.Trim();
                    commandOut.Parameters.Add("@BDateTime", SqlDbType.Date).Value = BorrowingDatePicker.Text.Trim();
                    sqlconnectionOut.Open();
                    int result = Convert.ToInt32(commandOut.ExecuteNonQuery());
                    if (result > 0)
                    {
                        sqlconnectionOut.Close();
                        UpdateBorrowingGridView();
                        UpdateNumber();
                    }
                    else
                    {
                        sqlconnectionOut.Close();
                    }
                }
                else if (BookNumber == 0)
                {
                    MessageBox.Show("图书馆中该书数量不足!");
                }
                else
                {
                    MessageBox.Show("请填写完整出借信息!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionOut.State == ConnectionState.Open)
                {
                    sqlconnectionOut.Close();
                }
            }
        }
    }
}
