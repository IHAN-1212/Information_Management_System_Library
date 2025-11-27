
namespace 图书馆管理系统
{
    partial class Function_BrowseUsers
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
            this.Btn_BrowseUsersExit = new System.Windows.Forms.Button();
            this.Btn_BrowseUsersDelect = new System.Windows.Forms.Button();
            this.Btn_BrowseUsersModify = new System.Windows.Forms.Button();
            this.DataGridView_BrowseUsers = new System.Windows.Forms.DataGridView();
            this.浏览读者账户 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_BrowseUsersExit
            // 
            this.Btn_BrowseUsersExit.AutoSize = true;
            this.Btn_BrowseUsersExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseUsersExit.Location = new System.Drawing.Point(907, 113);
            this.Btn_BrowseUsersExit.Name = "Btn_BrowseUsersExit";
            this.Btn_BrowseUsersExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseUsersExit.TabIndex = 32;
            this.Btn_BrowseUsersExit.Text = "退出";
            this.Btn_BrowseUsersExit.UseVisualStyleBackColor = true;
            this.Btn_BrowseUsersExit.Click += new System.EventHandler(this.Btn_BrowseUsersExit_Click);
            // 
            // Btn_BrowseUsersDelect
            // 
            this.Btn_BrowseUsersDelect.AutoSize = true;
            this.Btn_BrowseUsersDelect.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseUsersDelect.Location = new System.Drawing.Point(907, 76);
            this.Btn_BrowseUsersDelect.Name = "Btn_BrowseUsersDelect";
            this.Btn_BrowseUsersDelect.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseUsersDelect.TabIndex = 31;
            this.Btn_BrowseUsersDelect.Text = "删除";
            this.Btn_BrowseUsersDelect.UseVisualStyleBackColor = true;
            this.Btn_BrowseUsersDelect.Click += new System.EventHandler(this.Btn_BrowseUsersDelect_Click);
            // 
            // Btn_BrowseUsersModify
            // 
            this.Btn_BrowseUsersModify.AutoSize = true;
            this.Btn_BrowseUsersModify.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseUsersModify.Location = new System.Drawing.Point(907, 39);
            this.Btn_BrowseUsersModify.Name = "Btn_BrowseUsersModify";
            this.Btn_BrowseUsersModify.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseUsersModify.TabIndex = 30;
            this.Btn_BrowseUsersModify.Text = "修改";
            this.Btn_BrowseUsersModify.UseVisualStyleBackColor = true;
            this.Btn_BrowseUsersModify.Click += new System.EventHandler(this.Btn_BrowseUsersModify_Click);
            // 
            // DataGridView_BrowseUsers
            // 
            this.DataGridView_BrowseUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_BrowseUsers.Location = new System.Drawing.Point(17, 39);
            this.DataGridView_BrowseUsers.Name = "DataGridView_BrowseUsers";
            this.DataGridView_BrowseUsers.RowHeadersWidth = 51;
            this.DataGridView_BrowseUsers.RowTemplate.Height = 27;
            this.DataGridView_BrowseUsers.Size = new System.Drawing.Size(884, 502);
            this.DataGridView_BrowseUsers.TabIndex = 29;
            // 
            // 浏览读者账户
            // 
            this.浏览读者账户.AutoSize = true;
            this.浏览读者账户.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.浏览读者账户.Location = new System.Drawing.Point(17, 11);
            this.浏览读者账户.Name = "浏览读者账户";
            this.浏览读者账户.Size = new System.Drawing.Size(156, 25);
            this.浏览读者账户.TabIndex = 28;
            this.浏览读者账户.Text = "浏览读者账户";
            // 
            // Function_BrowseUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.Btn_BrowseUsersExit);
            this.Controls.Add(this.Btn_BrowseUsersDelect);
            this.Controls.Add(this.Btn_BrowseUsersModify);
            this.Controls.Add(this.DataGridView_BrowseUsers);
            this.Controls.Add(this.浏览读者账户);
            this.Name = "Function_BrowseUsers";
            this.Text = "Function_BrowseUsers";
            this.Load += new System.EventHandler(this.Function_BrowseUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_BrowseUsersExit;
        private System.Windows.Forms.Button Btn_BrowseUsersDelect;
        private System.Windows.Forms.Button Btn_BrowseUsersModify;
        private System.Windows.Forms.DataGridView DataGridView_BrowseUsers;
        private System.Windows.Forms.Label 浏览读者账户;
    }
}