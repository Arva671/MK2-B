namespace Rental_PS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            grbdata = new GroupBox();
            label1 = new Label();
            nuddurasi = new NumericUpDown();
            btnreset = new Button();
            btnsewa = new Button();
            dtpmulai = new DateTimePicker();
            lblmulai = new Label();
            lblminimal = new Label();
            lbldurasi = new Label();
            cmbpilih = new ComboBox();
            lblpilih = new Label();
            lbljudul = new Label();
            pbtekken = new PictureBox();
            grbdata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nuddurasi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbtekken).BeginInit();
            SuspendLayout();
            // 
            // grbdata
            // 
            grbdata.Controls.Add(pbtekken);
            grbdata.Controls.Add(label1);
            grbdata.Controls.Add(nuddurasi);
            grbdata.Controls.Add(btnreset);
            grbdata.Controls.Add(btnsewa);
            grbdata.Controls.Add(dtpmulai);
            grbdata.Controls.Add(lblmulai);
            grbdata.Controls.Add(lblminimal);
            grbdata.Controls.Add(lbldurasi);
            grbdata.Controls.Add(cmbpilih);
            grbdata.Controls.Add(lblpilih);
            grbdata.Controls.Add(lbljudul);
            grbdata.Location = new Point(492, 90);
            grbdata.Name = "grbdata";
            grbdata.Size = new Size(942, 767);
            grbdata.TabIndex = 0;
            grbdata.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.Font = new Font("Segoe UI", 5.5F);
            label1.Location = new Point(333, 723);
            label1.Name = "label1";
            label1.Size = new Size(220, 20);
            label1.TabIndex = 16;
            label1.Text = "*datang sesuai jadwal hari ya :)*";
            // 
            // nuddurasi
            // 
            nuddurasi.Location = new Point(78, 400);
            nuddurasi.Name = "nuddurasi";
            nuddurasi.Size = new Size(379, 39);
            nuddurasi.TabIndex = 15;
            // 
            // btnreset
            // 
            btnreset.BackColor = SystemColors.ActiveCaption;
            btnreset.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnreset.Location = new Point(274, 654);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(150, 46);
            btnreset.TabIndex = 12;
            btnreset.Text = "RESET";
            btnreset.UseVisualStyleBackColor = false;
            btnreset.Click += BtnReset_Click;
            // 
            // btnsewa
            // 
            btnsewa.BackColor = SystemColors.ActiveCaption;
            btnsewa.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsewa.Location = new Point(78, 654);
            btnsewa.Name = "btnsewa";
            btnsewa.Size = new Size(150, 46);
            btnsewa.TabIndex = 11;
            btnsewa.Text = "SEWA";
            btnsewa.UseVisualStyleBackColor = false;
            btnsewa.Click += BtnSewa_Click;
            // 
            // dtpmulai
            // 
            dtpmulai.Location = new Point(78, 568);
            dtpmulai.Name = "dtpmulai";
            dtpmulai.Size = new Size(388, 39);
            dtpmulai.TabIndex = 9;
            dtpmulai.ValueChanged += DateTimePicker1_ValueChanged;
            // 
            // lblmulai
            // 
            lblmulai.AutoSize = true;
            lblmulai.BackColor = SystemColors.ButtonFace;
            lblmulai.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblmulai.Location = new Point(78, 506);
            lblmulai.Name = "lblmulai";
            lblmulai.Size = new Size(218, 45);
            lblmulai.TabIndex = 6;
            lblmulai.Text = "Hari Bermain";
            // 
            // lblminimal
            // 
            lblminimal.AutoSize = true;
            lblminimal.BackColor = SystemColors.ButtonFace;
            lblminimal.Font = new Font("Segoe UI", 5.5F);
            lblminimal.Location = new Point(78, 443);
            lblminimal.Name = "lblminimal";
            lblminimal.Size = new Size(112, 20);
            lblminimal.TabIndex = 5;
            lblminimal.Text = "*minimal 1jam*";
            lblminimal.Click += label4_Click;
            // 
            // lbldurasi
            // 
            lbldurasi.AutoSize = true;
            lbldurasi.BackColor = SystemColors.ButtonFace;
            lbldurasi.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbldurasi.ForeColor = SystemColors.ControlText;
            lbldurasi.Location = new Point(78, 352);
            lbldurasi.Name = "lbldurasi";
            lbldurasi.Size = new Size(351, 45);
            lbldurasi.TabIndex = 3;
            lbldurasi.Text = "Durasi Bermain \"Jam\"";
            // 
            // cmbpilih
            // 
            cmbpilih.FormattingEnabled = true;
            cmbpilih.Items.AddRange(new object[] { "PS 5 - Rp. 15.000/Jam", "PS 4 - Rp. 10.000/Jam", "PS 3 - Rp. 6.000/Jam", "PS 2 - Rp. 4.000/Jam" });
            cmbpilih.Location = new Point(78, 263);
            cmbpilih.Name = "cmbpilih";
            cmbpilih.Size = new Size(379, 40);
            cmbpilih.TabIndex = 2;
            // 
            // lblpilih
            // 
            lblpilih.AutoSize = true;
            lblpilih.BackColor = SystemColors.ButtonFace;
            lblpilih.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpilih.Location = new Point(78, 202);
            lblpilih.Name = "lblpilih";
            lblpilih.Size = new Size(198, 45);
            lblpilih.TabIndex = 1;
            lblpilih.Text = "Pilih Konsol";
            // 
            // lbljudul
            // 
            lbljudul.AutoSize = true;
            lbljudul.BackColor = Color.CornflowerBlue;
            lbljudul.Font = new Font("Segoe UI Black", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbljudul.Location = new Point(220, 0);
            lbljudul.Name = "lbljudul";
            lbljudul.Size = new Size(634, 71);
            lbljudul.TabIndex = 0;
            lbljudul.Text = "RENTAL PLAYSTATION";
            // 
            // pbtekken
            // 
            pbtekken.Image = (Image)resources.GetObject("pbtekken.Image");
            pbtekken.Location = new Point(550, 214);
            pbtekken.Name = "pbtekken";
            pbtekken.Size = new Size(358, 472);
            pbtekken.TabIndex = 17;
            pbtekken.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2006, 1165);
            Controls.Add(grbdata);
            Name = "Form1";
            Text = "Form1";
            grbdata.ResumeLayout(false);
            grbdata.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nuddurasi).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbtekken).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbdata;
        private Label lbljudul;
        private Label lblpilih;
        private Label lbldurasi;
        private ComboBox cmbpilih;
        private Label lblminimal;
        private DateTimePicker dtpmulai;
        private Label lblmulai;
        private Button btnreset;
        private Button btnsewa;
        private NumericUpDown nuddurasi;
        private Label label1;
        private PictureBox pbtekken;
    }
}
