namespace BusBookingSystem2
{
    partial class AdminForm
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
            label1 = new Label();
            lblFrom = new Label();
            lblTo = new Label();
            lblTime = new Label();
            lblSeats = new Label();
            txtTime = new TextBox();
            txtTo = new TextBox();
            txtFrom = new TextBox();
            btnAddRoute = new Button();
            dgvRoutes = new DataGridView();
            btnBack = new Button();
            txtSeats = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 9);
            label1.Name = "label1";
            label1.Size = new Size(284, 31);
            label1.TabIndex = 0;
            label1.Text = "Admin Panel - Add Route";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.Location = new Point(104, 70);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(50, 20);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From:";
            lblFrom.Click += lblFrom_Click;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.Location = new Point(288, 70);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(30, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(455, 70);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(48, 20);
            lblTime.TabIndex = 3;
            lblTime.Text = "Time:";
            // 
            // lblSeats
            // 
            lblSeats.AutoSize = true;
            lblSeats.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeats.Location = new Point(641, 70);
            lblSeats.Name = "lblSeats";
            lblSeats.Size = new Size(50, 20);
            lblSeats.TabIndex = 4;
            lblSeats.Text = "Seats:";
            lblSeats.Click += lblSeats_Click;
            // 
            // txtTime
            // 
            txtTime.Location = new Point(419, 93);
            txtTime.Multiline = true;
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(120, 30);
            txtTime.TabIndex = 6;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(247, 93);
            txtTo.Multiline = true;
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(120, 30);
            txtTo.TabIndex = 7;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(69, 93);
            txtFrom.Multiline = true;
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(120, 30);
            txtFrom.TabIndex = 8;
            // 
            // btnAddRoute
            // 
            btnAddRoute.BackColor = Color.Green;
            btnAddRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddRoute.ForeColor = Color.White;
            btnAddRoute.Location = new Point(34, 144);
            btnAddRoute.Name = "btnAddRoute";
            btnAddRoute.Size = new Size(120, 30);
            btnAddRoute.TabIndex = 9;
            btnAddRoute.Text = "Add Route";
            btnAddRoute.UseVisualStyleBackColor = false;
            btnAddRoute.Click += btnAddRoute_Click;
            // 
            // dgvRoutes
            // 
            dgvRoutes.BackgroundColor = Color.White;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.Location = new Point(34, 180);
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.RowHeadersWidth = 51;
            dgvRoutes.Size = new Size(633, 230);
            dgvRoutes.TabIndex = 10;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkBlue;
            btnBack.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(34, 416);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // txtSeats
            // 
            txtSeats.Location = new Point(605, 93);
            txtSeats.Multiline = true;
            txtSeats.Name = "txtSeats";
            txtSeats.Size = new Size(122, 30);
            txtSeats.TabIndex = 5;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(852, 500);
            Controls.Add(btnBack);
            Controls.Add(dgvRoutes);
            Controls.Add(btnAddRoute);
            Controls.Add(txtFrom);
            Controls.Add(txtTo);
            Controls.Add(txtTime);
            Controls.Add(txtSeats);
            Controls.Add(lblSeats);
            Controls.Add(lblTime);
            Controls.Add(lblTo);
            Controls.Add(lblFrom);
            Controls.Add(label1);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblFrom;
        private Label lblTo;
        private Label lblTime;
        private Label lblSeats;
        private TextBox txtTime;
        private TextBox txtTo;
        private TextBox txtFrom;
        private Button btnAddRoute;
        private DataGridView dgvRoutes;
        private Button btnBack;
        private TextBox txtSeats;
    }
}