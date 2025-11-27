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
    public partial class BookReturnManagement : Form
    {
        public BookReturnManagement()
        {
            InitializeComponent();
        }

        Boolean readflag = false, bookflag = false;
        public int BookNumber = -1;

        public void UpdateReturnGridViewOut()
        {
            DataSet dataSetOut;
            SqlConnection sqlconnectionViewOut = null;
            try
            {
                sqlconnectionViewOut = new SqlConnection(FormLogin.connectionString);
                sqlconnectionViewOut.Open();
                string CommandTextOut = "select * from Borrowing";
                SqlDataAdapter sqlDataAdapterViewOut = new SqlDataAdapter(CommandTextOut, sqlconnectionViewOut);
                dataSetOut = new DataSet();
                dataSetOut.Clear();
                sqlDataAdapterViewOut.Fill(dataSetOut);
                ReturnGridViewOut.DataSource = dataSetOut.Tables[0].DefaultView;
                sqlconnectionViewOut.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionViewOut.State == ConnectionState.Open)
                {
                    sqlconnectionViewOut.Close();
                }
            }
        }

        public void UpdateReturnGridViewIn()
        {
            DataSet dataSetIn;
            SqlConnection sqlconnectionViewIn = null;
            try
            {
                sqlconnectionViewIn = new SqlConnection(FormLogin.connectionString);
                sqlconnectionViewIn.Open();
                string CommandTextIn = "select * from Records";
                SqlDataAdapter sqlDataAdapterViewIn = new SqlDataAdapter(CommandTextIn, sqlconnectionViewIn);
                dataSetIn = new DataSet();
                dataSetIn.Clear();
                sqlDataAdapterViewIn.Fill(dataSetIn);
                ReturnGridViewIn.DataSource = dataSetIn.Tables[0].DefaultView;
                sqlconnectionViewIn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionViewIn.State == ConnectionState.Open)
                {
                    sqlconnectionViewIn.Close();
                }
            }
        }

        public void UpdateNumber()
        {
            BookNumber++;
            SqlConnection sqlconnectionUpdate = null;
            try
            {
                sqlconnectionUpdate = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandUpdate = sqlconnectionUpdate.CreateCommand();
                commandUpdate.CommandText = "update Books set BNumber=@BNumber where BID=@BID";
                commandUpdate.Parameters.Add("@BID", SqlDbType.Char).Value = TextBox_Return_BookID.Text.Trim();
                commandUpdate.Parameters.Add("@BNumber", SqlDbType.Int).Value = BookNumber;
                sqlconnectionUpdate.Open();
                int result = Convert.ToInt32(commandUpdate.ExecuteNonQuery());
                if (result > 0)
                {
                    sqlconnectionUpdate.Close();
                    Label_BookNumber.Text = BookNumber.ToString().Trim();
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

        private void BookReturnManagement_Load(object sender, EventArgs e)
        {
            UpdateReturnGridViewOut();
            UpdateReturnGridViewIn();
        }

        private void Btn_Return_QueryReaders_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnectionReader = null;
            try
            {
                sqlconnectionReader = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandReader = sqlconnectionReader.CreateCommand();
                commandReader.CommandText = "select * from Users where UserID=@UserID and UserPassword=@UserPassword";
                commandReader.Parameters.Add("@UserID", SqlDbType.Char).Value = TextBox_Return_ReaderID.Text.Trim();
                commandReader.Parameters.Add("@UserPassword", SqlDbType.Char).Value = TextBox_Return_ReaderPassword.Text.Trim();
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

        private void Btn_Return_BookSeek_Click(object sender, EventArgs e)
        {
            SqlConnection sqlconnectionBook = null;
            try
            {
                sqlconnectionBook = new SqlConnection(FormLogin.connectionString);
                SqlCommand commandBook = sqlconnectionBook.CreateCommand();
                commandBook.CommandText = "select * from Books where BID=@BID";
                commandBook.Parameters.Add("@BID", SqlDbType.Char).Value = TextBox_Return_BookID.Text.Trim();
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

        private void Btn_Return_In_Click(object sender, EventArgs e)    
        {
            SqlConnection sqlconnectionIn = new SqlConnection(FormLogin.connectionString);
            try
            {
                if (readflag && bookflag)
                {
                    string BorrowDate = "";
                    SqlCommand commandIn = sqlconnectionIn.CreateCommand();
                    commandIn.CommandText = "select * from Borrowing where UserID=@UserID1 and BID=@BID1";
                    commandIn.Parameters.Add("@UserID1", SqlDbType.Char).Value = TextBox_Return_ReaderID.Text.Trim();
                    commandIn.Parameters.Add("@BID1", SqlDbType.Char).Value = TextBox_Return_BookID.Text.Trim();
                    sqlconnectionIn.Open();
                    int result = Convert.ToInt32(commandIn.ExecuteScalar());
                    if (result > 0)
                    {
                        SqlDataReader dataReaderIn;
                        dataReaderIn = commandIn.ExecuteReader();
                        while (dataReaderIn.Read())
                        {
                            BorrowDate = dataReaderIn.GetDateTime(2).ToString().Trim();
                        }
                        sqlconnectionIn.Close();
                        commandIn.CommandText = "delete from Borrowing where UserID=@UserID2 and BID=@BID2";
                        commandIn.Parameters.Add("@UserID2", SqlDbType.Char).Value = TextBox_Return_ReaderID.Text.Trim();
                        commandIn.Parameters.Add("@BID2", SqlDbType.Char).Value = TextBox_Return_BookID.Text.Trim();
                        sqlconnectionIn.Open();
                        result = Convert.ToInt32(commandIn.ExecuteNonQuery());
                        if (result > 0)
                        {
                            sqlconnectionIn.Close();
                            commandIn.CommandText = "insert into Records(UserID,BID,BorrowDate,ReturnDate) values(@RUserID3,@RBID3,@BorrowDate,@ReturnDate)";
                            commandIn.Parameters.Add("@RUserID3", SqlDbType.Char).Value = TextBox_Return_ReaderID.Text.Trim();
                            commandIn.Parameters.Add("@RBID3", SqlDbType.Char).Value = TextBox_Return_BookID.Text.Trim();
                            commandIn.Parameters.Add("@BorrowDate", SqlDbType.Date).Value = BorrowDate;
                            commandIn.Parameters.Add("@ReturnDate", SqlDbType.Date).Value = ReturnDatePicker.Text.Trim();
                            sqlconnectionIn.Open();
                            result = Convert.ToInt32(commandIn.ExecuteNonQuery());
                            if (result > 0)
                            {
                                UpdateNumber();
                                UpdateReturnGridViewOut();
                                UpdateReturnGridViewIn();
                                MessageBox.Show("归还成功!");
                            }
                            else
                            {
                                MessageBox.Show("数据库服务出错!", "提示");
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("数据库服务出错!", "提示");
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("没有找到此书的借阅记录!", "提示");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("请输入用户ID和书本ID!", "提示");
                    sqlconnectionIn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (sqlconnectionIn.State == ConnectionState.Open)
                {
                    sqlconnectionIn.Close();
                }
            }
        }

        private void Btn_Return_Reset_Click(object sender, EventArgs e)
        {
            TextBox_Return_ReaderID.Text = "";
            TextBox_Return_ReaderPassword.Text = "";
            Label_ReaderName.Text = "***";
            Label_ReaderType.Text = "教师/学生";
            Label_ReaderFine.Text = "￥0.00";
            TextBox_Return_BookID.Text = "";
            Label_BookName.Text = "***";
            Label_BookAuthor.Text = "***";
            Label_BookType.Text = "***";
            Label_BookPublish.Text = "***";
            Label_BookPrice.Text = "￥0.00";
            Label_BookNumber.Text = "***";
        }
    }
}
