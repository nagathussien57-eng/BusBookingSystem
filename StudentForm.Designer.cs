namespace BusBookingSystem2
{
    partial class StudentForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTitle = new Label();
            dgvRoutes = new DataGridView();
            cmbRoute = new ComboBox();
            btnBook = new Button();
            btnCancel = new Button();
            lblStatus = new Label();
            label1 = new Label();
            cmbSeat = new ComboBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(196, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(520, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student-Book Your Seat";
            // 
            // dgvRoutes
            // 
            dataGridViewCellStyle3.BackColor = Color.AliceBlue;
            dgvRoutes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvRoutes.BackgroundColor = Color.White;
            dgvRoutes.BorderStyle = BorderStyle.None;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.GridColor = Color.LightGray;
            dgvRoutes.Location = new Point(99, 210);
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.RowHeadersWidth = 51;
            dgvRoutes.Size = new Size(367, 275);
            dgvRoutes.TabIndex = 1;
            // 
            // cmbRoute
            // 
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new Point(262, 117);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new Size(204, 28);
            cmbRoute.TabIndex = 2;
            cmbRoute.SelectedIndexChanged += cmbRoute_SelectedIndexChanged;
            // 
            // btnBook
            // 
            btnBook.BackColor = Color.LimeGreen;
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBook.ForeColor = Color.White;
            btnBook.Location = new Point(559, 210);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(204, 74);
            btnBook.TabIndex = 3;
            btnBook.Text = "Book Seat";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(559, 315);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(204, 72);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(559, 415);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(252, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Choose Your Route and Seat";
            lblStatus.Click += lblStatus_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(131, 118);
            label1.Name = "label1";
            label1.Size = new Size(115, 23);
            label1.TabIndex = 6;
            label1.Text = "Select Route:";
            label1.Click += label1_Click;
            // 
            // cmbSeat
            // 
            cmbSeat.FormattingEnabled = true;
            cmbSeat.Location = new Point(262, 162);
            cmbSeat.Name = "cmbSeat";
            cmbSeat.Size = new Size(204, 28);
            cmbSeat.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(131, 163);
            label2.Name = "label2";
            label2.Size = new Size(103, 23);
            label2.TabIndex = 8;
            label2.Text = "Select Seat:";
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(918, 520);
            Controls.Add(label2);
            Controls.Add(cmbSeat);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(btnCancel);
            Controls.Add(btnBook);
            Controls.Add(cmbRoute);
            Controls.Add(dgvRoutes);
            Controls.Add(lblTitle);
            Name = "StudentForm";
            Text = "StudentForm";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvRoutes;
        private ComboBox cmbRoute;
        private Button btnBook;
        private Button btnCancel;
        private Label lblStatus;
        private Label label1;
        private ComboBox cmbSeat;
        private Label label2;
    }
}