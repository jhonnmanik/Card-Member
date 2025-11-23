namespace UTS_Jhon_Cholosian_Manik
{
    partial class FormView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNama = new Label();
            lblJenis = new Label();
            rdbBiasaView = new RadioButton();
            rdbPremiumView = new RadioButton();
            rdbVipView = new RadioButton();
            picView = new PictureBox();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)picView).BeginInit();
            SuspendLayout();
            // 
            // lblNama
            // 
            lblNama.BackColor = SystemColors.ButtonHighlight;
            lblNama.Location = new Point(12, 47);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(244, 34);
            lblNama.TabIndex = 0;
            // 
            // lblJenis
            // 
            lblJenis.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJenis.Location = new Point(12, 110);
            lblJenis.Name = "lblJenis";
            lblJenis.Size = new Size(180, 38);
            lblJenis.TabIndex = 1;
            lblJenis.Text = "Jenis Anggota:";
            // 
            // rdbBiasaView
            // 
            rdbBiasaView.AutoSize = true;
            rdbBiasaView.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbBiasaView.Location = new Point(46, 161);
            rdbBiasaView.Name = "rdbBiasaView";
            rdbBiasaView.Size = new Size(102, 36);
            rdbBiasaView.TabIndex = 2;
            rdbBiasaView.TabStop = true;
            rdbBiasaView.Text = "BIASA";
            rdbBiasaView.UseVisualStyleBackColor = true;
            // 
            // rdbPremiumView
            // 
            rdbPremiumView.AutoSize = true;
            rdbPremiumView.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbPremiumView.Location = new Point(46, 203);
            rdbPremiumView.Name = "rdbPremiumView";
            rdbPremiumView.Size = new Size(144, 36);
            rdbPremiumView.TabIndex = 3;
            rdbPremiumView.TabStop = true;
            rdbPremiumView.Text = "PREMIUM";
            rdbPremiumView.UseVisualStyleBackColor = true;
            // 
            // rdbVipView
            // 
            rdbVipView.AutoSize = true;
            rdbVipView.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbVipView.Location = new Point(46, 245);
            rdbVipView.Name = "rdbVipView";
            rdbVipView.Size = new Size(73, 36);
            rdbVipView.TabIndex = 4;
            rdbVipView.TabStop = true;
            rdbVipView.Text = "VIP";
            rdbVipView.UseVisualStyleBackColor = true;
            // 
            // picView
            // 
            picView.Location = new Point(333, 47);
            picView.Name = "picView";
            picView.Size = new Size(248, 274);
            picView.SizeMode = PictureBoxSizeMode.StretchImage;
            picView.TabIndex = 5;
            picView.TabStop = false;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(333, 396);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(248, 48);
            btnBack.TabIndex = 6;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 451);
            label1.Name = "label1";
            label1.Size = new Size(258, 38);
            label1.TabIndex = 7;
            label1.Text = "Jhon Cholosian Manik";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 479);
            label2.Name = "label2";
            label2.Size = new Size(258, 38);
            label2.TabIndex = 8;
            label2.Text = "NIM : 5243151056";
            // 
            // FormView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(604, 536);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(picView);
            Controls.Add(rdbVipView);
            Controls.Add(rdbPremiumView);
            Controls.Add(rdbBiasaView);
            Controls.Add(lblJenis);
            Controls.Add(lblNama);
            Name = "FormView";
            Text = "Data Anggota";
            Load += FormView_Load;
            ((System.ComponentModel.ISupportInitialize)picView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblJenis;
        private System.Windows.Forms.RadioButton rdbBiasaView;
        private System.Windows.Forms.RadioButton rdbPremiumView;
        private System.Windows.Forms.RadioButton rdbVipView;
        private System.Windows.Forms.PictureBox picView;
        private System.Windows.Forms.Button btnBack;
        private Label label1;
        private Label label2;
    }
}
