
namespace 图书馆管理系统
{
    partial class Function_BrowseBooks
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
            this.Btn_BrowseBooksExit = new System.Windows.Forms.Button();
            this.Btn_BrowseBooksDelect = new System.Windows.Forms.Button();
            this.Btn_BrowseBooksModify = new System.Windows.Forms.Button();
            this.DataGridView_BrowseBooks = new System.Windows.Forms.DataGridView();
            this.浏览图书 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseBooks)).BeginInit();
            this.SuspendLayout();
            // 
            // Btn_BrowseBooksExit
            // 
            this.Btn_BrowseBooksExit.AutoSize = true;
            this.Btn_BrowseBooksExit.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseBooksExit.Location = new System.Drawing.Point(907, 111);
            this.Btn_BrowseBooksExit.Name = "Btn_BrowseBooksExit";
            this.Btn_BrowseBooksExit.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseBooksExit.TabIndex = 32;
            this.Btn_BrowseBooksExit.Text = "退出";
            this.Btn_BrowseBooksExit.UseVisualStyleBackColor = true;
            this.Btn_BrowseBooksExit.Click += new System.EventHandler(this.Btn_BrowseBooksExit_Click);
            // 
            // Btn_BrowseBooksDelect
            // 
            this.Btn_BrowseBooksDelect.AutoSize = true;
            this.Btn_BrowseBooksDelect.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseBooksDelect.Location = new System.Drawing.Point(907, 74);
            this.Btn_BrowseBooksDelect.Name = "Btn_BrowseBooksDelect";
            this.Btn_BrowseBooksDelect.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseBooksDelect.TabIndex = 31;
            this.Btn_BrowseBooksDelect.Text = "删除";
            this.Btn_BrowseBooksDelect.UseVisualStyleBackColor = true;
            this.Btn_BrowseBooksDelect.Click += new System.EventHandler(this.Btn_BrowseBooksDelect_Click);
            // 
            // Btn_BrowseBooksModify
            // 
            this.Btn_BrowseBooksModify.AutoSize = true;
            this.Btn_BrowseBooksModify.Font = new System.Drawing.Font("等线", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_BrowseBooksModify.Location = new System.Drawing.Point(907, 37);
            this.Btn_BrowseBooksModify.Name = "Btn_BrowseBooksModify";
            this.Btn_BrowseBooksModify.Size = new System.Drawing.Size(87, 31);
            this.Btn_BrowseBooksModify.TabIndex = 30;
            this.Btn_BrowseBooksModify.Text = "修改";
            this.Btn_BrowseBooksModify.UseVisualStyleBackColor = true;
            this.Btn_BrowseBooksModify.Click += new System.EventHandler(this.Btn_BrowseBooksModify_Click);
            // 
            // DataGridView_BrowseBooks
            // 
            this.DataGridView_BrowseBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_BrowseBooks.Location = new System.Drawing.Point(12, 37);
            this.DataGridView_BrowseBooks.Name = "DataGridView_BrowseBooks";
            this.DataGridView_BrowseBooks.RowHeadersWidth = 51;
            this.DataGridView_BrowseBooks.RowTemplate.Height = 27;
            this.DataGridView_BrowseBooks.Size = new System.Drawing.Size(889, 504);
            this.DataGridView_BrowseBooks.TabIndex = 29;
            // 
            // 浏览图书
            // 
            this.浏览图书.AutoSize = true;
            this.浏览图书.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.浏览图书.Location = new System.Drawing.Point(12, 9);
            this.浏览图书.Name = "浏览图书";
            this.浏览图书.Size = new System.Drawing.Size(108, 25);
            this.浏览图书.TabIndex = 28;
            this.浏览图书.Text = "浏览图书";
            // 
            // Function_BrowseBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.Btn_BrowseBooksExit);
            this.Controls.Add(this.Btn_BrowseBooksDelect);
            this.Controls.Add(this.Btn_BrowseBooksModify);
            this.Controls.Add(this.DataGridView_BrowseBooks);
            this.Controls.Add(this.浏览图书);
            this.Name = "Function_BrowseBooks";
            this.Text = "Function_BrowseBooks";
            this.Load += new System.EventHandler(this.Function_BrowseBooks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_BrowseBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btn_BrowseBooksExit;
        private System.Windows.Forms.Button Btn_BrowseBooksDelect;
        private System.Windows.Forms.Button Btn_BrowseBooksModify;
        private System.Windows.Forms.DataGridView DataGridView_BrowseBooks;
        private System.Windows.Forms.Label 浏览图书;
    }
}