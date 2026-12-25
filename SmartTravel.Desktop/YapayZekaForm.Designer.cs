namespace SmartTravel.Desktop
{
    partial class YapayZekaForm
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
            cmbSehir = new DevExpress.XtraEditors.ComboBoxEdit();
            txtGun = new DevExpress.XtraEditors.TextEdit();
            cmbIlgi = new DevExpress.XtraEditors.ComboBoxEdit();
            txtButce = new DevExpress.XtraEditors.TextEdit();
            btnOner = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            memoSonuc = new DevExpress.XtraEditors.MemoEdit();
            lblDurum = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)cmbSehir.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbIlgi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtButce.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoSonuc.Properties).BeginInit();
            SuspendLayout();
            // 
            // cmbSehir
            // 
            cmbSehir.Location = new Point(32, 23);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbSehir.Size = new Size(192, 22);
            cmbSehir.TabIndex = 0;
            // 
            // txtGun
            // 
            txtGun.EditValue = "3";
            txtGun.Location = new Point(32, 79);
            txtGun.Name = "txtGun";
            txtGun.Size = new Size(192, 22);
            txtGun.TabIndex = 1;
            // 
            // cmbIlgi
            // 
            cmbIlgi.Location = new Point(322, 23);
            cmbIlgi.Name = "cmbIlgi";
            cmbIlgi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbIlgi.Size = new Size(178, 22);
            cmbIlgi.TabIndex = 2;
            // 
            // txtButce
            // 
            txtButce.EditValue = "5000";
            txtButce.Location = new Point(322, 79);
            txtButce.Name = "txtButce";
            txtButce.Size = new Size(178, 22);
            txtButce.TabIndex = 3;
            // 
            // btnOner
            // 
            btnOner.Location = new Point(585, 152);
            btnOner.Name = "btnOner";
            btnOner.Size = new Size(118, 36);
            btnOner.TabIndex = 4;
            btnOner.Text = "Rota Öner";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(585, 217);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(118, 36);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Rotayı Kaydet";
            // 
            // memoSonuc
            // 
            memoSonuc.Location = new Point(32, 142);
            memoSonuc.Name = "memoSonuc";
            memoSonuc.Size = new Size(468, 259);
            memoSonuc.TabIndex = 6;
            // 
            // lblDurum
            // 
            lblDurum.Location = new Point(603, 305);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 16);
            lblDurum.TabIndex = 7;
            // 
            // YapayZekaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(memoSonuc);
            Controls.Add(btnKaydet);
            Controls.Add(btnOner);
            Controls.Add(txtButce);
            Controls.Add(cmbIlgi);
            Controls.Add(txtGun);
            Controls.Add(cmbSehir);
            Name = "YapayZekaForm";
            Text = "YapayZekaForm";
            Load += YapayZekaForm_Load;
            ((System.ComponentModel.ISupportInitialize)cmbSehir.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtGun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbIlgi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtButce.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoSonuc.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.ComboBoxEdit cmbSehir;
        private DevExpress.XtraEditors.TextEdit txtGun;
        private DevExpress.XtraEditors.ComboBoxEdit cmbIlgi;
        private DevExpress.XtraEditors.TextEdit txtButce;
        private DevExpress.XtraEditors.SimpleButton btnOner;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.MemoEdit memoSonuc;
        private DevExpress.XtraEditors.LabelControl lblDurum;
    }
}