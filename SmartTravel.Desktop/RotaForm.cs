using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class RotaForm : DevExpress.XtraEditors.XtraForm
    {
        private Kullanici _kullanici;
        private RotaServisi _rotaServisi;
        private MekanServisi _mekanServisi;
        private List<Mekan> _mekanlar = new List<Mekan>();

        private GridView _gvRota;
        private GridView _gvMekan;

        public RotaForm(Kullanici kullanici)
        {
            InitializeComponent();
            gridRotaMekanlari.Height = this.ClientSize.Height - gridRotaMekanlari.Top - 50;
            lblMaliyet.Location = new Point(gridRotaMekanlari.Left, gridRotaMekanlari.Bottom + 10);
            lblMaliyet.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            gridRotalar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridRotaMekanlari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblMaliyet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRotaEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRotaSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMekanEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMekanCikar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _kullanici = kullanici;
            this.Text = "Rota Planlama";

            AppDbContext context = new AppDbContext();
            _rotaServisi = new RotaServisi(
                new Repository<Rota>(context),
                new Repository<RotaMekan>(context),
                new Repository<Mekan>(context));
            _mekanServisi = new MekanServisi(new Repository<Mekan>(context));

            _gvRota = (GridView)gridRotalar.MainView;
            _gvMekan = (GridView)gridRotaMekanlari.MainView;

            btnRotaEkle.Click += btnRotaEkle_Click;
            btnRotaSil.Click += btnRotaSil_Click;
            btnMekanEkle.Click += btnMekanEkle_Click;
            btnMekanCikar.Click += btnMekanCikar_Click;
            _gvRota.FocusedRowChanged += GvRota_FocusedRowChanged;

            MekanlariYukle();
            RotalariYukle();
        }

        public void YeniKayit()
        {
            btnRotaEkle.PerformClick();
        }

        public void KayitSil()
        {
            btnRotaSil.PerformClick();
        }

        private void MekanlariYukle()
        {
            try
            {
                _mekanlar = _mekanServisi.Listele();
                cmbMekan.Properties.Items.Clear();
                foreach (Mekan m in _mekanlar)
                {
                    cmbMekan.Properties.Items.Add(m.Ad + " (" + m.Tur + ")");
                }
                if (_mekanlar.Count > 0)
                {
                    cmbMekan.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void RotalariYukle()
        {
            try
            {
                gridRotalar.DataSource = _rotaServisi.KullaniciRotalari(_kullanici.Id);

                string[] gizlenecek = { "Id", "KullaniciId", "Kullanici", "RotaMekanlar" };
                foreach (string ad in gizlenecek)
                {
                    if (_gvRota.Columns[ad] != null)
                    {
                        _gvRota.Columns[ad].Visible = false;
                    }
                }
                RotaMekanlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private Rota? SeciliRota()
        {
            return _gvRota.GetFocusedRow() as Rota;
        }

        private void RotaMekanlariYukle()
        {
            Rota? rota = SeciliRota();
            if (rota == null)
            {
                gridRotaMekanlari.DataSource = null;
                lblMaliyet.Text = "Toplam: -";
                return;
            }

            gridRotaMekanlari.DataSource = _rotaServisi.RotaSatirlari(rota.Id);
            if (_gvMekan.Columns["Kayit"] != null)
            {
                _gvMekan.Columns["Kayit"].Visible = false;
            }

            decimal toplam = _rotaServisi.ToplamMaliyet(rota.Id);
            lblMaliyet.Text = "Toplam: " + toplam + " TL / Bütçe: " + rota.Butce + " TL";

            if (toplam > rota.Butce)
            {
                lblMaliyet.Appearance.ForeColor = Color.Red;
                lblMaliyet.Text += "  (BÜTÇE AŞILDI!)";
            }
            else
            {
                lblMaliyet.Appearance.ForeColor = Color.Green;
            }
        }

        private void GvRota_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            RotaMekanlariYukle();
        }

        private void btnRotaEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = DevExpress.XtraEditors.XtraInputBox.Show("Rota adı:", "Yeni Rota", "");
                if (string.IsNullOrWhiteSpace(ad)) return;

                string baslangicMetni = DevExpress.XtraEditors.XtraInputBox.Show(
                    "Başlangıç tarihi (gg.aa.yyyy):", "Yeni Rota", DateTime.Today.ToString("dd.MM.yyyy"));
                string bitisMetni = DevExpress.XtraEditors.XtraInputBox.Show(
                    "Bitiş tarihi (gg.aa.yyyy):", "Yeni Rota", DateTime.Today.AddDays(2).ToString("dd.MM.yyyy"));
                string butceMetni = DevExpress.XtraEditors.XtraInputBox.Show("Bütçe (TL):", "Yeni Rota", "10000");

                DateTime baslangic;
                DateTime bitis;
                decimal butce;

                if (!DateTime.TryParse(baslangicMetni, out baslangic) || !DateTime.TryParse(bitisMetni, out bitis))
                {
                    MessageBox.Show("Tarih formatı hatalı. Örnek: 25.12.2026", "Hata");
                    return;
                }
                if (!decimal.TryParse(butceMetni, out butce))
                {
                    MessageBox.Show("Bütçe sayı olmalıdır.", "Hata");
                    return;
                }

                _rotaServisi.RotaOlustur(_kullanici.Id, ad, baslangic, bitis, butce);
                RotalariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnRotaSil_Click(object sender, EventArgs e)
        {
            try
            {
                Rota? rota = SeciliRota();
                if (rota == null)
                {
                    MessageBox.Show("Önce bir rota seçin.", "Uyarı");
                    return;
                }

                DialogResult cevap = MessageBox.Show(rota.Ad + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);
                if (cevap != DialogResult.Yes) return;

                _rotaServisi.RotaSil(rota);
                RotalariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnMekanEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Rota? rota = SeciliRota();
                if (rota == null)
                {
                    MessageBox.Show("Önce bir rota seçin.", "Uyarı");
                    return;
                }

                int index = cmbMekan.SelectedIndex;
                if (index < 0 || index >= _mekanlar.Count)
                {
                    MessageBox.Show("Önce bir mekan seçin.", "Uyarı");
                    return;
                }

                int gun;
                if (!int.TryParse(txtGun.Text, out gun))
                {
                    MessageBox.Show("Gün sayı olmalıdır.", "Hata");
                    return;
                }

                _rotaServisi.MekanEkle(rota, _mekanlar[index].Id, gun);
                RotaMekanlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnMekanCikar_Click(object sender, EventArgs e)
        {
            try
            {
                RotaSatiri? satir = _gvMekan.GetFocusedRow() as RotaSatiri;
                if (satir == null || satir.Kayit == null)
                {
                    MessageBox.Show("Önce listeden bir mekan seçin.", "Uyarı");
                    return;
                }

                _rotaServisi.MekanCikar(satir.Kayit);
                RotaMekanlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Rota? rota = SeciliRota();
                if (rota == null)
                {
                    MessageBox.Show("Önce bir rota seçin.", "Uyarı");
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "PDF dosyası|*.pdf";
                dialog.FileName = rota.Ad + " Raporu.pdf";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                decimal toplam = _rotaServisi.ToplamMaliyet(rota.Id);

                string ustBilgi = "ROTA RAPORU: " + rota.Ad
                    + "\nKullanıcı: " + _kullanici.TamAd
                    + "\nTarih: " + rota.BaslangicTarihi.ToString("dd.MM.yyyy") + " - " + rota.BitisTarihi.ToString("dd.MM.yyyy")
                    + "\nBütçe: " + rota.Butce + " TL";

                string altBilgi = "Toplam maliyet: " + toplam + " TL"
                    + "   |   Rapor tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                PrintingSystem sistem = new PrintingSystem();
                PrintableComponentLink baglanti = new PrintableComponentLink(sistem);
                baglanti.Component = gridRotaMekanlari;
                baglanti.Margins = new System.Drawing.Printing.Margins(60, 60, 150, 100);

                baglanti.CreateMarginalHeaderArea += (s, args) =>
                {
                    args.Graph.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    args.Graph.DrawString(ustBilgi, Color.Black, new RectangleF(0, 0, 600, 110), BorderSide.None);
                };

                baglanti.CreateMarginalFooterArea += (s, args) =>
                {
                    args.Graph.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    args.Graph.DrawString(altBilgi, Color.Black, new RectangleF(0, 0, 600, 40), BorderSide.None);
                };

                baglanti.CreateDocument();
                baglanti.PrintingSystem.ExportToPdf(dialog.FileName);

                System.Diagnostics.ProcessStartInfo bilgi = new System.Diagnostics.ProcessStartInfo(dialog.FileName);
                bilgi.UseShellExecute = true;
                System.Diagnostics.Process.Start(bilgi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }
    }
}