
namespace 图书馆管理系统
{
    partial class SearchBooks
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
            this.dataGrid = new System.Windows.Forms.DataGrid();
            this.书本ID = new System.Windows.Forms.Label();
            this.图书查询 = new System.Windows.Forms.Label();
            this.TextBox_Search_ID = new System.Windows.Forms.TextBox();
            this.TextBox_Search_Name = new System.Windows.Forms.TextBox();
            this.书名 = new System.Windows.Forms.Label();
            this.TextBox_Search_Author = new System.Windows.Forms.TextBox();
            this.作者 = new System.Windows.Forms.Label();
            this.Btn_Search = new System.Windows.Forms.Button();
            this.Btn_Search_Exit = new System.Windows.Forms.Button();
            this.Btn_Search_Reset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGrid
            // 
            this.dataGrid.DataMember = "";
            this.dataGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.dataGrid.Location = new System.Drawing.Point(12, 119);
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.Size = new System.Drawing.Size(982, 422);
            this.dataGrid.TabIndex = 0;
            // 
            // 书本ID
            // 
            this.书本ID.AutoSize = true;
            this.书本ID.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.书本ID.Location = new System.Drawing.Point(13, 53);
            this.书本ID.Name = "书本ID";
            this.书本ID.Size = new System.Drawing.Size(77, 19);
            this.书本ID.TabIndex = 17;
            this.书本ID.Text = "书本ID:";
            // 
            // 图书查询
            // 
            this.图书查询.AutoSize = true;
            this.图书查询.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.图书查询.Location = new System.Drawing.Point(12, 9);
            this.图书查询.Name = "图书查询";
            this.图书查询.Size = new System.Drawing.Size(108, 25);
            this.图书查询.TabIndex = 29;
            this.图书查询.Text = "图书查询";
            // 
            // TextBox_Search_ID
            // 
            this.TextBox_Search_ID.Location = new System.Drawing.Point(96, 53);
            this.TextBox_Search_ID.Name = "TextBox_Search_ID";
            this.TextBox_Search_ID.Size = new System.Drawing.Size(216, 25);
            this.TextBox_Search_ID.TabIndex = 18;
            // 
            // TextBox_Search_Name
            // 
            this.TextBox_Search_Name.Location = new System.Drawing.Point(378, 53);
            this.TextBox_Search_Name.Name = "TextBox_Search_Name";
            this.TextBox_Search_Name.Size = new System.Drawing.Size(216, 25);
            this.TextBox_Search_Name.TabIndex = 20;
            // 
            // 书名
            // 
            this.书名.AutoSize = true;
            this.书名.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.书名.Location = new System.Drawing.Point(315, 53);
            this.书名.Name = "书名";
            this.书名.Size = new System.Drawing.Size(57, 19);
            this.书名.TabIndex = 19;
            this.书名.Text = "书名:";
            // 
            // TextBox_Search_Author
            // 
            this.TextBox_Search_Author.Location = new System.Drawing.Point(663, 53);
            this.TextBox_Search_Author.Name = "TextBox_Search_Author";
            this.TextBox_Search_Author.Size = new System.Drawing.Size(216, 25);
            this.TextBox_Search_Author.TabIndex = 22;
            // 
            // 作者
            // 
            this.作者.AutoSize = true;
            this.作者.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.作者.Location = new System.Drawing.Point(600, 53);
            this.作者.Name = "作者";
            this.作者.Size = new System.Drawing.Size(57, 19);
            this.作者.TabIndex = 21;
            this.作者.Text = "作者:";
            // 
            // Btn_Search
            // 
            this.Btn_Search.AutoSize = true;
            this.Btn_Search.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_Search.Location = new System.Drawing.Point(642, 84);
            this.Btn_Search.Name = "Btn_Search";
            this.Btn_Search.Size = new System.Drawing.Size(75, 29);
            this.Btn_Search.TabIndex = 30;
            this.Btn_Search.Text = "查询";
            this.Btn_Search.UseVisualStyleBackColor = true;
            this.Btn_Search.Click += new System.EventHandler(this.Btn_Search_Click);
            // 
            // Btn_Search_Exit
            // 
            this.Btn_Search_Exit.AutoSize = true;
            this.Btn_Search_Exit.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_Search_Exit.Location = new System.Drawing.Point(804, 84);
            this.Btn_Search_Exit.Name = "Btn_Search_Exit";
            this.Btn_Search_Exit.Size = new System.Drawing.Size(75, 29);
            this.Btn_Search_Exit.TabIndex = 31;
            this.Btn_Search_Exit.Text = "退出";
            this.Btn_Search_Exit.UseVisualStyleBackColor = true;
            this.Btn_Search_Exit.Click += new System.EventHandler(this.Btn_Search_Exit_Click);
            // 
            // Btn_Search_Reset
            // 
            this.Btn_Search_Reset.AutoSize = true;
            this.Btn_Search_Reset.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Btn_Search_Reset.Location = new System.Drawing.Point(723, 84);
            this.Btn_Search_Reset.Name = "Btn_Search_Reset";
            this.Btn_Search_Reset.Size = new System.Drawing.Size(75, 29);
            this.Btn_Search_Reset.TabIndex = 32;
            this.Btn_Search_Reset.Text = "重置";
            this.Btn_Search_Reset.UseVisualStyleBackColor = true;
            this.Btn_Search_Reset.Click += new System.EventHandler(this.Btn_Search_Reset_Click);
            // 
            // SearchBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.Btn_Search_Reset);
            this.Controls.Add(this.Btn_Search_Exit);
            this.Controls.Add(this.Btn_Search);
            this.Controls.Add(this.TextBox_Search_Author);
            this.Controls.Add(this.作者);
            this.Controls.Add(this.图书查询);
            this.Controls.Add(this.TextBox_Search_Name);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.书名);
            this.Controls.Add(this.书本ID);
            this.Controls.Add(this.TextBox_Search_ID);
            this.Name = "SearchBooks";
            this.Text = "SearchBooks";
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGrid dataGrid;
        private System.Windows.Forms.Label 书本ID;
        private System.Windows.Forms.Label 图书查询;
        private System.Windows.Forms.TextBox TextBox_Search_Author;
        private System.Windows.Forms.Label 作者;
        private System.Windows.Forms.TextBox TextBox_Search_Name;
        private System.Windows.Forms.Label 书名;
        private System.Windows.Forms.TextBox TextBox_Search_ID;
        private System.Windows.Forms.Button Btn_Search;
        private System.Windows.Forms.Button Btn_Search_Exit;
        private System.Windows.Forms.Button Btn_Search_Reset;
    }
}