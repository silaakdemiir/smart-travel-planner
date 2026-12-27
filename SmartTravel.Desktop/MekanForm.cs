using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class MekanForm : DevExpress.XtraEditors.XtraForm
    {
        private MekanServisi _mekanServisi;
        private SehirServisi _sehirServisi;
        private List<Sehir> _sehirler = new List<Sehir>();

        public MekanForm()
        {
            InitializeComponent();
            gridMekanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Text = "Mekan Yönetimi";

            AppDbContext context = new AppDbContext();
            _mekanServisi = new MekanServisi(new Repository<Mekan>(context));
            _sehirServisi = new SehirServisi(new Repository<Sehir>(context));

            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;
            btnYenile.Click += btnYenile_Click;
            cmbSehir.SelectedIndexChanged += cmbSehir_SelectedIndexChanged;
            gridView1.RowUpdated += GridView1_RowUpdated;

            SehirleriYukle();
        }

        public void YeniKayit()
        {
            btnEkle.PerformClick();
        }

        public void KayitSil()
        {
            btnSil.PerformClick();
        }

        private void SehirleriYukle()
        {
            try
            {
                _sehirler = _sehirServisi.Listele();
                cmbSehir.Properties.Items.Clear();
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

        private Sehir? SeciliSehir()
        {
            int index = cmbSehir.SelectedIndex;
            if (index < 0 || index >= _sehirler.Count) return null;
            return _sehirler[index];
        }

        private void MekanlariYukle()
        {
            try
            {
                Sehir? sehir = SeciliSehir();
                if (sehir == null) return;

                gridMekanlar.DataSource = _mekanServisi.SehreGoreListele(sehir.Id);

                string[] gizlenecek = { "Id", "SehirId", "Sehir", "Enlem", "Boylam", "RotaMekanlar", "Favoriler" };
                foreach (string ad in gizlenecek)
                {
                    if (gridView1.Columns[ad] != null)
                    {
                        gridView1.Columns[ad].Visible = false;
                    }
                }
                if (gridView1.Columns["Tur"] != null)
                {
                    gridView1.Columns["Tur"].OptionsColumn.AllowEdit = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void cmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            MekanlariYukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Sehir? sehir = SeciliSehir();
                if (sehir == null)
                {
                    MessageBox.Show("Önce bir şehir seçin.", "Uyarı");
                    return;
                }

                string tur = DevExpress.XtraEditors.XtraInputBox.Show(
                    "Tür yazın: tarihi, müze, restoran veya konaklama", "Yeni Mekan", "tarihi");
                if (string.IsNullOrWhiteSpace(tur)) return;

                string ad = DevExpress.XtraEditors.XtraInputBox.Show("Mekan adı:", "Yeni Mekan", "");
                if (string.IsNullOrWhiteSpace(ad)) return;

                string aciklama = DevExpress.XtraEditors.XtraInputBox.Show("Açıklama:", "Yeni Mekan", "");
                string fiyatMetni = DevExpress.XtraEditors.XtraInputBox.Show("Ortalama fiyat (TL):", "Yeni Mekan", "0");

                decimal fiyat;
                if (!decimal.TryParse(fiyatMetni, out fiyat))
                {
                    MessageBox.Show("Fiyat sayı olmalıdır.", "Hata");
                    return;
                }

                Mekan mekan;
                tur = tur.Trim().ToLower();

                if (tur == "tarihi")
                {
                    TarihiMekan t = new TarihiMekan();
                    t.Donem = DevExpress.XtraEditors.XtraInputBox.Show("Dönem:", "Tarihi Mekan", "");
                    mekan = t;
                }
                else if (tur == "muze" || tur == "müze")
                {
                    Muze m = new Muze();
                    m.CalismaSaatleri = DevExpress.XtraEditors.XtraInputBox.Show("Çalışma saatleri:", "Müze", "09:00-17:00");
                    DialogResult kart = MessageBox.Show("Müze kart geçerli mi?", "Müze", MessageBoxButtons.YesNo);
                    m.MuzeKartGecerliMi = (kart == DialogResult.Yes);
                    mekan = m;
                }
                else if (tur == "restoran")
                {
                    Restoran r = new Restoran();
                    r.MutfakTuru = DevExpress.XtraEditors.XtraInputBox.Show("Mutfak türü:", "Restoran", "");
                    mekan = r;
                }
                else if (tur == "konaklama")
                {
                    Konaklama k = new Konaklama();
                    string yildiz = DevExpress.XtraEditors.XtraInputBox.Show("Yıldız sayısı (1-5):", "Konaklama", "3");
                    int yildizSayisi;
                    if (!int.TryParse(yildiz, out yildizSayisi) || yildizSayisi < 1 || yildizSayisi > 5)
                    {
                        MessageBox.Show("Yıldız 1 ile 5 arasında olmalıdır.", "Hata");
                        return;
                    }
                    k.YildizSayisi = yildizSayisi;
                    mekan = k;
                }
                else
                {
                    MessageBox.Show("Geçersiz tür. tarihi, müze, restoran veya konaklama yazın.", "Hata");
                    return;
                }

                mekan.SehirId = sehir.Id;
                mekan.Ad = ad;
                mekan.Aciklama = aciklama;
                mekan.OrtalamaFiyat = fiyat;

                _mekanServisi.Ekle(mekan);
                MekanlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                Mekan? secili = gridView1.GetFocusedRow() as Mekan;
                if (secili == null)
                {
                    MessageBox.Show("Önce listeden bir mekan seçin.", "Uyarı");
                    return;
                }

                DialogResult cevap = MessageBox.Show(secili.Ad + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);
                if (cevap != DialogResult.Yes) return;

                _mekanServisi.Sil(secili);
                MekanlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            MekanlariYukle();
        }

        private void GridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            try
            {
                Mekan? mekan = e.Row as Mekan;
                if (mekan != null)
                {
                    _mekanServisi.Guncelle(mekan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                MekanlariYukle();
            }
        }
    }
}