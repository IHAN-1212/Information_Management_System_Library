
namespace 图书馆管理系统
{
    partial class Function_AddAdmin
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
            this.Btn_AddAdminExit = new System.Windows.Forms.Button();
            this.Btn_AddAdmin = new System.Windows.Forms.Button();
            this.AdminType = new System.Windows.Forms.ComboBox();
            this.管理员类型 = new System.Windows.Forms.Label();
            this.CheckBox_AddShowPassword = new System.Windows.Forms.CheckBox();
            this.TextBox_AddAgainPassword = new System.Windows.Forms.TextBox();
            this.确认密码 = new System.Windows.Forms.Label();
            this.TextBox_AddPassword = new System.Windows.Forms.TextBox();
            this.密码 = new System.Windows.Forms.Label();
            this.TextBox_AddID = new System.Windows.Forms.TextBox();
            this.用户名ID = new System.Windows.Forms.Label();
            this.添加管理员账户 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Btn_AddAdminExit
            // 
            this.Btn_AddAdminExit.AutoSize = true;
            this.Btn_AddAdminExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddAdminExit.Location = new System.Drawing.Point(187, 216);
            this.Btn_AddAdminExit.Name = "Btn_AddAdminExit";
            this.Btn_AddAdminExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddAdminExit.TabIndex = 21;
            this.Btn_AddAdminExit.Text = "退出";
            this.Btn_AddAdminExit.UseVisualStyleBackColor = true;
            this.Btn_AddAdminExit.Click += new System.EventHandler(this.Btn_AddAdminExit_Click);
            // 
            // Btn_AddAdmin
            // 
            this.Btn_AddAdmin.AutoSize = true;
            this.Btn_AddAdmin.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddAdmin.Location = new System.Drawing.Point(78, 216);
            this.Btn_AddAdmin.Name = "Btn_AddAdmin";
            this.Btn_AddAdmin.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddAdmin.TabIndex = 20;
            this.Btn_AddAdmin.Text = "添加";
            this.Btn_AddAdmin.UseVisualStyleBackColor = true;
            this.Btn_AddAdmin.Click += new System.EventHandler(this.Btn_AddAdmin_Click);
            // 
            // AdminType
            // 
            this.AdminType.FormattingEnabled = true;
            this.AdminType.Items.AddRange(new object[] {
            "Top",
            "Low"});
            this.AdminType.Location = new System.Drawing.Point(123, 160);
            this.AdminType.Name = "AdminType";
            this.AdminType.Size = new System.Drawing.Size(121, 23);
            this.AdminType.TabIndex = 19;
            // 
            // 管理员类型
            // 
            this.管理员类型.AutoSize = true;
            this.管理员类型.Location = new System.Drawing.Point(27, 163);
            this.管理员类型.Name = "管理员类型";
            this.管理员类型.Size = new System.Drawing.Size(90, 15);
            this.管理员类型.TabIndex = 18;
            this.管理员类型.Text = "管理员类型:";
            // 
            // CheckBox_AddShowPassword
            // 
            this.CheckBox_AddShowPassword.AutoSize = true;
            this.CheckBox_AddShowPassword.Location = new System.Drawing.Point(313, 104);
            this.CheckBox_AddShowPassword.Name = "CheckBox_AddShowPassword";
            this.CheckBox_AddShowPassword.Size = new System.Drawing.Size(89, 19);
            this.CheckBox_AddShowPassword.TabIndex = 17;
            this.CheckBox_AddShowPassword.Text = "显示密码";
            this.CheckBox_AddShowPassword.UseVisualStyleBackColor = true;
            this.CheckBox_AddShowPassword.CheckedChanged += new System.EventHandler(this.CheckBox_AddShowPassword_CheckedChanged);
            // 
            // TextBox_AddAgainPassword
            // 
            this.TextBox_AddAgainPassword.Location = new System.Drawing.Point(123, 129);
            this.TextBox_AddAgainPassword.Name = "TextBox_AddAgainPassword";
            this.TextBox_AddAgainPassword.PasswordChar = '*';
            this.TextBox_AddAgainPassword.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddAgainPassword.TabIndex = 16;
            // 
            // 确认密码
            // 
            this.确认密码.AutoSize = true;
            this.确认密码.Location = new System.Drawing.Point(42, 132);
            this.确认密码.Name = "确认密码";
            this.确认密码.Size = new System.Drawing.Size(75, 15);
            this.确认密码.TabIndex = 15;
            this.确认密码.Text = "确认密码:";
            // 
            // TextBox_AddPassword
            // 
            this.TextBox_AddPassword.Location = new System.Drawing.Point(123, 98);
            this.TextBox_AddPassword.Name = "TextBox_AddPassword";
            this.TextBox_AddPassword.PasswordChar = '*';
            this.TextBox_AddPassword.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddPassword.TabIndex = 14;
            // 
            // 密码
            // 
            this.密码.AutoSize = true;
            this.密码.Location = new System.Drawing.Point(72, 101);
            this.密码.Name = "密码";
            this.密码.Size = new System.Drawing.Size(45, 15);
            this.密码.TabIndex = 13;
            this.密码.Text = "密码:";
            // 
            // TextBox_AddID
            // 
            this.TextBox_AddID.Location = new System.Drawing.Point(123, 67);
            this.TextBox_AddID.Name = "TextBox_AddID";
            this.TextBox_AddID.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddID.TabIndex = 12;
            // 
            // 用户名ID
            // 
            this.用户名ID.AutoSize = true;
            this.用户名ID.Location = new System.Drawing.Point(41, 70);
            this.用户名ID.Name = "用户名ID";
            this.用户名ID.Size = new System.Drawing.Size(76, 15);
            this.用户名ID.TabIndex = 11;
            this.用户名ID.Text = "用户名ID:";
            // 
            // 添加管理员账户
            // 
            this.添加管理员账户.AutoSize = true;
            this.添加管理员账户.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.添加管理员账户.Location = new System.Drawing.Point(94, 26);
            this.添加管理员账户.Name = "添加管理员账户";
            this.添加管理员账户.Size = new System.Drawing.Size(180, 25);
            this.添加管理员账户.TabIndex = 22;
            this.添加管理员账户.Text = "添加管理员账户";
            // 
            // Function_AddAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 283);
            this.Controls.Add(this.添加管理员账户);
            this.Controls.Add(this.Btn_AddAdminExit);
            this.Controls.Add(this.Btn_AddAdmin);
            this.Controls.Add(this.AdminType);
            this.Controls.Add(this.管理员类型);
            this.Controls.Add(this.CheckBox_AddShowPassword);
            this.Controls.Add(this.TextBox_AddAgainPassword);
            this.Controls.Add(this.确认密码);
            this.Controls.Add(this.TextBox_AddPassword);
            this.Controls.Add(this.密码);
            this.Controls.Add(this.TextBox_AddID);
            this.Controls.Add(this.用户名ID);
            this.Name = "Function_AddAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Function_AddAdmin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_AddAdminExit;
        private System.Windows.Forms.Button Btn_AddAdmin;
        private System.Windows.Forms.ComboBox AdminType;
        private System.Windows.Forms.Label 管理员类型;
        private System.Windows.Forms.CheckBox CheckBox_AddShowPassword;
        private System.Windows.Forms.TextBox TextBox_AddAgainPassword;
        private System.Windows.Forms.Label 确认密码;
        private System.Windows.Forms.TextBox TextBox_AddPassword;
        private System.Windows.Forms.Label 密码;
        private System.Windows.Forms.TextBox TextBox_AddID;
        private System.Windows.Forms.Label 用户名ID;
        private System.Windows.Forms.Label 添加管理员账户;
    }
}