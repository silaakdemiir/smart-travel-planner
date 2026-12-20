namespace SmartTravel.Desktop
{
    partial class MekanForm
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
            gridMekanlar = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)cmbSehir.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridMekanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // cmbSehir
            // 
            cmbSehir.Location = new Point(41, 12);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbSehir.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbSehir.Size = new Size(156, 22);
            cmbSehir.TabIndex = 0;
            // 
            // gridMekanlar
            // 
            gridMekanlar.Location = new Point(41, 52);
            gridMekanlar.MainView = gridView1;
            gridMekanlar.Name = "gridMekanlar";
            gridMekanlar.Size = new Size(500, 250);
            gridMekanlar.TabIndex = 1;
            gridMekanlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridMekanlar;
            gridView1.Name = "gridView1";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(625, 52);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(118, 36);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Yeni Mekan";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(625, 157);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(118, 36);
            btnSil.TabIndex = 3;
            btnSil.Text = "Seçileni Sil";
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(625, 266);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(118, 36);
            btnYenile.TabIndex = 4;
            btnYenile.Text = "Yenile";
            // 
            // MekanForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnYenile);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(gridMekanlar);
            Controls.Add(cmbSehir);
            Name = "MekanForm";
            Text = "MekanForm";
            ((System.ComponentModel.ISupportInitialize)cmbSehir.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridMekanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.ComboBoxEdit cmbSehir;
        private DevExpress.XtraGrid.GridControl gridMekanlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
    }
}