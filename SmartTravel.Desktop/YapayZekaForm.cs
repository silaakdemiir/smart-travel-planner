using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class YapayZekaForm : DevExpress.XtraEditors.XtraForm
    {
        private Kullanici _kullanici;
        private SehirServisi _sehirServisi;
        private MekanServisi _mekanServisi;
        private RotaServisi _rotaServisi;
        private IYapayZekaServisi _yapayZeka;

        private List<Sehir> _sehirler = new List<Sehir>();
        private RotaOnerisi? _sonOneri;
        private Sehir? _sonSehir;
        private int _sonGun;
        private decimal _sonButce;

        public YapayZekaForm(Kullanici kullanici)
        {
            InitializeComponent();
            memoSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnOner.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _kullanici = kullanici;
            this.Text = "Akıllı Rota Asistanı";

            AppDbContext context = new AppDbContext();
            _sehirServisi = new SehirServisi(new Repository<Sehir>(context));
            _mekanServisi = new MekanServisi(new Repository<Mekan>(context));
            _rotaServisi = new RotaServisi(
                new Repository<Rota>(context),
                new Repository<RotaMekan>(context),
                new Repository<Mekan>(context));
            _yapayZeka = new GeminiServisi();

            cmbSehir.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbIlgi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbIlgi.Properties.Items.Add("Tarih");
            cmbIlgi.Properties.Items.Add("Doğa");
            cmbIlgi.Properties.Items.Add("Gastronomi");
            cmbIlgi.Properties.Items.Add("Karışık");
            cmbIlgi.SelectedIndex = 3;
            memoSonuc.Properties.ReadOnly = true;
            btnKaydet.Enabled = false;

            btnOner.Click += btnOner_Click;
            btnKaydet.Click += btnKaydet_Click;

            SehirleriYukle();
        }

        private void SehirleriYukle()
        {
            try
            {
                _sehirler = _sehirServisi.Listele();
                foreach (Sehir s in _sehirler)
                {
                    cmbSehir.Properties.Items.Add(s.Ad);
                }
                if (_sehirler.Count > 0)
                {
                    cmbSehir.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private async void btnOner_Click(object sender, EventArgs e)
        {
            int gun;
            decimal butce;

            if (cmbSehir.SelectedIndex < 0)
            {
                MessageBox.Show("Önce bir şehir seçin.", "Uyarı");
                return;
            }
            if (!int.TryParse(txtGun.Text, out gun) || gun < 1 || gun > 7)
            {
                MessageBox.Show("Gün sayısı 1 ile 7 arasında olmalıdır.", "Hata");
                return;
            }
            if (!decimal.TryParse(txtButce.Text, out butce) || butce <= 0)
            {
                MessageBox.Show("Bütçe sıfırdan büyük bir sayı olmalıdır.", "Hata");
                return;
            }

            Sehir sehir = _sehirler[cmbSehir.SelectedIndex];

            try
            {
                List<Mekan> mekanlar = _mekanServisi.SehreGoreListele(sehir.Id);
                if (mekanlar.Count == 0)
                {
                    MessageBox.Show("Bu şehirde kayıtlı mekan yok. Önce mekan ekleyin.", "Uyarı");
                    return;
                }

                btnOner.Enabled = false;
                btnKaydet.Enabled = false;
                lblDurum.Text = "Yapay zeka düşünüyor...";

                RotaOnerisi oneri = await _yapayZeka.RotaOner(sehir, mekanlar, gun, cmbIlgi.Text, butce);

                _sonOneri = oneri;
                _sonSehir = sehir;
                _sonGun = gun;
                _sonButce = butce;

                SonucuGoster(oneri, mekanlar, gun);
                btnKaydet.Enabled = true;
                lblDurum.Text = "Öneri hazır.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata oluştu.";
                MessageBox.Show(ex.Message, "Yapay Zeka Hatası");
            }
            finally
            {
                btnOner.Enabled = true;
            }
        }

        private void SonucuGoster(RotaOnerisi oneri, List<Mekan> mekanlar, int gunSayisi)
        {
            Dictionary<int, Mekan> sozluk = new Dictionary<int, Mekan>();
            foreach (Mekan m in mekanlar)
            {
                sozluk[m.Id] = m;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(oneri.Aciklama);
            sb.AppendLine();

            decimal toplam = 0;
            foreach (OneriGunu g in oneri.Gunler)
            {
                sb.AppendLine("--- " + g.Gun + ". Gün ---");
                foreach (int id in g.MekanIdler)
                {
                    Mekan m = sozluk[id];
                    sb.AppendLine("- " + m.Ad + " (" + m.Tur + ") - " + m.OrtalamaFiyat + " TL");
                    toplam += m.OrtalamaFiyat;
                }
                sb.AppendLine();
            }

            int gece = Math.Max(1, gunSayisi - 1);
            if (oneri.KonaklamaId != 0 && sozluk.ContainsKey(oneri.KonaklamaId))
            {
                Mekan otel = sozluk[oneri.KonaklamaId];
                sb.AppendLine("--- Konaklama ---");
                sb.AppendLine("- " + otel.Ad + " - " + otel.OrtalamaFiyat + " TL x " + gece + " gece");
                sb.AppendLine();
                toplam += otel.OrtalamaFiyat * gece;
            }

            sb.AppendLine("Tahmini toplam: " + toplam + " TL");
            memoSonuc.Text = sb.ToString();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (_sonOneri == null || _sonSehir == null)
                {
                    return;
                }

                string ad = _sonSehir.Ad + " - Yapay Zeka Rotası";
                DateTime baslangic = DateTime.Today;
                DateTime bitis = DateTime.Today.AddDays(_sonGun - 1);

                Rota rota = _rotaServisi.RotaOlustur(_kullanici.Id, ad, baslangic, bitis, _sonButce);

                if (_sonOneri.KonaklamaId != 0)
                {
                    _rotaServisi.MekanEkle(rota, _sonOneri.KonaklamaId, 1);
                }

                foreach (OneriGunu g in _sonOneri.Gunler)
                {
                    if (g.Gun < 1 || g.Gun > _sonGun)
                    {
                        continue;
                    }
                    foreach (int id in g.MekanIdler)
                    {
                        _rotaServisi.MekanEkle(rota, id, g.Gun);
                    }
                }

                MessageBox.Show("Rota kaydedildi. Rotalarım ekranında görebilirsiniz.", "Başarılı");
                btnKaydet.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void YapayZekaForm_Load(object sender, EventArgs e)
        {

        }
    }
}