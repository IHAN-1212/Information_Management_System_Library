
namespace 图书馆管理系统
{
    partial class FormOperation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.系统管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.添加管理员用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.浏览管理员用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.图书管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.添加图书ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.浏览图书ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.读者管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.添加读者用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.浏览读者用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.浏览身份信息ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.借还管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.借书管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.还书管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查询管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.图书查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.借阅查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.用户登录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.修改密码ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.帮助ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.注销登录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.登录权限 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LoginPermission = new System.Windows.Forms.ToolStripStatusLabel();
            this.登录用户 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LoginName = new System.Windows.Forms.ToolStripStatusLabel();
            this.登录时间 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LoginDateTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.现在时间 = new System.Windows.Forms.ToolStripStatusLabel();
            this.FormNowTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.系统管理ToolStripMenuItem,
            this.图书管理ToolStripMenuItem,
            this.读者管理ToolStripMenuItem,
            this.借还管理ToolStripMenuItem,
            this.查询管理ToolStripMenuItem,
            this.用户登录ToolStripMenuItem,
            this.帮助ToolStripMenuItem,
            this.注销登录ToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1262, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // 系统管理ToolStripMenuItem
            // 
            this.系统管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.添加管理员用户ToolStripMenuItem,
            this.浏览管理员用户ToolStripMenuItem});
            this.系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            this.系统管理ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.系统管理ToolStripMenuItem.Text = "系统管理";
            // 
            // 添加管理员用户ToolStripMenuItem
            // 
            this.添加管理员用户ToolStripMenuItem.Name = "添加管理员用户ToolStripMenuItem";
            this.添加管理员用户ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.添加管理员用户ToolStripMenuItem.Text = "添加管理员用户";
            this.添加管理员用户ToolStripMenuItem.Click += new System.EventHandler(this.添加管理员用户ToolStripMenuItem_Click);
            // 
            // 浏览管理员用户ToolStripMenuItem
            // 
            this.浏览管理员用户ToolStripMenuItem.Name = "浏览管理员用户ToolStripMenuItem";
            this.浏览管理员用户ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.浏览管理员用户ToolStripMenuItem.Text = "浏览管理员用户";
            this.浏览管理员用户ToolStripMenuItem.Click += new System.EventHandler(this.浏览管理员用户ToolStripMenuItem_Click);
            // 
            // 图书管理ToolStripMenuItem
            // 
            this.图书管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.添加图书ToolStripMenuItem,
            this.浏览图书ToolStripMenuItem});
            this.图书管理ToolStripMenuItem.Name = "图书管理ToolStripMenuItem";
            this.图书管理ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.图书管理ToolStripMenuItem.Text = "图书管理";
            // 
            // 添加图书ToolStripMenuItem
            // 
            this.添加图书ToolStripMenuItem.Name = "添加图书ToolStripMenuItem";
            this.添加图书ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.添加图书ToolStripMenuItem.Text = "添加图书";
            this.添加图书ToolStripMenuItem.Click += new System.EventHandler(this.添加图书ToolStripMenuItem_Click);
            // 
            // 浏览图书ToolStripMenuItem
            // 
            this.浏览图书ToolStripMenuItem.Name = "浏览图书ToolStripMenuItem";
            this.浏览图书ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.浏览图书ToolStripMenuItem.Text = "浏览图书";
            this.浏览图书ToolStripMenuItem.Click += new System.EventHandler(this.浏览图书ToolStripMenuItem_Click);
            // 
            // 读者管理ToolStripMenuItem
            // 
            this.读者管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.添加读者用户ToolStripMenuItem,
            this.浏览读者用户ToolStripMenuItem,
            this.浏览身份信息ToolStripMenuItem});
            this.读者管理ToolStripMenuItem.Name = "读者管理ToolStripMenuItem";
            this.读者管理ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.读者管理ToolStripMenuItem.Text = "读者管理";
            // 
            // 添加读者用户ToolStripMenuItem
            // 
            this.添加读者用户ToolStripMenuItem.Name = "添加读者用户ToolStripMenuItem";
            this.添加读者用户ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.添加读者用户ToolStripMenuItem.Text = "添加读者用户";
            this.添加读者用户ToolStripMenuItem.Click += new System.EventHandler(this.添加读者用户ToolStripMenuItem_Click);
            // 
            // 浏览读者用户ToolStripMenuItem
            // 
            this.浏览读者用户ToolStripMenuItem.Name = "浏览读者用户ToolStripMenuItem";
            this.浏览读者用户ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.浏览读者用户ToolStripMenuItem.Text = "浏览读者用户";
            this.浏览读者用户ToolStripMenuItem.Click += new System.EventHandler(this.浏览读者用户ToolStripMenuItem_Click);
            // 
            // 浏览身份信息ToolStripMenuItem
            // 
            this.浏览身份信息ToolStripMenuItem.Name = "浏览身份信息ToolStripMenuItem";
            this.浏览身份信息ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.浏览身份信息ToolStripMenuItem.Text = "浏览身份信息";
            this.浏览身份信息ToolStripMenuItem.Click += new System.EventHandler(this.浏览身份信息ToolStripMenuItem_Click);
            // 
            // 借还管理ToolStripMenuItem
            // 
            this.借还管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.借书管理ToolStripMenuItem,
            this.还书管理ToolStripMenuItem});
            this.借还管理ToolStripMenuItem.Name = "借还管理ToolStripMenuItem";
            this.借还管理ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.借还管理ToolStripMenuItem.Text = "借还管理";
            // 
            // 借书管理ToolStripMenuItem
            // 
            this.借书管理ToolStripMenuItem.Name = "借书管理ToolStripMenuItem";
            this.借书管理ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.借书管理ToolStripMenuItem.Text = "借书管理";
            this.借书管理ToolStripMenuItem.Click += new System.EventHandler(this.借书管理ToolStripMenuItem_Click);
            // 
            // 还书管理ToolStripMenuItem
            // 
            this.还书管理ToolStripMenuItem.Name = "还书管理ToolStripMenuItem";
            this.还书管理ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.还书管理ToolStripMenuItem.Text = "还书管理";
            this.还书管理ToolStripMenuItem.Click += new System.EventHandler(this.还书管理ToolStripMenuItem_Click);
            // 
            // 查询管理ToolStripMenuItem
            // 
            this.查询管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.图书查询ToolStripMenuItem,
            this.借阅查询ToolStripMenuItem});
            this.查询管理ToolStripMenuItem.Name = "查询管理ToolStripMenuItem";
            this.查询管理ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.查询管理ToolStripMenuItem.Text = "查询管理";
            // 
            // 图书查询ToolStripMenuItem
            // 
            this.图书查询ToolStripMenuItem.Name = "图书查询ToolStripMenuItem";
            this.图书查询ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.图书查询ToolStripMenuItem.Text = "图书查询";
            this.图书查询ToolStripMenuItem.Click += new System.EventHandler(this.图书查询ToolStripMenuItem_Click);
            // 
            // 借阅查询ToolStripMenuItem
            // 
            this.借阅查询ToolStripMenuItem.Name = "借阅查询ToolStripMenuItem";
            this.借阅查询ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.借阅查询ToolStripMenuItem.Text = "借阅查询";
            this.借阅查询ToolStripMenuItem.Click += new System.EventHandler(this.借阅查询ToolStripMenuItem_Click);
            // 
            // 用户登录ToolStripMenuItem
            // 
            this.用户登录ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.修改密码ToolStripMenuItem});
            this.用户登录ToolStripMenuItem.Name = "用户登录ToolStripMenuItem";
            this.用户登录ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.用户登录ToolStripMenuItem.Text = "用户登录";
            // 
            // 修改密码ToolStripMenuItem
            // 
            this.修改密码ToolStripMenuItem.Name = "修改密码ToolStripMenuItem";
            this.修改密码ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.修改密码ToolStripMenuItem.Text = "修改密码";
            this.修改密码ToolStripMenuItem.Click += new System.EventHandler(this.修改密码ToolStripMenuItem_Click);
            // 
            // 帮助ToolStripMenuItem
            // 
            this.帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            this.帮助ToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.帮助ToolStripMenuItem.Text = "帮助(&H)";
            this.帮助ToolStripMenuItem.Click += new System.EventHandler(this.帮助ToolStripMenuItem_Click);
            // 
            // 注销登录ToolStripMenuItem
            // 
            this.注销登录ToolStripMenuItem.Name = "注销登录ToolStripMenuItem";
            this.注销登录ToolStripMenuItem.Size = new System.Drawing.Size(101, 24);
            this.注销登录ToolStripMenuItem.Text = "注销登录(&E)";
            this.注销登录ToolStripMenuItem.Click += new System.EventHandler(this.注销登录ToolStripMenuItem_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.登录权限,
            this.LoginPermission,
            this.登录用户,
            this.LoginName,
            this.登录时间,
            this.LoginDateTime,
            this.现在时间,
            this.FormNowTime,
            this.toolStripStatusLabel1});
            this.statusStrip.Location = new System.Drawing.Point(0, 647);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1262, 26);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip1";
            // 
            // 登录权限
            // 
            this.登录权限.Name = "登录权限";
            this.登录权限.Size = new System.Drawing.Size(73, 20);
            this.登录权限.Text = "登录权限:";
            // 
            // LoginPermission
            // 
            this.LoginPermission.Name = "LoginPermission";
            this.LoginPermission.Size = new System.Drawing.Size(90, 20);
            this.LoginPermission.Text = "管理员/用户";
            // 
            // 登录用户
            // 
            this.登录用户.Name = "登录用户";
            this.登录用户.Size = new System.Drawing.Size(137, 20);
            this.登录用户.Text = "                登录用户:";
            // 
            // LoginName
            // 
            this.LoginName.Name = "LoginName";
            this.LoginName.Size = new System.Drawing.Size(96, 20);
            this.LoginName.Text = "Admin/User";
            // 
            // 登录时间
            // 
            this.登录时间.Name = "登录时间";
            this.登录时间.Size = new System.Drawing.Size(137, 20);
            this.登录时间.Text = "                登录时间:";
            // 
            // LoginDateTime
            // 
            this.LoginDateTime.Name = "LoginDateTime";
            this.LoginDateTime.Size = new System.Drawing.Size(159, 20);
            this.LoginDateTime.Text = "2020-01-01 00:00:00";
            // 
            // 现在时间
            // 
            this.现在时间.Name = "现在时间";
            this.现在时间.Size = new System.Drawing.Size(137, 20);
            this.现在时间.Text = "                现在时间:";
            // 
            // FormNowTime
            // 
            this.FormNowTime.Name = "FormNowTime";
            this.FormNowTime.Size = new System.Drawing.Size(159, 20);
            this.FormNowTime.Text = "2020-01-01 00:00:00";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(237, 20);
            this.toolStripStatusLabel1.Text = "                作者:193117055 林裕涵";
            // 
            // timer
            // 
            this.timer.Enabled = true;
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // FormOperation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "FormOperation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "图书馆管理系统_操作界面";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormOperation_FormClosed);
            this.Load += new System.EventHandler(this.FormOperation_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel 登录权限;
        private System.Windows.Forms.ToolStripStatusLabel LoginPermission;
        private System.Windows.Forms.ToolStripStatusLabel 登录时间;
        private System.Windows.Forms.ToolStripStatusLabel LoginDateTime;
        private System.Windows.Forms.ToolStripStatusLabel 现在时间;
        private System.Windows.Forms.ToolStripStatusLabel FormNowTime;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ToolStripMenuItem 系统管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 图书管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 浏览图书ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 读者管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 借还管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 借书管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 还书管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查询管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 图书查询ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 借阅查询ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 用户登录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 修改密码ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 帮助ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 添加管理员用户ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 浏览管理员用户ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem 注销登录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel 登录用户;
        private System.Windows.Forms.ToolStripStatusLabel LoginName;
        private System.Windows.Forms.ToolStripMenuItem 添加读者用户ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 浏览读者用户ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 浏览身份信息ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 添加图书ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    }
}