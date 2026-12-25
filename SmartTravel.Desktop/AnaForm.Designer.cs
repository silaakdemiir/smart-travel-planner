namespace SmartTravel.Desktop
{
    partial class AnaForm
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
            gridSehirler = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnMekanlar = new DevExpress.XtraEditors.SimpleButton();
            btnRotalar = new DevExpress.XtraEditors.SimpleButton();
            btnAsistan = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridSehirler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // gridSehirler
            // 
            gridSehirler.EmbeddedNavigator.Margin = new Padding(3, 2, 3, 2);
            gridSehirler.Location = new Point(10, 19);
            gridSehirler.MainView = gridView1;
            gridSehirler.Margin = new Padding(3, 2, 3, 2);
            gridSehirler.Name = "gridSehirler";
            gridSehirler.Size = new Size(438, 200);
            gridSehirler.TabIndex = 0;
            gridSehirler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.DetailHeight = 280;
            gridView1.GridControl = gridSehirler;
            gridView1.Name = "gridView1";
            gridView1.OptionsEditForm.PopupEditFormWidth = 700;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(528, 19);
            btnEkle.Margin = new Padding(3, 2, 3, 2);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(103, 29);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Yeni Şehir";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(528, 72);
            btnSil.Margin = new Padding(3, 2, 3, 2);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(103, 29);
            btnSil.TabIndex = 2;
            btnSil.Text = "Seçileni Sil";
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(528, 131);
            btnYenile.Margin = new Padding(3, 2, 3, 2);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(103, 29);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            // 
            // btnMekanlar
            // 
            btnMekanlar.Location = new Point(528, 187);
            btnMekanlar.Name = "btnMekanlar";
            btnMekanlar.Size = new Size(103, 32);
            btnMekanlar.TabIndex = 4;
            btnMekanlar.Text = "Mekanlar";
            // 
            // btnRotalar
            // 
            btnRotalar.Location = new Point(12, 246);
            btnRotalar.Name = "btnRotalar";
            btnRotalar.Size = new Size(103, 32);
            btnRotalar.TabIndex = 10;
            btnRotalar.Text = "Rotalarım";
            // 
            // btnAsistan
            // 
            btnAsistan.Location = new Point(148, 246);
            btnAsistan.Name = "btnAsistan";
            btnAsistan.Size = new Size(118, 32);
            btnAsistan.TabIndex = 11;
            btnAsistan.Text = "Akıllı Asistan";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 360);
            Controls.Add(btnAsistan);
            Controls.Add(btnRotalar);
            Controls.Add(btnMekanlar);
            Controls.Add(btnYenile);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(gridSehirler);
            Margin = new Padding(3, 2, 3, 2);
            Name = "AnaForm";
            Text = "AnaForm";
            ((System.ComponentModel.ISupportInitialize)gridSehirler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridSehirler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnMekanlar;
        private DevExpress.XtraEditors.SimpleButton btnRotalar;
        private DevExpress.XtraEditors.SimpleButton btnAsistan;
    }
}