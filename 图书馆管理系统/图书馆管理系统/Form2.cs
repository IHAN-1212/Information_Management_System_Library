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
    public partial class FormOperation : Form
    {
        public FormOperation()
        {
            InitializeComponent();
        }

        private void FormOperation_Load(object sender, EventArgs e)
        {
            
            if (FormLogin.LoginType == true) 
            {
                LoginPermission.Text = "管理员权限";
                系统管理ToolStripMenuItem.Visible = true;
                图书管理ToolStripMenuItem.Visible = true;
                读者管理ToolStripMenuItem.Visible = true;
                借还管理ToolStripMenuItem.Visible = true;
                用户登录ToolStripMenuItem.Visible = false;
            }
            else if (FormLogin.LoginType == false)
            {
                LoginPermission.Text = "用户权限";
                系统管理ToolStripMenuItem.Visible = false;
                图书管理ToolStripMenuItem.Visible = false;
                读者管理ToolStripMenuItem.Visible = false;
                借还管理ToolStripMenuItem.Visible = false;
                用户登录ToolStripMenuItem.Visible = true;

            }
            LoginName.Text = FormLogin.LoginID;
            LoginDateTime.Text = DateTime.Now.ToString();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            FormNowTime.Text = DateTime.Now.ToString();
        }

        private void FormOperation_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        public void 注销登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }

        private void 添加管理员用户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_AddAdmin function_AddAdmin = new Function_AddAdmin();
            function_AddAdmin.MdiParent = this;
            function_AddAdmin.WindowState = FormWindowState.Maximized;
            function_AddAdmin.Show();
        }

        private void 浏览管理员用户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_BrowseAdmin function_BrowseAdmin = new Function_BrowseAdmin();
            function_BrowseAdmin.MdiParent = this;
            function_BrowseAdmin.WindowState = FormWindowState.Maximized;
            function_BrowseAdmin.Show();
        }

        private void 添加读者用户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_AddUsers function_AddUsers = new Function_AddUsers();
            function_AddUsers.MdiParent = this;
            function_AddUsers.WindowState = FormWindowState.Maximized;
            function_AddUsers.Show();
        }

        private void 浏览读者用户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_BrowseUsers function_BrowseUsers = new Function_BrowseUsers();
            function_BrowseUsers.MdiParent = this;
            function_BrowseUsers.WindowState = FormWindowState.Maximized;
            function_BrowseUsers.Show();
        }

        private void 修改密码ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_ModifyUsersPassword function_ModifyUsersPassword = new Function_ModifyUsersPassword();
            function_ModifyUsersPassword.MdiParent = this;
            function_ModifyUsersPassword.WindowState = FormWindowState.Maximized;
            function_ModifyUsersPassword.Show();
        }

        private void 借书管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookBorrowingManagement bookBorrowingManagement = new BookBorrowingManagement();
            bookBorrowingManagement.MdiParent = this;
            bookBorrowingManagement.WindowState = FormWindowState.Maximized;
            bookBorrowingManagement.Show();
        }

        private void 还书管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookReturnManagement bookReturnManagement = new BookReturnManagement();
            bookReturnManagement.MdiParent = this;
            bookReturnManagement.WindowState = FormWindowState.Maximized;
            bookReturnManagement.Show();
        }

        private void 图书查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBooks searchBooks = new SearchBooks();
            searchBooks.MdiParent = this;
            searchBooks.WindowState = FormWindowState.Maximized;
            searchBooks.Show();
        }

        private void 借阅查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBorrow searchBorrow = new SearchBorrow();
            searchBorrow.MdiParent = this;
            searchBorrow.WindowState = FormWindowState.Maximized;
            searchBorrow.Show();
        }

        private void 浏览身份信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_BrowseIdentify function_BrowseIdentify = new Function_BrowseIdentify();
            function_BrowseIdentify.MdiParent = this;
            function_BrowseIdentify.WindowState = FormWindowState.Maximized;
            function_BrowseIdentify.Show();
        }

        private void 浏览图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_BrowseBooks function_BrowseBooks = new Function_BrowseBooks();
            function_BrowseBooks.MdiParent = this;
            function_BrowseBooks.WindowState = FormWindowState.Maximized;
            function_BrowseBooks.Show();
        }

        private void 添加图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Function_AddBooks function_AddBooks = new Function_AddBooks();
            function_AddBooks.MdiParent = this;
            function_AddBooks.WindowState = FormWindowState.Maximized;
            function_AddBooks.Show();
        }

        private void 帮助ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("作者:\t1931170655\t林裕涵\n图书管理系统期末作业设计", "关于图书管理系统");
        }
    }
}
