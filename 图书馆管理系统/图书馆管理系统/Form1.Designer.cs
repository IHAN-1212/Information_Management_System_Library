
namespace 图书馆管理系统
{
    partial class FormLogin
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.图书馆管理系统 = new System.Windows.Forms.Label();
            this.权限选择 = new System.Windows.Forms.GroupBox();
            this.RadioBtn_UserLogin = new System.Windows.Forms.RadioButton();
            this.RadioBtn_AdminLogin = new System.Windows.Forms.RadioButton();
            this.用户名 = new System.Windows.Forms.Label();
            this.TextBox_LoginID = new System.Windows.Forms.TextBox();
            this.TextBox_LoginPassword = new System.Windows.Forms.TextBox();
            this.密码 = new System.Windows.Forms.Label();
            this.Btn_Login = new System.Windows.Forms.Button();
            this.Check_ShowPassword = new System.Windows.Forms.CheckBox();
            this.权限选择.SuspendLayout();
            this.SuspendLayout();
            // 
            // 图书馆管理系统
            // 
            this.图书馆管理系统.AutoSize = true;
            this.图书馆管理系统.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.图书馆管理系统.ForeColor = System.Drawing.Color.Teal;
            this.图书馆管理系统.Location = new System.Drawing.Point(12, 9);
            this.图书馆管理系统.Name = "图书馆管理系统";
            this.图书馆管理系统.Size = new System.Drawing.Size(180, 25);
            this.图书馆管理系统.TabIndex = 0;
            this.图书馆管理系统.Text = "图书馆管理系统";
            // 
            // 权限选择
            // 
            this.权限选择.Controls.Add(this.RadioBtn_UserLogin);
            this.权限选择.Controls.Add(this.RadioBtn_AdminLogin);
            this.权限选择.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.权限选择.Location = new System.Drawing.Point(12, 37);
            this.权限选择.Name = "权限选择";
            this.权限选择.Size = new System.Drawing.Size(433, 66);
            this.权限选择.TabIndex = 1;
            this.权限选择.TabStop = false;
            this.权限选择.Text = "权限选择";
            // 
            // RadioBtn_UserLogin
            // 
            this.RadioBtn_UserLogin.AutoSize = true;
            this.RadioBtn_UserLogin.Location = new System.Drawing.Point(230, 24);
            this.RadioBtn_UserLogin.Name = "RadioBtn_UserLogin";
            this.RadioBtn_UserLogin.Size = new System.Drawing.Size(106, 23);
            this.RadioBtn_UserLogin.TabIndex = 1;
            this.RadioBtn_UserLogin.TabStop = true;
            this.RadioBtn_UserLogin.Text = "用户权限";
            this.RadioBtn_UserLogin.UseVisualStyleBackColor = true;
            // 
            // RadioBtn_AdminLogin
            // 
            this.RadioBtn_AdminLogin.AutoSize = true;
            this.RadioBtn_AdminLogin.Location = new System.Drawing.Point(77, 24);
            this.RadioBtn_AdminLogin.Name = "RadioBtn_AdminLogin";
            this.RadioBtn_AdminLogin.Size = new System.Drawing.Size(125, 23);
            this.RadioBtn_AdminLogin.TabIndex = 0;
            this.RadioBtn_AdminLogin.TabStop = true;
            this.RadioBtn_AdminLogin.Text = "管理员权限";
            this.RadioBtn_AdminLogin.UseVisualStyleBackColor = true;
            // 
            // 用户名
            // 
            this.用户名.AutoSize = true;
            this.用户名.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.用户名.Location = new System.Drawing.Point(14, 129);
            this.用户名.Name = "用户名";
            this.用户名.Size = new System.Drawing.Size(76, 19);
            this.用户名.TabIndex = 2;
            this.用户名.Text = "用户名:";
            // 
            // TextBox_LoginID
            // 
            this.TextBox_LoginID.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_LoginID.Location = new System.Drawing.Point(96, 126);
            this.TextBox_LoginID.Name = "TextBox_LoginID";
            this.TextBox_LoginID.Size = new System.Drawing.Size(234, 28);
            this.TextBox_LoginID.TabIndex = 3;
            // 
            // TextBox_LoginPassword
            // 
            this.TextBox_LoginPassword.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TextBox_LoginPassword.Location = new System.Drawing.Point(96, 172);
            this.TextBox_LoginPassword.Name = "TextBox_LoginPassword";
            this.TextBox_LoginPassword.PasswordChar = '*';
            this.TextBox_LoginPassword.Size = new System.Drawing.Size(234, 28);
            this.TextBox_LoginPassword.TabIndex = 5;
            // 
            // 密码
            // 
            this.密码.AutoSize = true;
            this.密码.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.密码.Location = new System.Drawing.Point(33, 175);
            this.密码.Name = "密码";
            this.密码.Size = new System.Drawing.Size(57, 19);
            this.密码.TabIndex = 4;
            this.密码.Text = "密码:";
            // 
            // Btn_Login
            // 
            this.Btn_Login.AutoSize = true;
            this.Btn_Login.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_Login.ForeColor = System.Drawing.Color.Teal;
            this.Btn_Login.Location = new System.Drawing.Point(242, 237);
            this.Btn_Login.Name = "Btn_Login";
            this.Btn_Login.Size = new System.Drawing.Size(75, 35);
            this.Btn_Login.TabIndex = 6;
            this.Btn_Login.Text = "登录";
            this.Btn_Login.UseVisualStyleBackColor = true;
            this.Btn_Login.Click += new System.EventHandler(this.Btn_Login_Click);
            // 
            // Check_ShowPassword
            // 
            this.Check_ShowPassword.AutoSize = true;
            this.Check_ShowPassword.Location = new System.Drawing.Point(96, 206);
            this.Check_ShowPassword.Name = "Check_ShowPassword";
            this.Check_ShowPassword.Size = new System.Drawing.Size(89, 19);
            this.Check_ShowPassword.TabIndex = 7;
            this.Check_ShowPassword.Text = "显示密码";
            this.Check_ShowPassword.UseVisualStyleBackColor = true;
            this.Check_ShowPassword.CheckedChanged += new System.EventHandler(this.Check_ShowPassword_CheckedChanged);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 450);
            this.Controls.Add(this.Check_ShowPassword);
            this.Controls.Add(this.Btn_Login);
            this.Controls.Add(this.TextBox_LoginPassword);
            this.Controls.Add(this.密码);
            this.Controls.Add(this.TextBox_LoginID);
            this.Controls.Add(this.用户名);
            this.Controls.Add(this.权限选择);
            this.Controls.Add(this.图书馆管理系统);
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "图书馆管理系统_登录界面";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormLogin_FormClosed);
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.权限选择.ResumeLayout(false);
            this.权限选择.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label 图书馆管理系统;
        private System.Windows.Forms.GroupBox 权限选择;
        public System.Windows.Forms.RadioButton RadioBtn_UserLogin;
        public System.Windows.Forms.RadioButton RadioBtn_AdminLogin;
        private System.Windows.Forms.Label 用户名;
        public System.Windows.Forms.TextBox TextBox_LoginID;
        public System.Windows.Forms.TextBox TextBox_LoginPassword;
        private System.Windows.Forms.Label 密码;
        public System.Windows.Forms.Button Btn_Login;
        private System.Windows.Forms.CheckBox Check_ShowPassword;
    }
}

