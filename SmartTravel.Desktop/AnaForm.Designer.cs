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
            ((System.ComponentModel.ISupportInitialize)gridSehirler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // gridSehirler
            // 
            gridSehirler.Location = new Point(12, 24);
            gridSehirler.MainView = gridView1;
            gridSehirler.Name = "gridSehirler";
            gridSehirler.Size = new Size(500, 250);
            gridSehirler.TabIndex = 0;
            gridSehirler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridSehirler;
            gridView1.Name = "gridView1";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(604, 24);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(118, 36);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Yeni Şehir";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(604, 128);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(118, 36);
            btnSil.TabIndex = 2;
            btnSil.Text = "Seçileni Sil";
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(604, 226);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(118, 36);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnYenile);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(gridSehirler);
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
    }
}