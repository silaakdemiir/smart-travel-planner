using System;
using System.Windows.Forms;
using SmartTravel.Core.Models;
using SmartTravel.Core.Services;
using SmartTravel.Data;

namespace SmartTravel.Desktop
{
    public partial class AnaForm : DevExpress.XtraEditors.XtraForm
    {
        private Kullanici _kullanici;
        private SehirServisi _sehirServisi;

        public AnaForm(Kullanici kullanici)
        {
            InitializeComponent();
            _kullanici = kullanici;
            this.Text = "Seyahat Rehberi - " + kullanici.TamAd;

            AppDbContext context = new AppDbContext();
            Repository<Sehir> repository = new Repository<Sehir>(context);
            _sehirServisi = new SehirServisi(repository);

            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;
            btnYenile.Click += btnYenile_Click;
            btnMekanlar.Click += btnMekanlar_Click;
            btnRotalar.Click += btnRotalar_Click;
            btnAsistan.Click += btnAsistan_Click;
            gridView1.RowUpdated += GridView1_RowUpdated;

            SehirleriYukle();
        }

        private void SehirleriYukle()
        {
            try
            {
                gridSehirler.DataSource = _sehirServisi.Listele();
                gridView1.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = DevExpress.XtraEditors.XtraInputBox.Show("Şehir adı:", "Yeni Şehir", "");
                if (string.IsNullOrWhiteSpace(ad)) return;

                string aciklama = DevExpress.XtraEditors.XtraInputBox.Show("Kısa açıklama:", "Yeni Şehir", "");
                string tarihce = DevExpress.XtraEditors.XtraInputBox.Show("Tarihçe:", "Yeni Şehir", "");

                _sehirServisi.Ekle(ad, aciklama, tarihce);
                SehirleriYukle();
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
                Sehir? secili = gridSehirler.MainView is DevExpress.XtraGrid.Views.Grid.GridView gv
                    ? gv.GetFocusedRow() as Sehir
                    : null;

                if (secili == null)
                {
                    MessageBox.Show("Önce listeden bir şehir seç.", "Uyarı");
                    return;
                }

                DialogResult cevap = MessageBox.Show(secili.Ad + " silinsin mi?", "Onay", MessageBoxButtons.YesNo);
                if (cevap != DialogResult.Yes) return;

                _sehirServisi.Sil(secili);
                SehirleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SehirleriYukle();
        }

        private void btnMekanlar_Click(object sender, EventArgs e)
        {
            MekanForm mekanForm = new MekanForm();
            mekanForm.ShowDialog();
        }

        private void btnRotalar_Click(object sender, EventArgs e)
        {
            RotaForm rotaForm = new RotaForm(_kullanici);
            rotaForm.ShowDialog();
        }

        private void btnAsistan_Click(object sender, EventArgs e)
        {
            YapayZekaForm asistanForm = new YapayZekaForm(_kullanici);
            asistanForm.ShowDialog();
        }

        private void GridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            try
            {
                Sehir? sehir = e.Row as Sehir;
                if (sehir != null)
                {
                    _sehirServisi.Guncelle(sehir);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                SehirleriYukle();
            }
        }
    }
}