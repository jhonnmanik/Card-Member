namespace UTS_Jhon_Cholosian_Manik
{
    partial class FormDaftar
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
            btnDaftar = new Button();
            btnPilih = new Button();
            picFoto = new PictureBox();
            lblNama = new Label();
            txtNama = new TextBox();
            lblJenis = new Label();
            grpJenis = new GroupBox();
            rdbVip = new RadioButton();
            rdbPremium = new RadioButton();
            rdbBiasa = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            grpJenis.SuspendLayout();
            SuspendLayout();
            // 
            // btnDaftar
            // 
            btnDaftar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDaftar.Location = new Point(341, 440);
            btnDaftar.Name = "btnDaftar";
            btnDaftar.Size = new Size(230, 57);
            btnDaftar.TabIndex = 0;
            btnDaftar.Text = "DAFTAR";
            btnDaftar.UseVisualStyleBackColor = true;
            btnDaftar.Click += btnDaftar_Click;
            // 
            // btnPilih
            // 
            btnPilih.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPilih.Location = new Point(341, 356);
            btnPilih.Name = "btnPilih";
            btnPilih.Size = new Size(230, 62);
            btnPilih.TabIndex = 1;
            btnPilih.Text = "PILIH GAMBAR";
            btnPilih.UseVisualStyleBackColor = true;
            btnPilih.Click += btnPilih_Click;
            // 
            // picFoto
            // 
            picFoto.BackColor = SystemColors.Control;
            picFoto.BackgroundImageLayout = ImageLayout.None;
            picFoto.Location = new Point(341, 34);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(230, 300);
            picFoto.TabIndex = 2;
            picFoto.TabStop = false;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNama.Location = new Point(12, 34);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(174, 32);
            lblNama.TabIndex = 3;
            lblNama.Text = "Nama Lengkap";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(12, 81);
            txtNama.Multiline = true;
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(262, 48);
            txtNama.TabIndex = 4;
            // 
            // lblJenis
            // 
            lblJenis.AutoSize = true;
            lblJenis.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJenis.Location = new Point(12, 132);
            lblJenis.Name = "lblJenis";
            lblJenis.Size = new Size(214, 32);
            lblJenis.TabIndex = 5;
            lblJenis.Text = "Jenis Keanggotaan";
            // 
            // grpJenis
            // 
            grpJenis.Controls.Add(rdbVip);
            grpJenis.Controls.Add(rdbPremium);
            grpJenis.Controls.Add(rdbBiasa);
            grpJenis.Location = new Point(12, 167);
            grpJenis.Name = "grpJenis";
            grpJenis.Size = new Size(262, 182);
            grpJenis.TabIndex = 6;
            grpJenis.TabStop = false;
            // 
            // rdbVip
            // 
            rdbVip.AutoSize = true;
            rdbVip.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbVip.Location = new Point(6, 131);
            rdbVip.Name = "rdbVip";
            rdbVip.Size = new Size(73, 36);
            rdbVip.TabIndex = 2;
            rdbVip.TabStop = true;
            rdbVip.Text = "VIP";
            rdbVip.UseVisualStyleBackColor = true;
            // 
            // rdbPremium
            // 
            rdbPremium.AutoSize = true;
            rdbPremium.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbPremium.Location = new Point(6, 82);
            rdbPremium.Name = "rdbPremium";
            rdbPremium.Size = new Size(135, 36);
            rdbPremium.TabIndex = 1;
            rdbPremium.TabStop = true;
            rdbPremium.Text = "Premium";
            rdbPremium.UseVisualStyleBackColor = true;
            // 
            // rdbBiasa
            // 
            rdbBiasa.AutoSize = true;
            rdbBiasa.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbBiasa.Location = new Point(6, 30);
            rdbBiasa.Name = "rdbBiasa";
            rdbBiasa.Size = new Size(93, 36);
            rdbBiasa.TabIndex = 0;
            rdbBiasa.TabStop = true;
            rdbBiasa.Text = "Biasa";
            rdbBiasa.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 458);
            label1.Name = "label1";
            label1.Size = new Size(185, 25);
            label1.TabIndex = 7;
            label1.Text = "Jhon Cholosian Manik";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 483);
            label2.Name = "label2";
            label2.Size = new Size(160, 25);
            label2.TabIndex = 8;
            label2.Text = "NIM : 5243151056";
            // 
            // FormDaftar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(583, 519);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(grpJenis);
            Controls.Add(lblJenis);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(picFoto);
            Controls.Add(btnPilih);
            Controls.Add(btnDaftar);
            Name = "FormDaftar";
            Text = "Pendaftaran Anggota";
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            grpJenis.ResumeLayout(false);
            grpJenis.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDaftar;
        private Button btnPilih;
        private PictureBox picFoto;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblJenis;
        private GroupBox grpJenis;
        private RadioButton rdbVip;
        private RadioButton rdbPremium;
        private RadioButton rdbBiasa;
        private Label label1;
        private Label label2;
    }
}
