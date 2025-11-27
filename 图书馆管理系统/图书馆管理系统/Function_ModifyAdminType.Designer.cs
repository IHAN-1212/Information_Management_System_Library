
namespace 图书馆管理系统
{
    partial class Function_ModifyAdminType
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
            this.修改管理员类型 = new System.Windows.Forms.Label();
            this.Btn_AddAdminExit = new System.Windows.Forms.Button();
            this.Btn_AddAdmin = new System.Windows.Forms.Button();
            this.AdminType = new System.Windows.Forms.ComboBox();
            this.管理员类型 = new System.Windows.Forms.Label();
            this.用户名ID = new System.Windows.Forms.Label();
            this.AdminID = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // 修改管理员类型
            // 
            this.修改管理员类型.AutoSize = true;
            this.修改管理员类型.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.修改管理员类型.Location = new System.Drawing.Point(83, 9);
            this.修改管理员类型.Name = "修改管理员类型";
            this.修改管理员类型.Size = new System.Drawing.Size(180, 25);
            this.修改管理员类型.TabIndex = 34;
            this.修改管理员类型.Text = "修改管理员类型";
            // 
            // Btn_AddAdminExit
            // 
            this.Btn_AddAdminExit.AutoSize = true;
            this.Btn_AddAdminExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddAdminExit.Location = new System.Drawing.Point(211, 169);
            this.Btn_AddAdminExit.Name = "Btn_AddAdminExit";
            this.Btn_AddAdminExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddAdminExit.TabIndex = 33;
            this.Btn_AddAdminExit.Text = "退出";
            this.Btn_AddAdminExit.UseVisualStyleBackColor = true;
            this.Btn_AddAdminExit.Click += new System.EventHandler(this.Btn_AddAdminExit_Click);
            // 
            // Btn_AddAdmin
            // 
            this.Btn_AddAdmin.AutoSize = true;
            this.Btn_AddAdmin.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_AddAdmin.Location = new System.Drawing.Point(46, 169);
            this.Btn_AddAdmin.Name = "Btn_AddAdmin";
            this.Btn_AddAdmin.Size = new System.Drawing.Size(87, 31);
            this.Btn_AddAdmin.TabIndex = 32;
            this.Btn_AddAdmin.Text = "修改";
            this.Btn_AddAdmin.UseVisualStyleBackColor = true;
            this.Btn_AddAdmin.Click += new System.EventHandler(this.Btn_AddAdmin_Click);
            // 
            // AdminType
            // 
            this.AdminType.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AdminType.FormattingEnabled = true;
            this.AdminType.Items.AddRange(new object[] {
            "Top",
            "Low"});
            this.AdminType.Location = new System.Drawing.Point(139, 113);
            this.AdminType.Name = "AdminType";
            this.AdminType.Size = new System.Drawing.Size(121, 26);
            this.AdminType.TabIndex = 31;
            // 
            // 管理员类型
            // 
            this.管理员类型.AutoSize = true;
            this.管理员类型.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.管理员类型.Location = new System.Drawing.Point(19, 116);
            this.管理员类型.Name = "管理员类型";
            this.管理员类型.Size = new System.Drawing.Size(114, 19);
            this.管理员类型.TabIndex = 30;
            this.管理员类型.Text = "管理员类型:";
            // 
            // 用户名ID
            // 
            this.用户名ID.AutoSize = true;
            this.用户名ID.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.用户名ID.Location = new System.Drawing.Point(37, 74);
            this.用户名ID.Name = "用户名ID";
            this.用户名ID.Size = new System.Drawing.Size(96, 19);
            this.用户名ID.TabIndex = 23;
            this.用户名ID.Text = "管理员ID:";
            // 
            // AdminID
            // 
            this.AdminID.AutoSize = true;
            this.AdminID.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AdminID.Location = new System.Drawing.Point(139, 74);
            this.AdminID.Name = "AdminID";
            this.AdminID.Size = new System.Drawing.Size(86, 19);
            this.AdminID.TabIndex = 35;
            this.AdminID.Text = "管理员ID";
            // 
            // Function_ModifyAdminType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 224);
            this.Controls.Add(this.AdminID);
            this.Controls.Add(this.修改管理员类型);
            this.Controls.Add(this.Btn_AddAdminExit);
            this.Controls.Add(this.Btn_AddAdmin);
            this.Controls.Add(this.AdminType);
            this.Controls.Add(this.管理员类型);
            this.Controls.Add(this.用户名ID);
            this.Name = "Function_ModifyAdminType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Function_ModifyAdminType";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label 修改管理员类型;
        private System.Windows.Forms.Button Btn_AddAdminExit;
        private System.Windows.Forms.Button Btn_AddAdmin;
        private System.Windows.Forms.ComboBox AdminType;
        private System.Windows.Forms.Label 管理员类型;
        private System.Windows.Forms.Label 用户名ID;
        public System.Windows.Forms.Label AdminID;
    }
}