namespace Week4Assignment4._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnDel = new Button();
            btnExit = new Button();
            lblHeading = new Label();
            txtFname = new TextBox();
            txtLname = new TextBox();
            txtAddress = new TextBox();
            txtMobileNum = new TextBox();
            lblFname = new Label();
            lblLname = new Label();
            lblAddress = new Label();
            lblMobile = new Label();
            txtWorkNum = new TextBox();
            lblWorkNum = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(313, 142);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(910, 342);
            dataGridView1.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(542, 933);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(874, 933);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(112, 34);
            btnDel.TabIndex = 2;
            btnDel.Text = "Delete";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(1311, 76);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Showcard Gothic", 16F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(614, 76);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(261, 40);
            lblHeading.TabIndex = 4;
            lblHeading.Text = "AddressBook!";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(852, 548);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(150, 31);
            txtFname.TabIndex = 5;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(852, 618);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(150, 31);
            txtLname.TabIndex = 6;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(852, 685);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(150, 31);
            txtAddress.TabIndex = 7;
            // 
            // txtMobileNum
            // 
            txtMobileNum.Location = new Point(852, 763);
            txtMobileNum.Name = "txtMobileNum";
            txtMobileNum.Size = new Size(150, 31);
            txtMobileNum.TabIndex = 8;
            // 
            // lblFname
            // 
            lblFname.AutoSize = true;
            lblFname.Location = new Point(542, 551);
            lblFname.Name = "lblFname";
            lblFname.Size = new Size(97, 25);
            lblFname.TabIndex = 9;
            lblFname.Text = "First Name";
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Location = new Point(542, 624);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(95, 25);
            lblLname.TabIndex = 10;
            lblLname.Text = "Last Name";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(542, 691);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 11;
            lblAddress.Text = "Address";
            // 
            // lblMobile
            // 
            lblMobile.AutoSize = true;
            lblMobile.Location = new Point(542, 769);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(137, 25);
            lblMobile.TabIndex = 12;
            lblMobile.Text = "Mobile Number";
            // 
            // txtWorkNum
            // 
            txtWorkNum.Location = new Point(852, 833);
            txtWorkNum.Name = "txtWorkNum";
            txtWorkNum.Size = new Size(150, 31);
            txtWorkNum.TabIndex = 13;
            // 
            // lblWorkNum
            // 
            lblWorkNum.AutoSize = true;
            lblWorkNum.Location = new Point(542, 839);
            lblWorkNum.Name = "lblWorkNum";
            lblWorkNum.Size = new Size(124, 25);
            lblWorkNum.TabIndex = 15;
            lblWorkNum.Text = "Work Number";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(1154, 688);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 25);
            lblSearch.TabIndex = 16;
            lblSearch.Text = "Search: ";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1298, 682);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 31);
            txtSearch.TabIndex = 17;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1298, 739);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1653, 1267);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(lblWorkNum);
            Controls.Add(txtWorkNum);
            Controls.Add(lblMobile);
            Controls.Add(lblAddress);
            Controls.Add(lblLname);
            Controls.Add(lblFname);
            Controls.Add(txtMobileNum);
            Controls.Add(txtAddress);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(lblHeading);
            Controls.Add(btnExit);
            Controls.Add(btnDel);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnDel;
        private Button btnExit;
        private Label lblHeading;
        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtAddress;
        private TextBox txtMobileNum;
        private Label lblFname;
        private Label lblLname;
        private Label lblAddress;
        private Label lblMobile;
        private TextBox txtWorkNum;
        private Label lblWorkNum;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}
