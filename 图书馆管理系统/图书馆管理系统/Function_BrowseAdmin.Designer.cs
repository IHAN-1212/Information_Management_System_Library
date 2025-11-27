
namespace 图书馆管理系统
{
    partial class Function_BrowseAdmin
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
            this.浏览管理员账户 = new System.Windows.Forms.Label();
            this.DataGridView_BrowseAdmin = new System.Windows.Forms.DataGridView();
            this.Btn_BrowseAdminModify = new System.Windows.Forms.Button();
            this.Btn_BrowseAdminDelect = new System.Windows.Forms.Button();
            this.Btn_BrowseAdminExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // 浏览管理员账户
            // 
            this.浏览管理员账户.AutoSize = true;
            this.浏览管理员账户.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.浏览管理员账户.Location = new System.Drawing.Point(12, 9);
            this.浏览管理员账户.Name = "浏览管理员账户";
            this.浏览管理员账户.Size = new System.Drawing.Size(180, 25);
            this.浏览管理员账户.TabIndex = 23;
            this.浏览管理员账户.Text = "浏览管理员账户";
            // 
            // DataGridView_BrowseAdmin
            // 
            this.DataGridView_BrowseAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_BrowseAdmin.Location = new System.Drawing.Point(12, 37);
            this.DataGridView_BrowseAdmin.Name = "DataGridView_BrowseAdmin";
            this.DataGridView_BrowseAdmin.RowHeadersWidth = 51;
            this.DataGridView_BrowseAdmin.RowTemplate.Height = 27;
            this.DataGridView_BrowseAdmin.Size = new System.Drawing.Size(889, 504);
            this.DataGridView_BrowseAdmin.TabIndex = 24;
            // 
            // Btn_BrowseAdminModify
            // 
            this.Btn_BrowseAdminModify.AutoSize = true;
            this.Btn_BrowseAdminModify.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseAdminModify.Location = new System.Drawing.Point(907, 37);
            this.Btn_BrowseAdminModify.Name = "Btn_BrowseAdminModify";
            this.Btn_BrowseAdminModify.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseAdminModify.TabIndex = 25;
            this.Btn_BrowseAdminModify.Text = "修改";
            this.Btn_BrowseAdminModify.UseVisualStyleBackColor = true;
            this.Btn_BrowseAdminModify.Click += new System.EventHandler(this.Btn_BrowseAdminModify_Click);
            // 
            // Btn_BrowseAdminDelect
            // 
            this.Btn_BrowseAdminDelect.AutoSize = true;
            this.Btn_BrowseAdminDelect.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseAdminDelect.Location = new System.Drawing.Point(907, 74);
            this.Btn_BrowseAdminDelect.Name = "Btn_BrowseAdminDelect";
            this.Btn_BrowseAdminDelect.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseAdminDelect.TabIndex = 26;
            this.Btn_BrowseAdminDelect.Text = "删除";
            this.Btn_BrowseAdminDelect.UseVisualStyleBackColor = true;
            this.Btn_BrowseAdminDelect.Click += new System.EventHandler(this.Btn_BrowseAdminDelect_Click);
            // 
            // Btn_BrowseAdminExit
            // 
            this.Btn_BrowseAdminExit.AutoSize = true;
            this.Btn_BrowseAdminExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseAdminExit.Location = new System.Drawing.Point(907, 111);
            this.Btn_BrowseAdminExit.Name = "Btn_BrowseAdminExit";
            this.Btn_BrowseAdminExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseAdminExit.TabIndex = 27;
            this.Btn_BrowseAdminExit.Text = "退出";
            this.Btn_BrowseAdminExit.UseVisualStyleBackColor = true;
            this.Btn_BrowseAdminExit.Click += new System.EventHandler(this.Btn_BrowseAdminExit_Click);
            // 
            // Function_BrowseAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.Btn_BrowseAdminExit);
            this.Controls.Add(this.Btn_BrowseAdminDelect);
            this.Controls.Add(this.Btn_BrowseAdminModify);
            this.Controls.Add(this.DataGridView_BrowseAdmin);
            this.Controls.Add(this.浏览管理员账户);
            this.Name = "Function_BrowseAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Function_BrowseAdmin";
            this.Load += new System.EventHandler(this.Function_BrowseAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseAdmin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label 浏览管理员账户;
        private System.Windows.Forms.DataGridView DataGridView_BrowseAdmin;
        private System.Windows.Forms.Button Btn_BrowseAdminModify;
        private System.Windows.Forms.Button Btn_BrowseAdminDelect;
        private System.Windows.Forms.Button Btn_BrowseAdminExit;
    }
}