
namespace 图书馆管理系统
{
    partial class BookReturnManagement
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
            this.借阅记录 = new System.Windows.Forms.GroupBox();
            this.Btn_Return_Reset = new System.Windows.Forms.Button();
            this.ReturnGridViewOut = new System.Windows.Forms.DataGridView();
            this.ReturnDatePicker = new System.Windows.Forms.DateTimePicker();
            this.归还日期 = new System.Windows.Forms.Label();
            this.Btn_Return_In = new System.Windows.Forms.Button();
            this.书籍信息 = new System.Windows.Forms.GroupBox();
            this.Label_BookNumber = new System.Windows.Forms.Label();
            this.剩余数量 = new System.Windows.Forms.Label();
            this.Label_BookType = new System.Windows.Forms.Label();
            this.类型 = new System.Windows.Forms.Label();
            this.Label_BookPrice = new System.Windows.Forms.Label();
            this.价格 = new System.Windows.Forms.Label();
            this.Label_BookPublish = new System.Windows.Forms.Label();
            this.出版社 = new System.Windows.Forms.Label();
            this.Label_BookAuthor = new System.Windows.Forms.Label();
            this.作者 = new System.Windows.Forms.Label();
            this.Label_BookName = new System.Windows.Forms.Label();
            this.书名 = new System.Windows.Forms.Label();
            this.书本ID = new System.Windows.Forms.Label();
            this.TextBox_Return_BookID = new System.Windows.Forms.TextBox();
            this.Btn_Return_BookSeek = new System.Windows.Forms.Button();
            this.读者信息 = new System.Windows.Forms.GroupBox();
            this.Btn_Return_PayFine = new System.Windows.Forms.Button();
            this.Label_ReaderType = new System.Windows.Forms.Label();
            this.Label_ReaderFine = new System.Windows.Forms.Label();
            this.罚金 = new System.Windows.Forms.Label();
            this.Label_ReaderName = new System.Windows.Forms.Label();
            this.用户类型 = new System.Windows.Forms.Label();
            this.读者姓名 = new System.Windows.Forms.Label();
            this.TextBox_Return_ReaderPassword = new System.Windows.Forms.TextBox();
            this.密码 = new System.Windows.Forms.Label();
            this.Btn_Return_QueryReaders = new System.Windows.Forms.Button();
            this.TextBox_Return_ReaderID = new System.Windows.Forms.TextBox();
            this.用户名ID = new System.Windows.Forms.Label();
            this.还书管理 = new System.Windows.Forms.Label();
            this.ReturnGridViewIn = new System.Windows.Forms.DataGridView();
            this.借阅记录.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnGridViewOut)).BeginInit();
            this.书籍信息.SuspendLayout();
            this.读者信息.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnGridViewIn)).BeginInit();
            this.SuspendLayout();
            // 
            // 借阅记录
            // 
            this.借阅记录.Controls.Add(this.ReturnGridViewIn);
            this.借阅记录.Controls.Add(this.Btn_Return_Reset);
            this.借阅记录.Controls.Add(this.ReturnGridViewOut);
            this.借阅记录.Controls.Add(this.ReturnDatePicker);
            this.借阅记录.Controls.Add(this.归还日期);
            this.借阅记录.Controls.Add(this.Btn_Return_In);
            this.借阅记录.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.借阅记录.Location = new System.Drawing.Point(17, 290);
            this.借阅记录.Name = "借阅记录";
            this.借阅记录.Size = new System.Drawing.Size(977, 251);
            this.借阅记录.TabIndex = 31;
            this.借阅记录.TabStop = false;
            this.借阅记录.Text = "借阅记录";
            // 
            // Btn_Return_Reset
            // 
            this.Btn_Return_Reset.AutoSize = true;
            this.Btn_Return_Reset.Location = new System.Drawing.Point(896, 26);
            this.Btn_Return_Reset.Name = "Btn_Return_Reset";
            this.Btn_Return_Reset.Size = new System.Drawing.Size(75, 29);
            this.Btn_Return_Reset.TabIndex = 16;
            this.Btn_Return_Reset.Text = "重置";
            this.Btn_Return_Reset.UseVisualStyleBackColor = true;
            this.Btn_Return_Reset.Click += new System.EventHandler(this.Btn_Return_Reset_Click);
            // 
            // ReturnGridViewOut
            // 
            this.ReturnGridViewOut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReturnGridViewOut.Location = new System.Drawing.Point(6, 61);
            this.ReturnGridViewOut.Name = "ReturnGridViewOut";
            this.ReturnGridViewOut.RowHeadersWidth = 51;
            this.ReturnGridViewOut.RowTemplate.Height = 27;
            this.ReturnGridViewOut.Size = new System.Drawing.Size(432, 184);
            this.ReturnGridViewOut.TabIndex = 33;
            // 
            // ReturnDatePicker
            // 
            this.ReturnDatePicker.Location = new System.Drawing.Point(591, 27);
            this.ReturnDatePicker.Name = "ReturnDatePicker";
            this.ReturnDatePicker.Size = new System.Drawing.Size(198, 28);
            this.ReturnDatePicker.TabIndex = 32;
            // 
            // 归还日期
            // 
            this.归还日期.AutoSize = true;
            this.归还日期.Location = new System.Drawing.Point(490, 33);
            this.归还日期.Name = "归还日期";
            this.归还日期.Size = new System.Drawing.Size(95, 19);
            this.归还日期.TabIndex = 16;
            this.归还日期.Text = "归还日期:";
            // 
            // Btn_Return_In
            // 
            this.Btn_Return_In.AutoSize = true;
            this.Btn_Return_In.Location = new System.Drawing.Point(795, 26);
            this.Btn_Return_In.Name = "Btn_Return_In";
            this.Btn_Return_In.Size = new System.Drawing.Size(95, 29);
            this.Btn_Return_In.TabIndex = 31;
            this.Btn_Return_In.Text = "归还";
            this.Btn_Return_In.UseVisualStyleBackColor = true;
            this.Btn_Return_In.Click += new System.EventHandler(this.Btn_Return_In_Click);
            // 
            // 书籍信息
            // 
            this.书籍信息.Controls.Add(this.Label_BookNumber);
            this.书籍信息.Controls.Add(this.剩余数量);
            this.书籍信息.Controls.Add(this.Label_BookType);
            this.书籍信息.Controls.Add(this.类型);
            this.书籍信息.Controls.Add(this.Label_BookPrice);
            this.书籍信息.Controls.Add(this.价格);
            this.书籍信息.Controls.Add(this.Label_BookPublish);
            this.书籍信息.Controls.Add(this.出版社);
            this.书籍信息.Controls.Add(this.Label_BookAuthor);
            this.书籍信息.Controls.Add(this.作者);
            this.书籍信息.Controls.Add(this.Label_BookName);
            this.书籍信息.Controls.Add(this.书名);
            this.书籍信息.Controls.Add(this.书本ID);
            this.书籍信息.Controls.Add(this.TextBox_Return_BookID);
            this.书籍信息.Controls.Add(this.Btn_Return_BookSeek);
            this.书籍信息.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.书籍信息.Location = new System.Drawing.Point(374, 48);
            this.书籍信息.Name = "书籍信息";
            this.书籍信息.Size = new System.Drawing.Size(620, 236);
            this.书籍信息.TabIndex = 30;
            this.书籍信息.TabStop = false;
            this.书籍信息.Text = "书籍信息";
            // 
            // Label_BookNumber
            // 
            this.Label_BookNumber.AutoSize = true;
            this.Label_BookNumber.Location = new System.Drawing.Point(471, 166);
            this.Label_BookNumber.Name = "Label_BookNumber";
            this.Label_BookNumber.Size = new System.Drawing.Size(39, 19);
            this.Label_BookNumber.TabIndex = 30;
            this.Label_BookNumber.Text = "***";
            // 
            // 剩余数量
            // 
            this.剩余数量.AutoSize = true;
            this.剩余数量.Location = new System.Drawing.Point(370, 166);
            this.剩余数量.Name = "剩余数量";
            this.剩余数量.Size = new System.Drawing.Size(95, 19);
            this.剩余数量.TabIndex = 29;
            this.剩余数量.Text = "剩余数量:";
            // 
            // Label_BookType
            // 
            this.Label_BookType.AutoSize = true;
            this.Label_BookType.Location = new System.Drawing.Point(103, 132);
            this.Label_BookType.Name = "Label_BookType";
            this.Label_BookType.Size = new System.Drawing.Size(39, 19);
            this.Label_BookType.TabIndex = 28;
            this.Label_BookType.Text = "***";
            // 
            // 类型
            // 
            this.类型.AutoSize = true;
            this.类型.Location = new System.Drawing.Point(26, 132);
            this.类型.Name = "类型";
            this.类型.Size = new System.Drawing.Size(57, 19);
            this.类型.TabIndex = 27;
            this.类型.Text = "类型:";
            // 
            // Label_BookPrice
            // 
            this.Label_BookPrice.AutoSize = true;
            this.Label_BookPrice.Location = new System.Drawing.Point(471, 136);
            this.Label_BookPrice.Name = "Label_BookPrice";
            this.Label_BookPrice.Size = new System.Drawing.Size(68, 19);
            this.Label_BookPrice.TabIndex = 26;
            this.Label_BookPrice.Text = "￥0.00";
            // 
            // 价格
            // 
            this.价格.AutoSize = true;
            this.价格.Location = new System.Drawing.Point(408, 132);
            this.价格.Name = "价格";
            this.价格.Size = new System.Drawing.Size(57, 19);
            this.价格.TabIndex = 25;
            this.价格.Text = "价格:";
            // 
            // Label_BookPublish
            // 
            this.Label_BookPublish.AutoSize = true;
            this.Label_BookPublish.Location = new System.Drawing.Point(103, 166);
            this.Label_BookPublish.Name = "Label_BookPublish";
            this.Label_BookPublish.Size = new System.Drawing.Size(39, 19);
            this.Label_BookPublish.TabIndex = 24;
            this.Label_BookPublish.Text = "***";
            // 
            // 出版社
            // 
            this.出版社.AutoSize = true;
            this.出版社.Location = new System.Drawing.Point(7, 166);
            this.出版社.Name = "出版社";
            this.出版社.Size = new System.Drawing.Size(76, 19);
            this.出版社.TabIndex = 23;
            this.出版社.Text = "出版社:";
            // 
            // Label_BookAuthor
            // 
            this.Label_BookAuthor.AutoSize = true;
            this.Label_BookAuthor.Location = new System.Drawing.Point(103, 96);
            this.Label_BookAuthor.Name = "Label_BookAuthor";
            this.Label_BookAuthor.Size = new System.Drawing.Size(39, 19);
            this.Label_BookAuthor.TabIndex = 22;
            this.Label_BookAuthor.Text = "***";
            // 
            // 作者
            // 
            this.作者.AutoSize = true;
            this.作者.Location = new System.Drawing.Point(26, 98);
            this.作者.Name = "作者";
            this.作者.Size = new System.Drawing.Size(57, 19);
            this.作者.TabIndex = 21;
            this.作者.Text = "作者:";
            // 
            // Label_BookName
            // 
            this.Label_BookName.AutoSize = true;
            this.Label_BookName.Location = new System.Drawing.Point(103, 64);
            this.Label_BookName.Name = "Label_BookName";
            this.Label_BookName.Size = new System.Drawing.Size(39, 19);
            this.Label_BookName.TabIndex = 20;
            this.Label_BookName.Text = "***";
            // 
            // 书名
            // 
            this.书名.AutoSize = true;
            this.书名.Location = new System.Drawing.Point(26, 64);
            this.书名.Name = "书名";
            this.书名.Size = new System.Drawing.Size(57, 19);
            this.书名.TabIndex = 19;
            this.书名.Text = "书名:";
            // 
            // 书本ID
            // 
            this.书本ID.AutoSize = true;
            this.书本ID.Location = new System.Drawing.Point(6, 30);
            this.书本ID.Name = "书本ID";
            this.书本ID.Size = new System.Drawing.Size(77, 19);
            this.书本ID.TabIndex = 16;
            this.书本ID.Text = "书本ID:";
            // 
            // TextBox_Return_BookID
            // 
            this.TextBox_Return_BookID.Location = new System.Drawing.Point(107, 27);
            this.TextBox_Return_BookID.Name = "TextBox_Return_BookID";
            this.TextBox_Return_BookID.Size = new System.Drawing.Size(198, 28);
            this.TextBox_Return_BookID.TabIndex = 17;
            // 
            // Btn_Return_BookSeek
            // 
            this.Btn_Return_BookSeek.AutoSize = true;
            this.Btn_Return_BookSeek.Location = new System.Drawing.Point(311, 26);
            this.Btn_Return_BookSeek.Name = "Btn_Return_BookSeek";
            this.Btn_Return_BookSeek.Size = new System.Drawing.Size(75, 29);
            this.Btn_Return_BookSeek.TabIndex = 18;
            this.Btn_Return_BookSeek.Text = "查找";
            this.Btn_Return_BookSeek.UseVisualStyleBackColor = true;
            this.Btn_Return_BookSeek.Click += new System.EventHandler(this.Btn_Return_BookSeek_Click);
            // 
            // 读者信息
            // 
            this.读者信息.Controls.Add(this.Btn_Return_PayFine);
            this.读者信息.Controls.Add(this.Label_ReaderType);
            this.读者信息.Controls.Add(this.Label_ReaderFine);
            this.读者信息.Controls.Add(this.罚金);
            this.读者信息.Controls.Add(this.Label_ReaderName);
            this.读者信息.Controls.Add(this.用户类型);
            this.读者信息.Controls.Add(this.读者姓名);
            this.读者信息.Controls.Add(this.TextBox_Return_ReaderPassword);
            this.读者信息.Controls.Add(this.密码);
            this.读者信息.Controls.Add(this.Btn_Return_QueryReaders);
            this.读者信息.Controls.Add(this.TextBox_Return_ReaderID);
            this.读者信息.Controls.Add(this.用户名ID);
            this.读者信息.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.读者信息.Location = new System.Drawing.Point(17, 48);
            this.读者信息.Name = "读者信息";
            this.读者信息.Size = new System.Drawing.Size(317, 236);
            this.读者信息.TabIndex = 29;
            this.读者信息.TabStop = false;
            this.读者信息.Text = "读者信息";
            // 
            // Btn_Return_PayFine
            // 
            this.Btn_Return_PayFine.AutoSize = true;
            this.Btn_Return_PayFine.Enabled = false;
            this.Btn_Return_PayFine.Location = new System.Drawing.Point(211, 198);
            this.Btn_Return_PayFine.Name = "Btn_Return_PayFine";
            this.Btn_Return_PayFine.Size = new System.Drawing.Size(95, 29);
            this.Btn_Return_PayFine.TabIndex = 15;
            this.Btn_Return_PayFine.Text = "计缴罚金";
            this.Btn_Return_PayFine.UseVisualStyleBackColor = true;
            // 
            // Label_ReaderType
            // 
            this.Label_ReaderType.AutoSize = true;
            this.Label_ReaderType.Location = new System.Drawing.Point(104, 168);
            this.Label_ReaderType.Name = "Label_ReaderType";
            this.Label_ReaderType.Size = new System.Drawing.Size(95, 19);
            this.Label_ReaderType.TabIndex = 14;
            this.Label_ReaderType.Text = "教师/学生";
            // 
            // Label_ReaderFine
            // 
            this.Label_ReaderFine.AutoSize = true;
            this.Label_ReaderFine.Location = new System.Drawing.Point(104, 203);
            this.Label_ReaderFine.Name = "Label_ReaderFine";
            this.Label_ReaderFine.Size = new System.Drawing.Size(68, 19);
            this.Label_ReaderFine.TabIndex = 13;
            this.Label_ReaderFine.Text = "￥0.00";
            // 
            // 罚金
            // 
            this.罚金.AutoSize = true;
            this.罚金.Location = new System.Drawing.Point(45, 203);
            this.罚金.Name = "罚金";
            this.罚金.Size = new System.Drawing.Size(57, 19);
            this.罚金.TabIndex = 8;
            this.罚金.Text = "罚金:";
            // 
            // Label_ReaderName
            // 
            this.Label_ReaderName.AutoSize = true;
            this.Label_ReaderName.Location = new System.Drawing.Point(104, 136);
            this.Label_ReaderName.Name = "Label_ReaderName";
            this.Label_ReaderName.Size = new System.Drawing.Size(39, 19);
            this.Label_ReaderName.TabIndex = 10;
            this.Label_ReaderName.Text = "***";
            // 
            // 用户类型
            // 
            this.用户类型.AutoSize = true;
            this.用户类型.Location = new System.Drawing.Point(7, 168);
            this.用户类型.Name = "用户类型";
            this.用户类型.Size = new System.Drawing.Size(95, 19);
            this.用户类型.TabIndex = 9;
            this.用户类型.Text = "用户类型:";
            // 
            // 读者姓名
            // 
            this.读者姓名.AutoSize = true;
            this.读者姓名.Location = new System.Drawing.Point(8, 136);
            this.读者姓名.Name = "读者姓名";
            this.读者姓名.Size = new System.Drawing.Size(95, 19);
            this.读者姓名.TabIndex = 5;
            this.读者姓名.Text = "读者姓名:";
            // 
            // TextBox_Return_ReaderPassword
            // 
            this.TextBox_Return_ReaderPassword.Location = new System.Drawing.Point(108, 61);
            this.TextBox_Return_ReaderPassword.Name = "TextBox_Return_ReaderPassword";
            this.TextBox_Return_ReaderPassword.Size = new System.Drawing.Size(198, 28);
            this.TextBox_Return_ReaderPassword.TabIndex = 4;
            // 
            // 密码
            // 
            this.密码.AutoSize = true;
            this.密码.Location = new System.Drawing.Point(45, 64);
            this.密码.Name = "密码";
            this.密码.Size = new System.Drawing.Size(57, 19);
            this.密码.TabIndex = 3;
            this.密码.Text = "密码:";
            // 
            // Btn_Return_QueryReaders
            // 
            this.Btn_Return_QueryReaders.AutoSize = true;
            this.Btn_Return_QueryReaders.Location = new System.Drawing.Point(231, 91);
            this.Btn_Return_QueryReaders.Name = "Btn_Return_QueryReaders";
            this.Btn_Return_QueryReaders.Size = new System.Drawing.Size(75, 29);
            this.Btn_Return_QueryReaders.TabIndex = 2;
            this.Btn_Return_QueryReaders.Text = "查询";
            this.Btn_Return_QueryReaders.UseVisualStyleBackColor = true;
            this.Btn_Return_QueryReaders.Click += new System.EventHandler(this.Btn_Return_QueryReaders_Click);
            // 
            // TextBox_Return_ReaderID
            // 
            this.TextBox_Return_ReaderID.Location = new System.Drawing.Point(108, 27);
            this.TextBox_Return_ReaderID.Name = "TextBox_Return_ReaderID";
            this.TextBox_Return_ReaderID.Size = new System.Drawing.Size(198, 28);
            this.TextBox_Return_ReaderID.TabIndex = 1;
            // 
            // 用户名ID
            // 
            this.用户名ID.AutoSize = true;
            this.用户名ID.Location = new System.Drawing.Point(7, 30);
            this.用户名ID.Name = "用户名ID";
            this.用户名ID.Size = new System.Drawing.Size(96, 19);
            this.用户名ID.TabIndex = 0;
            this.用户名ID.Text = "用户名ID:";
            // 
            // 还书管理
            // 
            this.还书管理.AutoSize = true;
            this.还书管理.Font = new System.Drawing.Font("等线", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.还书管理.Location = new System.Drawing.Point(12, 9);
            this.还书管理.Name = "还书管理";
            this.还书管理.Size = new System.Drawing.Size(108, 25);
            this.还书管理.TabIndex = 28;
            this.还书管理.Text = "还书管理";
            // 
            // ReturnGridViewIn
            // 
            this.ReturnGridViewIn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReturnGridViewIn.Location = new System.Drawing.Point(443, 61);
            this.ReturnGridViewIn.Name = "ReturnGridViewIn";
            this.ReturnGridViewIn.RowHeadersWidth = 51;
            this.ReturnGridViewIn.RowTemplate.Height = 27;
            this.ReturnGridViewIn.Size = new System.Drawing.Size(528, 184);
            this.ReturnGridViewIn.TabIndex = 34;
            // 
            // BookReturnManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 553);
            this.Controls.Add(this.借阅记录);
            this.Controls.Add(this.书籍信息);
            this.Controls.Add(this.读者信息);
            this.Controls.Add(this.还书管理);
            this.Name = "BookReturnManagement";
            this.Text = "BookReturnManagement";
            this.Load += new System.EventHandler(this.BookReturnManagement_Load);
            this.借阅记录.ResumeLayout(false);
            this.借阅记录.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnGridViewOut)).EndInit();
            this.书籍信息.ResumeLayout(false);
            this.书籍信息.PerformLayout();
            this.读者信息.ResumeLayout(false);
            this.读者信息.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReturnGridViewIn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox 借阅记录;
        private System.Windows.Forms.Button Btn_Return_Reset;
        private System.Windows.Forms.DataGridView ReturnGridViewOut;
        private System.Windows.Forms.DateTimePicker ReturnDatePicker;
        private System.Windows.Forms.Label 归还日期;
        private System.Windows.Forms.Button Btn_Return_In;
        private System.Windows.Forms.GroupBox 书籍信息;
        private System.Windows.Forms.Label Label_BookNumber;
        private System.Windows.Forms.Label 剩余数量;
        private System.Windows.Forms.Label Label_BookType;
        private System.Windows.Forms.Label 类型;
        private System.Windows.Forms.Label Label_BookPrice;
        private System.Windows.Forms.Label 价格;
        private System.Windows.Forms.Label Label_BookPublish;
        private System.Windows.Forms.Label 出版社;
        private System.Windows.Forms.Label Label_BookAuthor;
        private System.Windows.Forms.Label 作者;
        private System.Windows.Forms.Label Label_BookName;
        private System.Windows.Forms.Label 书名;
        private System.Windows.Forms.Label 书本ID;
        private System.Windows.Forms.TextBox TextBox_Return_BookID;
        private System.Windows.Forms.Button Btn_Return_BookSeek;
        private System.Windows.Forms.GroupBox 读者信息;
        private System.Windows.Forms.Button Btn_Return_PayFine;
        private System.Windows.Forms.Label Label_ReaderType;
        private System.Windows.Forms.Label Label_ReaderFine;
        private System.Windows.Forms.Label 罚金;
        private System.Windows.Forms.Label Label_ReaderName;
        private System.Windows.Forms.Label 用户类型;
        private System.Windows.Forms.Label 读者姓名;
        private System.Windows.Forms.TextBox TextBox_Return_ReaderPassword;
        private System.Windows.Forms.Label 密码;
        private System.Windows.Forms.Button Btn_Return_QueryReaders;
        private System.Windows.Forms.TextBox TextBox_Return_ReaderID;
        private System.Windows.Forms.Label 用户名ID;
        private System.Windows.Forms.Label 还书管理;
        private System.Windows.Forms.DataGridView ReturnGridViewIn;
    }
}