namespace SmartTravel.Desktop
{
    partial class RotaForm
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
            gridRotalar = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridRotaMekanlari = new DevExpress.XtraGrid.GridControl();
            gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnRotaEkle = new DevExpress.XtraEditors.SimpleButton();
            btnRotaSil = new DevExpress.XtraEditors.SimpleButton();
            btnMekanEkle = new DevExpress.XtraEditors.SimpleButton();
            btnMekanCikar = new DevExpress.XtraEditors.SimpleButton();
            cmbMekan = new DevExpress.XtraEditors.ComboBoxEdit();
            txtGun = new DevExpress.XtraEditors.TextEdit();
            lblMaliyet = new DevExpress.XtraEditors.LabelControl();
            btnPdf = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridRotalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridRotaMekanlari).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbMekan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtGun.Properties).BeginInit();
            SuspendLayout();
            // 
            // gridRotalar
            // 
            gridRotalar.EmbeddedNavigator.Margin = new Padding(3, 2, 3, 2);
            gridRotalar.Location = new Point(10, 10);
            gridRotalar.MainView = gridView1;
            gridRotalar.Margin = new Padding(3, 2, 3, 2);
            gridRotalar.Name = "gridRotalar";
            gridRotalar.Size = new Size(438, 149);
            gridRotalar.TabIndex = 0;
            gridRotalar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.DetailHeight = 280;
            gridView1.GridControl = gridRotalar;
            gridView1.Name = "gridView1";
            gridView1.OptionsEditForm.PopupEditFormWidth = 700;
            // 
            // gridRotaMekanlari
            // 
            gridRotaMekanlari.EmbeddedNavigator.Margin = new Padding(3, 2, 3, 2);
            gridRotaMekanlari.Location = new Point(10, 213);
            gridRotaMekanlari.MainView = gridView2;
            gridRotaMekanlari.Margin = new Padding(3, 2, 3, 2);
            gridRotaMekanlari.Name = "gridRotaMekanlari";
            gridRotaMekanlari.Size = new Size(438, 136);
            gridRotaMekanlari.TabIndex = 1;
            gridRotaMekanlari.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView2 });
            // 
            // gridView2
            // 
            gridView2.DetailHeight = 280;
            gridView2.GridControl = gridRotaMekanlari;
            gridView2.Name = "gridView2";
            gridView2.OptionsEditForm.PopupEditFormWidth = 700;
            // 
            // btnRotaEkle
            // 
            btnRotaEkle.Location = new Point(549, 11);
            btnRotaEkle.Margin = new Padding(3, 2, 3, 2);
            btnRotaEkle.Name = "btnRotaEkle";
            btnRotaEkle.Size = new Size(103, 29);
            btnRotaEkle.TabIndex = 2;
            btnRotaEkle.Text = "Yeni Rota";
            // 
            // btnRotaSil
            // 
            btnRotaSil.Location = new Point(549, 68);
            btnRotaSil.Margin = new Padding(3, 2, 3, 2);
            btnRotaSil.Name = "btnRotaSil";
            btnRotaSil.Size = new Size(103, 29);
            btnRotaSil.TabIndex = 3;
            btnRotaSil.Text = "Rotayı Sil";
            // 
            // btnMekanEkle
            // 
            btnMekanEkle.Location = new Point(549, 170);
            btnMekanEkle.Margin = new Padding(3, 2, 3, 2);
            btnMekanEkle.Name = "btnMekanEkle";
            btnMekanEkle.Size = new Size(103, 29);
            btnMekanEkle.TabIndex = 4;
            btnMekanEkle.Text = "Rotaya Ekle";
            // 
            // btnMekanCikar
            // 
            btnMekanCikar.Location = new Point(549, 213);
            btnMekanCikar.Margin = new Padding(3, 2, 3, 2);
            btnMekanCikar.Name = "btnMekanCikar";
            btnMekanCikar.Size = new Size(103, 29);
            btnMekanCikar.TabIndex = 5;
            btnMekanCikar.Text = "Seçileni Çıkar";
            // 
            // cmbMekan
            // 
            cmbMekan.Location = new Point(10, 177);
            cmbMekan.Margin = new Padding(3, 2, 3, 2);
            cmbMekan.Name = "cmbMekan";
            cmbMekan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbMekan.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbMekan.Size = new Size(136, 22);
            cmbMekan.TabIndex = 6;
            // 
            // txtGun
            // 
            txtGun.EditValue = "1";
            txtGun.Location = new Point(167, 177);
            txtGun.Margin = new Padding(3, 2, 3, 2);
            txtGun.Name = "txtGun";
            txtGun.Size = new Size(136, 22);
            txtGun.TabIndex = 7;
            // 
            // lblMaliyet
            // 
            lblMaliyet.Location = new Point(573, 262);
            lblMaliyet.Margin = new Padding(3, 2, 3, 2);
            lblMaliyet.Name = "lblMaliyet";
            lblMaliyet.Size = new Size(48, 16);
            lblMaliyet.TabIndex = 8;
            lblMaliyet.Text = "Toplam:";
            // 
            // btnPdf
            // 
            btnPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPdf.Location = new Point(549, 312);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(103, 36);
            btnPdf.TabIndex = 9;
            btnPdf.Text = "PDF Aktar";
            btnPdf.Click += simpleButton1_Click;
            // 
            // RotaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 360);
            Controls.Add(btnPdf);
            Controls.Add(lblMaliyet);
            Controls.Add(txtGun);
            Controls.Add(cmbMekan);
            Controls.Add(btnMekanCikar);
            Controls.Add(btnMekanEkle);
            Controls.Add(btnRotaSil);
            Controls.Add(btnRotaEkle);
            Controls.Add(gridRotaMekanlari);
            Controls.Add(gridRotalar);
            Margin = new Padding(3, 2, 3, 2);
            Name = "RotaForm";
            Text = "RotaForm";
            ((System.ComponentModel.ISupportInitialize)gridRotalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridRotaMekanlari).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbMekan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtGun.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridRotalar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.GridControl gridRotaMekanlari;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraEditors.SimpleButton btnRotaEkle;
        private DevExpress.XtraEditors.SimpleButton btnRotaSil;
        private DevExpress.XtraEditors.SimpleButton btnMekanEkle;
        private DevExpress.XtraEditors.SimpleButton btnMekanCikar;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMekan;
        private DevExpress.XtraEditors.TextEdit txtGun;
        private DevExpress.XtraEditors.LabelControl lblMaliyet;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
    }
}