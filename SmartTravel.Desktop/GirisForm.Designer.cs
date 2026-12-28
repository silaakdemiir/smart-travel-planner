namespace SmartTravel.Desktop
{
    partial class GirisForm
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtEposta = new DevExpress.XtraEditors.TextEdit();
            txtSifre = new DevExpress.XtraEditors.TextEdit();
            btnGiris = new DevExpress.XtraEditors.SimpleButton();
            btnKayit = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Appearance.Options.UseTextOptions = true;
            lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBaslik.Location = new Point(0, 50);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(480, 50);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = " ✈️Seyahat Rehberi";
            lblBaslik.Click += lblBaslik_Click;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(70, 130);
            txtEposta.Name = "txtEposta";
            txtEposta.Properties.NullValuePrompt = "E-posta";
            txtEposta.Size = new Size(320, 22);
            txtEposta.TabIndex = 1;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(70, 185);
            txtSifre.Name = "txtSifre";
            txtSifre.Properties.NullValuePrompt = "Şifre";
            txtSifre.Properties.PasswordChar = '*';
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Size = new Size(320, 22);
            txtSifre.TabIndex = 2;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(70, 260);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(320, 45);
            btnGiris.TabIndex = 3;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            // 
            // btnKayit
            // 
            btnKayit.Location = new Point(70, 315);
            btnKayit.Name = "btnKayit";
            btnKayit.Size = new Size(320, 45);
            btnKayit.TabIndex = 4;
            btnKayit.Text = "Kayıt Ol";
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 430);
            Controls.Add(btnKayit);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtEposta);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seyahat Rehberi - Giriş";
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.SimpleButton btnKayit;
    }
}