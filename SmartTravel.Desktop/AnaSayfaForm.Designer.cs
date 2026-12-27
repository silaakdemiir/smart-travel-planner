namespace SmartTravel.Desktop
{
    partial class AnaSayfaForm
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
            lblIstatistik = new DevExpress.XtraEditors.LabelControl();
            tileControl1 = new DevExpress.XtraEditors.TileControl();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(56, 44);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(75, 16);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "labelControl1";
            // 
            // lblIstatistik
            // 
            lblIstatistik.Location = new Point(56, 92);
            lblIstatistik.Name = "lblIstatistik";
            lblIstatistik.Size = new Size(75, 16);
            lblIstatistik.TabIndex = 1;
            lblIstatistik.Text = "labelControl2";
            // 
            // tileControl1
            // 
            tileControl1.Location = new Point(56, 142);
            tileControl1.Name = "tileControl1";
            tileControl1.Size = new Size(300, 188);
            tileControl1.TabIndex = 2;
            tileControl1.Text = "tileControl1";
            // 
            // AnaSayfaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tileControl1);
            Controls.Add(lblIstatistik);
            Controls.Add(lblBaslik);
            Name = "AnaSayfaForm";
            Text = "AnaSayfaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblIstatistik;
        private DevExpress.XtraEditors.TileControl tileControl1;
    }
}