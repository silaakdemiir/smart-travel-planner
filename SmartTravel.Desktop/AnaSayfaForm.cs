using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class AnaSayfaForm : DevExpress.XtraEditors.XtraForm
    {
        private Kullanici _kullanici;

        public AnaSayfaForm(Kullanici kullanici)
        {
            InitializeComponent();
            _kullanici = kullanici;
            this.Text = "Ana Sayfa";

            BannerHazirla();
            KartAlaniHazirla();

            this.Activated += AnaSayfa_Activated;
            Yukle();
        }

        private void BannerHazirla()
        {
            Panel banner = new Panel();
            banner.Dock = DockStyle.Top;
            banner.Height = 190;
            banner.BackColor = Color.FromArgb(0, 105, 148);
            this.Controls.Add(banner);

            lblBaslik.Text = "Hoş geldin, " + _kullanici.Ad + "!";
            lblBaslik.Appearance.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Visible = true;
            banner.Controls.Add(lblBaslik);

            LabelControl lblAciklama = new LabelControl();
            lblAciklama.Text = "Seyahatini planla, mekanları keşfet, yapay zekâ ile rota oluştur.";
            lblAciklama.Appearance.Font = new Font("Segoe UI", 13);
            lblAciklama.Appearance.ForeColor = Color.White;
            lblAciklama.Location = new Point(33, 95);
            banner.Controls.Add(lblAciklama);

            lblIstatistik.Appearance.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblIstatistik.Appearance.ForeColor = Color.Gold;
            lblIstatistik.Location = new Point(33, 140);
            lblIstatistik.Visible = true;
            banner.Controls.Add(lblIstatistik);
        }

        private void KartAlaniHazirla()
        {
            tileControl1.Dock = DockStyle.Fill;
            tileControl1.BringToFront();
            tileControl1.AllowDrag = false;
            tileControl1.ItemSize = 130;
            tileControl1.RowCount = 2;
            tileControl1.IndentBetweenItems = 12;
            tileControl1.IndentBetweenGroups = 40;
            tileControl1.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Center;

            string yol = Path.Combine(AppContext.BaseDirectory, "Resources", "arkaplan.png");
            if (File.Exists(yol))
            {
                tileControl1.BackgroundImage = Image.FromFile(yol);
                tileControl1.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void AnaSayfa_Activated(object? sender, EventArgs e)
        {
            Yukle();
        }

        private void Yukle()
        {
            try
            {
                AppDbContext context = new AppDbContext();
                SehirServisi sehirServisi = new SehirServisi(new Repository<Sehir>(context));
                MekanServisi mekanServisi = new MekanServisi(new Repository<Mekan>(context));
                RotaServisi rotaServisi = new RotaServisi(
                    new Repository<Rota>(context),
                    new Repository<RotaMekan>(context),
                    new Repository<Mekan>(context));

                List<Sehir> sehirler = sehirServisi.Listele();
                int mekanSayisi = mekanServisi.Listele().Count;
                int rotaSayisi = rotaServisi.KullaniciRotalari(_kullanici.Id).Count;

                lblIstatistik.Text = sehirler.Count + " şehir   •   " + mekanSayisi + " mekan   •   " + rotaSayisi + " rota";

                tileControl1.Groups.Clear();

                TileGroup kisayolGrubu = new TileGroup();
                tileControl1.Groups.Add(kisayolGrubu);
                kisayolGrubu.Items.Add(KartOlustur("Şehirler", "Şehirleri yönet", Color.FromArgb(0, 120, 215), "sehirler"));
                kisayolGrubu.Items.Add(KartOlustur("Mekanlar", "Gezilecek yerleri incele", Color.FromArgb(0, 153, 188), "mekanlar"));
                kisayolGrubu.Items.Add(KartOlustur("Rotalarım", "Gezi planlarını yönet", Color.FromArgb(136, 23, 152), "rotalar"));
                kisayolGrubu.Items.Add(KartOlustur("Akıllı Asistan", "Yapay zekâ ile rota öner", Color.FromArgb(196, 43, 28), "asistan"));

                TileGroup sehirGrubu = new TileGroup();
                tileControl1.Groups.Add(sehirGrubu);

                Color[] renkler =
                {
                    Color.FromArgb(0, 120, 215),
                    Color.FromArgb(16, 137, 62),
                    Color.FromArgb(202, 80, 16),
                    Color.FromArgb(136, 23, 152),
                    Color.FromArgb(0, 153, 188)
                };

                int sira = 0;
                foreach (Sehir s in sehirler)
                {
                    int mekanAdedi = mekanServisi.SehreGoreListele(s.Id).Count;
                    Color renk = renkler[sira % renkler.Length];
                    sehirGrubu.Items.Add(KartOlustur(s.Ad, mekanAdedi + " mekan", renk, s));
                    sira++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private TileItem KartOlustur(string baslik, string altYazi, Color renk, object bilgi)
        {
            TileItem kart = new TileItem();
            kart.ItemSize = TileItemSize.Wide;
            kart.AppearanceItem.Normal.BackColor = renk;
            kart.AppearanceItem.Normal.Options.UseBackColor = true;
            kart.Tag = bilgi;

            TileItemElement ust = new TileItemElement();
            ust.Text = baslik;
            ust.TextAlignment = TileItemContentAlignment.TopLeft;
            ust.Appearance.Normal.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            ust.Appearance.Normal.Options.UseFont = true;
            kart.Elements.Add(ust);

            TileItemElement alt = new TileItemElement();
            alt.Text = altYazi;
            alt.TextAlignment = TileItemContentAlignment.BottomLeft;
            kart.Elements.Add(alt);

            kart.ItemClick += Kart_ItemClick;
            return kart;
        }

        private void Kart_ItemClick(object sender, TileItemEventArgs e)
        {
            Sehir? sehir = e.Item.Tag as Sehir;
            if (sehir != null)
            {
                XtraMessageBox.Show(sehir.Aciklama + "\n\n" + sehir.Tarihce, sehir.Ad);
                return;
            }

            AnaPanel? panel = this.MdiParent as AnaPanel;
            if (panel == null) return;

            string? ekran = e.Item.Tag as string;
            if (ekran == "sehirler")
            {
                panel.SehirleriAc();
            }
            else if (ekran == "mekanlar")
            {
                panel.MekanlariAc();
            }
            else if (ekran == "rotalar")
            {
                panel.RotalariAc();
            }
            else if (ekran == "asistan")
            {
                panel.AsistaniAc();
            }
        }
    }
}