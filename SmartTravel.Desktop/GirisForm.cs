using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class GirisForm : DevExpress.XtraEditors.XtraForm
    {
        private IKullaniciServisi _kullaniciServisi;

        public GirisForm()
        {
            InitializeComponent();
            FormuDuzenle();

            AppDbContext context = new AppDbContext();
            context.Database.Migrate();
            Repository<Kullanici> repository = new Repository<Kullanici>(context);
            _kullaniciServisi = new KullaniciServisi(repository);

            btnGiris.Click -= btnGiris_Click;
            btnGiris.Click += btnGiris_Click;
            btnKayit.Click -= btnKayit_Click;
            btnKayit.Click += btnKayit_Click;
        }

        private void FormuDuzenle()
        {
            this.ClientSize = new Size(500, 390);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 18);
            lblBaslik.Appearance.ForeColor = Color.FromArgb(0, 105, 148);
            lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblBaslik.Appearance.Options.UseTextOptions = true;
            lblBaslik.Location = new Point(0, 30);
            lblBaslik.Size = new Size(500, 55);

            txtEposta.Properties.NullValuePrompt = "E-posta";
            txtEposta.Properties.Appearance.Font = new Font("Segoe UI", 11);
            txtEposta.Location = new Point(70, 110);
            txtEposta.Width = 360;

            txtSifre.Properties.NullValuePrompt = "Şifre";
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Properties.Appearance.Font = new Font("Segoe UI", 11);
            txtSifre.Location = new Point(70, 160);
            txtSifre.Width = 360;

            btnGiris.Appearance.Font = new Font("Segoe UI Semibold", 11);
            btnGiris.Appearance.BackColor = Color.FromArgb(0, 120, 215);
            btnGiris.Appearance.ForeColor = Color.White;
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Location = new Point(70, 230);
            btnGiris.Size = new Size(360, 48);

            btnKayit.Appearance.Font = new Font("Segoe UI", 11);
            btnKayit.Location = new Point(70, 290);
            btnKayit.Size = new Size(360, 48);
        }

        private void btnGiris_Click(object? sender, EventArgs e)
        {
            try
            {
                Kullanici? kullanici = _kullaniciServisi.GirisYap(txtEposta.Text, txtSifre.Text);

                if (kullanici == null)
                {
                    MessageBox.Show("E-posta veya şifre hatalı.", "Giriş Başarısız");
                    return;
                }

                AnaPanel ana = new AnaPanel(kullanici);
                this.Hide();
                ana.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnKayit_Click(object? sender, EventArgs e)
        {
            try
            {
                string ad = DevExpress.XtraEditors.XtraInputBox.Show("Adınız:", "Kayıt Ol", "");
                if (string.IsNullOrWhiteSpace(ad)) return;

                string soyad = DevExpress.XtraEditors.XtraInputBox.Show("Soyadınız:", "Kayıt Ol", "");
                if (string.IsNullOrWhiteSpace(soyad)) return;

                _kullaniciServisi.KayitOl(ad, soyad, txtEposta.Text, txtSifre.Text);
                MessageBox.Show("Kayıt başarılı. Şimdi giriş yapabilirsiniz.", "Kayıt");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {
        }
    }
}