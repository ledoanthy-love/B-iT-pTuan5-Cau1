namespace BàiTậpTuan5
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.lblTempTitle = new System.Windows.Forms.Label();
            this.lblWindTitle = new System.Windows.Forms.Label();
            this.lblUpdatedTitle = new System.Windows.Forms.Label();
            this.cboCity = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtLon = new System.Windows.Forms.TextBox();
            this.txtLat = new System.Windows.Forms.TextBox();
            this.lblTempValue = new System.Windows.Forms.Label();
            this.lblWindValue = new System.Windows.Forms.Label();
            this.lblUpdatedValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.fadeTimer = new System.Windows.Forms.Timer(this.components);
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblLon = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTempTitle
            // 
            this.lblTempTitle.AutoSize = true;
            this.lblTempTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempTitle.Location = new System.Drawing.Point(121, 101);
            this.lblTempTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTempTitle.Name = "lblTempTitle";
            this.lblTempTitle.Size = new System.Drawing.Size(84, 25);
            this.lblTempTitle.TabIndex = 0;
            this.lblTempTitle.Text = "Nhiệt độ";
            // 
            // lblWindTitle
            // 
            this.lblWindTitle.AutoSize = true;
            this.lblWindTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWindTitle.Location = new System.Drawing.Point(121, 165);
            this.lblWindTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWindTitle.Name = "lblWindTitle";
            this.lblWindTitle.Size = new System.Drawing.Size(42, 25);
            this.lblWindTitle.TabIndex = 1;
            this.lblWindTitle.Text = "Gió";
            // 
            // lblUpdatedTitle
            // 
            this.lblUpdatedTitle.AutoSize = true;
            this.lblUpdatedTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdatedTitle.Location = new System.Drawing.Point(121, 231);
            this.lblUpdatedTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUpdatedTitle.Name = "lblUpdatedTitle";
            this.lblUpdatedTitle.Size = new System.Drawing.Size(122, 25);
            this.lblUpdatedTitle.TabIndex = 2;
            this.lblUpdatedTitle.Text = "Cập nhật lúc";
            // 
            // cboCity
            // 
            this.cboCity.FormattingEnabled = true;
            this.cboCity.Items.AddRange(new object[] {
            "Hà Nội",
            "TP Hồ Chí Minh",
            "Đà Nẵng",
            "Khác"});
            this.cboCity.Location = new System.Drawing.Point(127, 288);
            this.cboCity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboCity.Name = "cboCity";
            this.cboCity.Size = new System.Drawing.Size(160, 24);
            this.cboCity.TabIndex = 3;
            this.cboCity.SelectedIndexChanged += new System.EventHandler(this.cboCity_SelectedIndexChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(171, 432);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 44);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Cập nhật lại dữ liệu";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.fadeTimer_Tick);
            // 
            // txtLon
            // 
            this.txtLon.Location = new System.Drawing.Point(248, 351);
            this.txtLon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLon.Name = "txtLon";
            this.txtLon.Size = new System.Drawing.Size(132, 22);
            this.txtLon.TabIndex = 5;
            // 
            // txtLat
            // 
            this.txtLat.Location = new System.Drawing.Point(604, 353);
            this.txtLat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLat.Name = "txtLat";
            this.txtLat.Size = new System.Drawing.Size(132, 22);
            this.txtLat.TabIndex = 6;
            // 
            // lblTempValue
            // 
            this.lblTempValue.AutoSize = true;
            this.lblTempValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempValue.Location = new System.Drawing.Point(304, 101);
            this.lblTempValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTempValue.Name = "lblTempValue";
            this.lblTempValue.Size = new System.Drawing.Size(35, 25);
            this.lblTempValue.TabIndex = 7;
            this.lblTempValue.Text = "°C";
            // 
            // lblWindValue
            // 
            this.lblWindValue.AutoSize = true;
            this.lblWindValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWindValue.Location = new System.Drawing.Point(304, 159);
            this.lblWindValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWindValue.Name = "lblWindValue";
            this.lblWindValue.Size = new System.Drawing.Size(44, 25);
            this.lblWindValue.TabIndex = 8;
            this.lblWindValue.Text = "m/s";
            // 
            // lblUpdatedValue
            // 
            this.lblUpdatedValue.AutoSize = true;
            this.lblUpdatedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdatedValue.Location = new System.Drawing.Point(304, 231);
            this.lblUpdatedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUpdatedValue.Name = "lblUpdatedValue";
            this.lblUpdatedValue.Size = new System.Drawing.Size(217, 25);
            this.lblUpdatedValue.TabIndex = 9;
            this.lblUpdatedValue.Text = "HH:mm:ss dd/MM/yyyy";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(335, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(374, 39);
            this.label1.TabIndex = 10;
            this.label1.Text = "API Thời tiết Việt Nam";
            // 
            // lblIcon
            // 
            this.lblIcon.AutoSize = true;
            this.lblIcon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIcon.Location = new System.Drawing.Point(416, 103);
            this.lblIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(49, 25);
            this.lblIcon.TabIndex = 11;
            this.lblIcon.Text = "Icon";
            // 
            // lblLon
            // 
            this.lblLon.AutoSize = true;
            this.lblLon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLon.Location = new System.Drawing.Point(123, 348);
            this.lblLon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLon.Name = "lblLon";
            this.lblLon.Size = new System.Drawing.Size(79, 25);
            this.lblLon.TabIndex = 12;
            this.lblLon.Text = "Kinh độ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(508, 351);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "Vĩ độ";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblLon);
            this.Controls.Add(this.lblIcon);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblUpdatedValue);
            this.Controls.Add(this.lblWindValue);
            this.Controls.Add(this.lblTempValue);
            this.Controls.Add(this.txtLat);
            this.Controls.Add(this.txtLon);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.cboCity);
            this.Controls.Add(this.lblUpdatedTitle);
            this.Controls.Add(this.lblWindTitle);
            this.Controls.Add(this.lblTempTitle);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form2";
            this.Text = "Thời tiết";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTempTitle;
        private System.Windows.Forms.Label lblWindTitle;
        private System.Windows.Forms.Label lblUpdatedTitle;
        private System.Windows.Forms.ComboBox cboCity;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtLon;
        private System.Windows.Forms.TextBox txtLat;
        private System.Windows.Forms.Label lblTempValue;
        private System.Windows.Forms.Label lblWindValue;
        private System.Windows.Forms.Label lblUpdatedValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer fadeTimer;
        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblLon;
        private System.Windows.Forms.Label label2;
    }
}