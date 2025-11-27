
namespace 图书馆管理系统
{
    partial class Function_BrowseIdentify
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
            this.Btn_BrowseIdentifyExit = new System.Windows.Forms.Button();
            this.Btn_BrowseIdentifyDelect = new System.Windows.Forms.Button();
            this.Btn_BrowseIdentifyModify = new System.Windows.Forms.Button();
            this.DataGridView_BrowseIdentify = new System.Windows.Forms.DataGridView();
            this.浏览身份信息 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseIdentify)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_BrowseIdentifyExit
            // 
            this.Btn_BrowseIdentifyExit.AutoSize = true;
            this.Btn_BrowseIdentifyExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseIdentifyExit.Location = new System.Drawing.Point(907, 111);
            this.Btn_BrowseIdentifyExit.Name = "Btn_BrowseIdentifyExit";
            this.Btn_BrowseIdentifyExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseIdentifyExit.TabIndex = 32;
            this.Btn_BrowseIdentifyExit.Text = "退出";
            this.Btn_BrowseIdentifyExit.UseVisualStyleBackColor = true;
            this.Btn_BrowseIdentifyExit.Click += new System.EventHandler(this.Btn_BrowseIdentifyExit_Click);
            // 
            // Btn_BrowseIdentifyDelect
            // 
            this.Btn_BrowseIdentifyDelect.AutoSize = true;
            this.Btn_BrowseIdentifyDelect.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseIdentifyDelect.Location = new System.Drawing.Point(907, 74);
            this.Btn_BrowseIdentifyDelect.Name = "Btn_BrowseIdentifyDelect";
            this.Btn_BrowseIdentifyDelect.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseIdentifyDelect.TabIndex = 31;
            this.Btn_BrowseIdentifyDelect.Text = "删除";
            this.Btn_BrowseIdentifyDelect.UseVisualStyleBackColor = true;
            this.Btn_BrowseIdentifyDelect.Click += new System.EventHandler(this.Btn_BrowseIdentifyDelect_Click);
            // 
            // Btn_BrowseIdentifyModify
            // 
            this.Btn_BrowseIdentifyModify.AutoSize = true;
            this.Btn_BrowseIdentifyModify.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseIdentifyModify.Location = new System.Drawing.Point(907, 37);
            this.Btn_BrowseIdentifyModify.Name = "Btn_BrowseIdentifyModify";
            this.Btn_BrowseIdentifyModify.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseIdentifyModify.TabIndex = 30;
            this.Btn_BrowseIdentifyModify.Text = "修改";
            this.Btn_BrowseIdentifyModify.UseVisualStyleBackColor = true;
            this.Btn_BrowseIdentifyModify.Click += new System.EventHandler(this.Btn_BrowseIdentifyModify_Click);
            // 
            // DataGridView_BrowseIdentify
            // 
            this.DataGridView_BrowseIdentify.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_BrowseIdentify.Location = new System.Drawing.Point(12, 37);
            this.DataGridView_BrowseIdentify.Name = "DataGridView_BrowseIdentify";
            this.DataGridView_BrowseIdentify.RowHeadersWidth = 51;
            this.DataGridView_BrowseIdentify.RowTemplate.Height = 27;
            this.DataGridView_BrowseIdentify.Size = new System.Drawing.Size(889, 504);
            this.DataGridView_BrowseIdentify.TabIndex = 29;
            // 
            // 浏览身份信息
            // 
            this.浏览身份信息.AutoSize = true;
            this.浏览身份信息.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.浏览身份信息.Location = new System.Drawing.Point(12, 9);
            this.浏览身份信息.Name = "浏览身份信息";
            this.浏览身份信息.Size = new System.Drawing.Size(156, 25);
            this.浏览身份信息.TabIndex = 28;
            this.浏览身份信息.Text = "浏览身份信息";
            // 
            // Function_BrowseIdentify
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.Btn_BrowseIdentifyExit);
            this.Controls.Add(this.Btn_BrowseIdentifyDelect);
            this.Controls.Add(this.Btn_BrowseIdentifyModify);
            this.Controls.Add(this.DataGridView_BrowseIdentify);
            this.Controls.Add(this.浏览身份信息);
            this.Name = "Function_BrowseIdentify";
            this.Text = "Function_BrowseIdentify";
            this.Load += new System.EventHandler(this.Function_BrowseIdentify_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseIdentify)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_BrowseIdentifyExit;
        private System.Windows.Forms.Button Btn_BrowseIdentifyDelect;
        private System.Windows.Forms.Button Btn_BrowseIdentifyModify;
        private System.Windows.Forms.DataGridView DataGridView_BrowseIdentify;
        private System.Windows.Forms.Label 浏览身份信息;
    }
}