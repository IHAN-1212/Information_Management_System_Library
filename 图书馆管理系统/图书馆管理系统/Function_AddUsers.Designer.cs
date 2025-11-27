
namespace 图书馆管理系统
{
    partial class Function_AddUsers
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
            this.添加读者账户 = new System.Windows.Forms.Label();
            this.用户名ID = new System.Windows.Forms.Label();
            this.TextBox_AddID = new System.Windows.Forms.TextBox();
            this.密码 = new System.Windows.Forms.Label();
            this.TextBox_AddPassword = new System.Windows.Forms.TextBox();
            this.确认密码 = new System.Windows.Forms.Label();
            this.TextBox_AddAgainPassword = new System.Windows.Forms.TextBox();
            this.CheckBox_AddShowPassword = new System.Windows.Forms.CheckBox();
            this.读者类型 = new System.Windows.Forms.Label();
            this.UsersType = new System.Windows.Forms.ComboBox();
            this.Btn_AddUsers = new System.Windows.Forms.Button();
            this.Btn_AddUsersExit = new System.Windows.Forms.Button();
            this.TextBox_UsersName = new System.Windows.Forms.TextBox();
            this.姓名 = new System.Windows.Forms.Label();
            this.TextBox_UsersAddress = new System.Windows.Forms.TextBox();
            this.地址 = new System.Windows.Forms.Label();
            this.TextBox_UsersTEL = new System.Windows.Forms.TextBox();
            this.联系方式 = new System.Windows.Forms.Label();
            this.用户个人信息 = new System.Windows.Forms.GroupBox();
            this.用户个人信息.SuspendLayout();
            this.SuspendLayout();
            // 
            // 添加读者账户
            // 
            this.添加读者账户.AutoSize = true;
            this.添加读者账户.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.添加读者账户.Location = new System.Drawing.Point(116, 9);
            this.添加读者账户.Name = "添加读者账户";
            this.添加读者账户.Size = new System.Drawing.Size(156, 25);
            this.添加读者账户.TabIndex = 34;
            this.添加读者账户.Text = "添加读者账户";
            // 
            // 用户名ID
            // 
            this.用户名ID.AutoSize = true;
            this.用户名ID.Location = new System.Drawing.Point(29, 53);
            this.用户名ID.Name = "用户名ID";
            this.用户名ID.Size = new System.Drawing.Size(76, 15);
            this.用户名ID.TabIndex = 23;
            this.用户名ID.Text = "用户名ID:";
            // 
            // TextBox_AddID
            // 
            this.TextBox_AddID.Location = new System.Drawing.Point(111, 50);
            this.TextBox_AddID.Name = "TextBox_AddID";
            this.TextBox_AddID.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddID.TabIndex = 24;
            // 
            // 密码
            // 
            this.密码.AutoSize = true;
            this.密码.Location = new System.Drawing.Point(60, 84);
            this.密码.Name = "密码";
            this.密码.Size = new System.Drawing.Size(45, 15);
            this.密码.TabIndex = 25;
            this.密码.Text = "密码:";
            // 
            // TextBox_AddPassword
            // 
            this.TextBox_AddPassword.Location = new System.Drawing.Point(111, 81);
            this.TextBox_AddPassword.Name = "TextBox_AddPassword";
            this.TextBox_AddPassword.PasswordChar = '*';
            this.TextBox_AddPassword.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddPassword.TabIndex = 26;
            // 
            // 确认密码
            // 
            this.确认密码.AutoSize = true;
            this.确认密码.Location = new System.Drawing.Point(30, 115);
            this.确认密码.Name = "确认密码";
            this.确认密码.Size = new System.Drawing.Size(75, 15);
            this.确认密码.TabIndex = 27;
            this.确认密码.Text = "确认密码:";
            // 
            // TextBox_AddAgainPassword
            // 
            this.TextBox_AddAgainPassword.Location = new System.Drawing.Point(111, 112);
            this.TextBox_AddAgainPassword.Name = "TextBox_AddAgainPassword";
            this.TextBox_AddAgainPassword.PasswordChar = '*';
            this.TextBox_AddAgainPassword.Size = new System.Drawing.Size(184, 25);
            this.TextBox_AddAgainPassword.TabIndex = 28;
            // 
            // CheckBox_AddShowPassword
            // 
            this.CheckBox_AddShowPassword.AutoSize = true;
            this.CheckBox_AddShowPassword.Location = new System.Drawing.Point(301, 87);
            this.CheckBox_AddShowPassword.Name = "CheckBox_AddShowPassword";
            this.CheckBox_AddShowPassword.Size = new System.Drawing.Size(89, 19);
            this.CheckBox_AddShowPassword.TabIndex = 29;
            this.CheckBox_AddShowPassword.Text = "显示密码";
            this.CheckBox_AddShowPassword.UseVisualStyleBackColor = true;
            this.CheckBox_AddShowPassword.CheckedChanged += new System.EventHandler(this.CheckBox_AddShowPassword_CheckedChanged);
            // 
            // 读者类型
            // 
            this.读者类型.AutoSize = true;
            this.读者类型.Location = new System.Drawing.Point(29, 146);
            this.读者类型.Name = "读者类型";
            this.读者类型.Size = new System.Drawing.Size(75, 15);
            this.读者类型.TabIndex = 30;
            this.读者类型.Text = "读者类型:";
            // 
            // UsersType
            // 
            this.UsersType.FormattingEnabled = true;
            this.UsersType.Items.AddRange(new object[] {
            "学生",
            "教师"});
            this.UsersType.Location = new System.Drawing.Point(111, 143);
            this.UsersType.Name = "UsersType";
            this.UsersType.Size = new System.Drawing.Size(121, 23);
            this.UsersType.TabIndex = 31;
            // 
            // Btn_AddUsers
            // 
            this.Btn_AddUsers.AutoSize = true;
            this.Btn_AddUsers.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddUsers.Location = new System.Drawing.Point(87, 407);
            this.Btn_AddUsers.Name = "Btn_AddUsers";
            this.Btn_AddUsers.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddUsers.TabIndex = 32;
            this.Btn_AddUsers.Text = "添加";
            this.Btn_AddUsers.UseVisualStyleBackColor = true;
            this.Btn_AddUsers.Click += new System.EventHandler(this.Btn_AddUsers_Click);
            // 
            // Btn_AddUsersExit
            // 
            this.Btn_AddUsersExit.AutoSize = true;
            this.Btn_AddUsersExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddUsersExit.Location = new System.Drawing.Point(196, 407);
            this.Btn_AddUsersExit.Name = "Btn_AddUsersExit";
            this.Btn_AddUsersExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddUsersExit.TabIndex = 33;
            this.Btn_AddUsersExit.Text = "退出";
            this.Btn_AddUsersExit.UseVisualStyleBackColor = true;
            this.Btn_AddUsersExit.Click += new System.EventHandler(this.Btn_AddUsersExit_Click);
            // 
            // TextBox_UsersName
            // 
            this.TextBox_UsersName.Location = new System.Drawing.Point(88, 31);
            this.TextBox_UsersName.Name = "TextBox_UsersName";
            this.TextBox_UsersName.Size = new System.Drawing.Size(184, 25);
            this.TextBox_UsersName.TabIndex = 36;
            // 
            // 姓名
            // 
            this.姓名.AutoSize = true;
            this.姓名.Location = new System.Drawing.Point(37, 34);
            this.姓名.Name = "姓名";
            this.姓名.Size = new System.Drawing.Size(45, 15);
            this.姓名.TabIndex = 35;
            this.姓名.Text = "姓名:";
            // 
            // TextBox_UsersAddress
            // 
            this.TextBox_UsersAddress.Location = new System.Drawing.Point(88, 93);
            this.TextBox_UsersAddress.Multiline = true;
            this.TextBox_UsersAddress.Name = "TextBox_UsersAddress";
            this.TextBox_UsersAddress.Size = new System.Drawing.Size(269, 95);
            this.TextBox_UsersAddress.TabIndex = 38;
            // 
            // 地址
            // 
            this.地址.AutoSize = true;
            this.地址.Location = new System.Drawing.Point(37, 96);
            this.地址.Name = "地址";
            this.地址.Size = new System.Drawing.Size(45, 15);
            this.地址.TabIndex = 37;
            this.地址.Text = "地址:";
            // 
            // TextBox_UsersTEL
            // 
            this.TextBox_UsersTEL.Location = new System.Drawing.Point(88, 62);
            this.TextBox_UsersTEL.Name = "TextBox_UsersTEL";
            this.TextBox_UsersTEL.Size = new System.Drawing.Size(184, 25);
            this.TextBox_UsersTEL.TabIndex = 40;
            // 
            // 联系方式
            // 
            this.联系方式.AutoSize = true;
            this.联系方式.Location = new System.Drawing.Point(7, 65);
            this.联系方式.Name = "联系方式";
            this.联系方式.Size = new System.Drawing.Size(75, 15);
            this.联系方式.TabIndex = 39;
            this.联系方式.Text = "联系方式:";
            // 
            // 用户个人信息
            // 
            this.用户个人信息.Controls.Add(this.姓名);
            this.用户个人信息.Controls.Add(this.地址);
            this.用户个人信息.Controls.Add(this.联系方式);
            this.用户个人信息.Controls.Add(this.TextBox_UsersTEL);
            this.用户个人信息.Controls.Add(this.TextBox_UsersAddress);
            this.用户个人信息.Controls.Add(this.TextBox_UsersName);
            this.用户个人信息.Location = new System.Drawing.Point(33, 172);
            this.用户个人信息.Name = "用户个人信息";
            this.用户个人信息.Size = new System.Drawing.Size(383, 205);
            this.用户个人信息.TabIndex = 41;
            this.用户个人信息.TabStop = false;
            this.用户个人信息.Text = "用户个人信息";
            // 
            // Function_AddUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 450);
            this.Controls.Add(this.用户个人信息);
            this.Controls.Add(this.添加读者账户);
            this.Controls.Add(this.Btn_AddUsersExit);
            this.Controls.Add(this.Btn_AddUsers);
            this.Controls.Add(this.UsersType);
            this.Controls.Add(this.读者类型);
            this.Controls.Add(this.CheckBox_AddShowPassword);
            this.Controls.Add(this.TextBox_AddAgainPassword);
            this.Controls.Add(this.确认密码);
            this.Controls.Add(this.TextBox_AddPassword);
            this.Controls.Add(this.密码);
            this.Controls.Add(this.TextBox_AddID);
            this.Controls.Add(this.用户名ID);
            this.Name = "Function_AddUsers";
            this.Text = "Function_AddUsers";
            this.用户个人信息.ResumeLayout(false);
            this.用户个人信息.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label 添加读者账户;
        private System.Windows.Forms.Label 用户名ID;
        private System.Windows.Forms.TextBox TextBox_AddID;
        private System.Windows.Forms.Label 密码;
        private System.Windows.Forms.TextBox TextBox_AddPassword;
        private System.Windows.Forms.Label 确认密码;
        private System.Windows.Forms.TextBox TextBox_AddAgainPassword;
        private System.Windows.Forms.CheckBox CheckBox_AddShowPassword;
        private System.Windows.Forms.Label 读者类型;
        private System.Windows.Forms.ComboBox UsersType;
        private System.Windows.Forms.Button Btn_AddUsers;
        private System.Windows.Forms.Button Btn_AddUsersExit;
        private System.Windows.Forms.TextBox TextBox_UsersName;
        private System.Windows.Forms.Label 姓名;
        private System.Windows.Forms.TextBox TextBox_UsersAddress;
        private System.Windows.Forms.Label 地址;
        private System.Windows.Forms.TextBox TextBox_UsersTEL;
        private System.Windows.Forms.Label 联系方式;
        private System.Windows.Forms.GroupBox 用户个人信息;
    }
}