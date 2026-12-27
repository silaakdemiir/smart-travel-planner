using System;
using System.Windows.Forms;
using DevExpress.XtraBars;
using SmartTravel.Core.Models;

namespace SmartTravel.Desktop
{
    public partial class AnaPanel : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private Kullanici _kullanici;

        public AnaPanel(Kullanici kullanici)
        {
            InitializeComponent();
            accordionMenu.Width = 280;
            _kullanici = kullanici;

            this.Text = "Seyahat Rehberi - " + kullanici.TamAd;
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;

            DevExpress.XtraTabbedMdi.XtraTabbedMdiManager sekmeYonetici = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager();
            sekmeYonetici.MdiParent = this;

            btnSehirler.ItemClick += SeritButonu_Click;
            btnYeniSehir.ItemClick += SeritButonu_Click;
            btnSehirSil.ItemClick += SeritButonu_Click;
            btnMekanlarYeni.ItemClick += SeritButonu_Click;
            btnYeniMekan.ItemClick += SeritButonu_Click;
            btnMekanSil.ItemClick += SeritButonu_Click;
            btnRotalarYeni.ItemClick += SeritButonu_Click;
            btnYeniRota.ItemClick += SeritButonu_Click;
            btnSilRota.ItemClick += SeritButonu_Click;
            btnAsistanYeni.ItemClick += SeritButonu_Click;
            btnCikis.ItemClick += SeritButonu_Click;

            aceSehirler.Click += MenuOgesi_Click;
            aceYeniSehir.Click += MenuOgesi_Click;
            aceSehirSil.Click += MenuOgesi_Click;
            aceMekanlar.Click += MenuOgesi_Click;
            aceYeniMekan.Click += MenuOgesi_Click;
            aceMekanSil.Click += MenuOgesi_Click;
            aceRotalar.Click += MenuOgesi_Click;
            aceYeniRota.Click += MenuOgesi_Click;
            aceRotaSil.Click += MenuOgesi_Click;
            aceAsistan.Click += MenuOgesi_Click;
            aceCikis.Click += MenuOgesi_Click;

            AnaSayfayiAc();
        }

        private void SeritButonu_Click(object sender, ItemClickEventArgs e)
        {
            if (e.Item == btnSehirler)
            {
                SehirleriAc();
            }
            else if (e.Item == btnYeniSehir)
            {
                SehirFormu().YeniKayit();
            }
            else if (e.Item == btnSehirSil)
            {
                SehirFormu().KayitSil();
            }
            else if (e.Item == btnMekanlarYeni)
            {
                MekanlariAc();
            }
            else if (e.Item == btnYeniMekan)
            {
                MekanFormu().YeniKayit();
            }
            else if (e.Item == btnMekanSil)
            {
                MekanFormu().KayitSil();
            }
            else if (e.Item == btnRotalarYeni)
            {
                RotalariAc();
            }
            else if (e.Item == btnYeniRota)
            {
                RotaFormu().YeniKayit();
            }
            else if (e.Item == btnSilRota)
            {
                RotaFormu().KayitSil();
            }
            else if (e.Item == btnAsistanYeni)
            {
                AsistaniAc();
            }
            else if (e.Item == btnCikis)
            {
                CikisYap();
            }
        }

        private void MenuOgesi_Click(object sender, EventArgs e)
        {
            if (sender == aceSehirler)
            {
                SehirleriAc();
            }
            else if (sender == aceYeniSehir)
            {
                SehirFormu().YeniKayit();
            }
            else if (sender == aceSehirSil)
            {
                SehirFormu().KayitSil();
            }
            else if (sender == aceMekanlar)
            {
                MekanlariAc();
            }
            else if (sender == aceYeniMekan)
            {
                MekanFormu().YeniKayit();
            }
            else if (sender == aceMekanSil)
            {
                MekanFormu().KayitSil();
            }
            else if (sender == aceRotalar)
            {
                RotalariAc();
            }
            else if (sender == aceYeniRota)
            {
                RotaFormu().YeniKayit();
            }
            else if (sender == aceRotaSil)
            {
                RotaFormu().KayitSil();
            }
            else if (sender == aceAsistan)
            {
                AsistaniAc();
            }
            else if (sender == aceCikis)
            {
                CikisYap();
            }
        }

        private void btnYeniSehir_ItemClick(object sender, ItemClickEventArgs e)
        {
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
        }

        private void btnYeniMekan_ItemClick(object sender, ItemClickEventArgs e)
        {
        }

        private void barButtonItem1_ItemClick_1(object sender, ItemClickEventArgs e)
        {
        }

        private void ribbon_Click(object sender, EventArgs e)
        {
        }

        private void ribbonStatusBar_Click(object sender, EventArgs e)
        {
        }

        private void accordionMenu_Click(object sender, EventArgs e)
        {
        }

        private void AnaPanel_Load(object sender, EventArgs e)
        {
        }

        private bool ZatenAcik(Type tur)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == tur)
                {
                    f.Activate();
                    return true;
                }
            }
            return false;
        }

        private void FormuAc(Form yeni)
        {
            yeni.MdiParent = this;
            yeni.WindowState = FormWindowState.Maximized;
            yeni.Show();
        }

        private void AnaSayfayiAc()
        {
            if (ZatenAcik(typeof(AnaSayfaForm))) return;
            FormuAc(new AnaSayfaForm(_kullanici));
        }

        public void SehirleriAc()
        {
            if (ZatenAcik(typeof(AnaForm))) return;
            FormuAc(new AnaForm(_kullanici));
        }

        public void MekanlariAc()
        {
            if (ZatenAcik(typeof(MekanForm))) return;
            FormuAc(new MekanForm());
        }

        public void RotalariAc()
        {
            if (ZatenAcik(typeof(RotaForm))) return;
            FormuAc(new RotaForm(_kullanici));
        }

        public void AsistaniAc()
        {
            if (ZatenAcik(typeof(YapayZekaForm))) return;
            FormuAc(new YapayZekaForm(_kullanici));
        }

        private AnaForm SehirFormu()
        {
            SehirleriAc();
            return (AnaForm)this.ActiveMdiChild;
        }

        private MekanForm MekanFormu()
        {
            MekanlariAc();
            return (MekanForm)this.ActiveMdiChild;
        }

        private RotaForm RotaFormu()
        {
            RotalariAc();
            return (RotaForm)this.ActiveMdiChild;
        }

        private void CikisYap()
        {
            DialogResult cevap = MessageBox.Show("Uygulamadan çıkılsın mı?", "Çıkış", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}