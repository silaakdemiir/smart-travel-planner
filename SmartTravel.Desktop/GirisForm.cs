using Microsoft.EntityFrameworkCore;
using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;
using System;
using System.Windows.Forms;

namespace SmartTravel.Desktop
{
    public partial class GirisForm : DevExpress.XtraEditors.XtraForm
    {
        private IKullaniciServisi _kullaniciServisi;

        public GirisForm()
        {
            InitializeComponent();
            btnGiris.Click += btnGiris_Click;
            btnKayit.Click += btnKayit_Click;

            AppDbContext context = new AppDbContext();
            context.Database.Migrate();
            Repository<Kullanici> repository = new Repository<Kullanici>(context);
            _kullaniciServisi = new KullaniciServisi(repository);
        }

        private void btnGiris_Click(object sender, EventArgs e)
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

        private void btnKayit_Click(object sender, EventArgs e)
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
    }
}