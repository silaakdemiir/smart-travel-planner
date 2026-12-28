namespace SmartTravel.Desktop
{
    partial class AnaPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaPanel));
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnSehirler = new DevExpress.XtraBars.BarButtonItem();
            btnMekanlar = new DevExpress.XtraBars.BarButtonItem();
            btnRotalar = new DevExpress.XtraBars.BarButtonItem();
            btnAsistan = new DevExpress.XtraBars.BarButtonItem();
            btnCikis = new DevExpress.XtraBars.BarButtonItem();
            btnMekanlarYeni = new DevExpress.XtraBars.BarButtonItem();
            btnRotalarYeni = new DevExpress.XtraBars.BarButtonItem();
            btnAsistanYeni = new DevExpress.XtraBars.BarButtonItem();
            btnYeniSehir = new DevExpress.XtraBars.BarButtonItem();
            btnSehirSil = new DevExpress.XtraBars.BarButtonItem();
            btnYeniMekan = new DevExpress.XtraBars.BarButtonItem();
            btnMekanSil = new DevExpress.XtraBars.BarButtonItem();
            btnYeniRota = new DevExpress.XtraBars.BarButtonItem();
            btnSilRota = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPage3 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup5 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            accordionMenu = new DevExpress.XtraBars.Navigation.AccordionControl();
            accordionControlElement1 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceSehirler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceYeniSehir = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceSehirSil = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceMekanlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceYeniMekan = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceMekanSil = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            accordionControlElement2 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceRotalar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceYeniRota = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceRotaSil = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceAsistan = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            accordionControlElement3 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ı = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceCikis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)accordionMenu).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnSehirler, btnMekanlar, btnRotalar, btnAsistan, btnCikis, btnMekanlarYeni, btnRotalarYeni, btnAsistanYeni, btnYeniSehir, btnSehirSil, btnYeniMekan, btnMekanSil, btnYeniRota, btnSilRota });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 15;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1, ribbonPage2, ribbonPage3 });
            ribbon.Size = new Size(1350, 217);
            ribbon.StatusBar = ribbonStatusBar;
            ribbon.Click += ribbon_Click;
            // 
            // btnSehirler
            // 
            btnSehirler.Caption = "Şehirler";
            btnSehirler.Id = 1;
            btnSehirler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnSehirler.ImageOptions.SvgImage");
            btnSehirler.Name = "btnSehirler";
            btnSehirler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnMekanlar
            // 
            btnMekanlar.Caption = "Mekanlar";
            btnMekanlar.Id = 2;
            btnMekanlar.Name = "btnMekanlar";
            // 
            // btnRotalar
            // 
            btnRotalar.Caption = "Rotalarım";
            btnRotalar.Id = 3;
            btnRotalar.Name = "btnRotalar";
            // 
            // btnAsistan
            // 
            btnAsistan.Caption = "Akıllı Asistan";
            btnAsistan.Id = 4;
            btnAsistan.Name = "btnAsistan";
            // 
            // btnCikis
            // 
            btnCikis.Caption = "Çıkış";
            btnCikis.Id = 5;
            btnCikis.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnCikis.ImageOptions.SvgImage");
            btnCikis.LargeWidth = 80;
            btnCikis.Name = "btnCikis";
            btnCikis.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnMekanlarYeni
            // 
            btnMekanlarYeni.Caption = "Mekanlar";
            btnMekanlarYeni.Id = 6;
            btnMekanlarYeni.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnMekanlarYeni.ImageOptions.SvgImage");
            btnMekanlarYeni.Name = "btnMekanlarYeni";
            btnMekanlarYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnRotalarYeni
            // 
            btnRotalarYeni.Caption = "Rotalarım";
            btnRotalarYeni.Id = 7;
            btnRotalarYeni.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnRotalarYeni.ImageOptions.SvgImage");
            btnRotalarYeni.Name = "btnRotalarYeni";
            btnRotalarYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnAsistanYeni
            // 
            btnAsistanYeni.Caption = "Akıllı Asistan";
            btnAsistanYeni.Id = 8;
            btnAsistanYeni.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnAsistanYeni.ImageOptions.SvgImage");
            btnAsistanYeni.Name = "btnAsistanYeni";
            btnAsistanYeni.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnYeniSehir
            // 
            btnYeniSehir.Caption = "Şehir Ekle";
            btnYeniSehir.Id = 9;
            btnYeniSehir.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnYeniSehir.ImageOptions.SvgImage");
            btnYeniSehir.Name = "btnYeniSehir";
            btnYeniSehir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeniSehir.ItemClick += btnYeniSehir_ItemClick;
            // 
            // btnSehirSil
            // 
            btnSehirSil.Caption = "Şehir Sil";
            btnSehirSil.Id = 10;
            btnSehirSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnSehirSil.ImageOptions.SvgImage");
            btnSehirSil.Name = "btnSehirSil";
            btnSehirSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSehirSil.ItemClick += barButtonItem1_ItemClick;
            // 
            // btnYeniMekan
            // 
            btnYeniMekan.Caption = "Mekan Ekle";
            btnYeniMekan.Id = 11;
            btnYeniMekan.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnYeniMekan.ImageOptions.SvgImage");
            btnYeniMekan.Name = "btnYeniMekan";
            btnYeniMekan.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeniMekan.ItemClick += btnYeniMekan_ItemClick;
            // 
            // btnMekanSil
            // 
            btnMekanSil.Caption = "Mekan Sil";
            btnMekanSil.Id = 12;
            btnMekanSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnMekanSil.ImageOptions.SvgImage");
            btnMekanSil.Name = "btnMekanSil";
            btnMekanSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMekanSil.ItemClick += barButtonItem1_ItemClick_1;
            // 
            // btnYeniRota
            // 
            btnYeniRota.Caption = "Rota Ekle";
            btnYeniRota.Id = 13;
            btnYeniRota.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnYeniRota.ImageOptions.SvgImage");
            btnYeniRota.Name = "btnYeniRota";
            btnYeniRota.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // btnSilRota
            // 
            btnSilRota.Caption = "Rota Sil";
            btnSilRota.Id = 14;
            btnSilRota.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btnSilRota.ImageOptions.SvgImage");
            btnSilRota.Name = "btnSilRota";
            btnSilRota.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2, ribbonPageGroup3 });
            ribbonPage1.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("ribbonPage1.ImageOptions.SvgImage");
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Ana Sayfa";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnSehirler);
            ribbonPageGroup1.ItemLinks.Add(btnYeniSehir);
            ribbonPageGroup1.ItemLinks.Add(btnSehirSil);
            ribbonPageGroup1.ItemLinks.Add(btnMekanlarYeni, true);
            ribbonPageGroup1.ItemLinks.Add(btnYeniMekan);
            ribbonPageGroup1.ItemLinks.Add(btnMekanSil);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Destinasyon İşlemleri";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(btnRotalarYeni);
            ribbonPageGroup2.ItemLinks.Add(btnYeniRota);
            ribbonPageGroup2.ItemLinks.Add(btnSilRota);
            ribbonPageGroup2.ItemLinks.Add(btnAsistanYeni);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "Seyahat İşlemleri";
            // 
            // ribbonPageGroup3
            // 
            ribbonPageGroup3.ItemLinks.Add(btnCikis);
            ribbonPageGroup3.ItemsLayout = DevExpress.XtraBars.Ribbon.RibbonPageGroupItemsLayout.TwoRows;
            ribbonPageGroup3.Name = "ribbonPageGroup3";
            ribbonPageGroup3.Text = "Oturum";
            // 
            // ribbonPage2
            // 
            ribbonPage2.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup4 });
            ribbonPage2.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("ribbonPage2.ImageOptions.SvgImage");
            ribbonPage2.Name = "ribbonPage2";
            ribbonPage2.Text = "Destinasyonlar";
            // 
            // ribbonPageGroup4
            // 
            ribbonPageGroup4.ItemLinks.Add(btnSehirler);
            ribbonPageGroup4.ItemLinks.Add(btnYeniSehir);
            ribbonPageGroup4.ItemLinks.Add(btnSehirSil);
            ribbonPageGroup4.ItemLinks.Add(btnMekanlarYeni);
            ribbonPageGroup4.ItemLinks.Add(btnYeniMekan);
            ribbonPageGroup4.ItemLinks.Add(btnMekanSil);
            ribbonPageGroup4.Name = "ribbonPageGroup4";
            ribbonPageGroup4.Text = "Destinasyon İşlemleri";
            // 
            // ribbonPage3
            // 
            ribbonPage3.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup5 });
            ribbonPage3.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("ribbonPage3.ImageOptions.SvgImage");
            ribbonPage3.Name = "ribbonPage3";
            ribbonPage3.Text = "Seyahat";
            // 
            // ribbonPageGroup5
            // 
            ribbonPageGroup5.ItemLinks.Add(btnRotalarYeni);
            ribbonPageGroup5.ItemLinks.Add(btnYeniRota);
            ribbonPageGroup5.ItemLinks.Add(btnSilRota);
            ribbonPageGroup5.ItemLinks.Add(btnAsistanYeni);
            ribbonPageGroup5.Name = "ribbonPageGroup5";
            ribbonPageGroup5.Text = "Seyahat İşemleri";
            // 
            // ribbonStatusBar
            // 
            ribbonStatusBar.Location = new Point(0, 626);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbon;
            ribbonStatusBar.Size = new Size(1350, 30);
            ribbonStatusBar.Click += ribbonStatusBar_Click;
            // 
            // accordionMenu
            // 
            accordionMenu.Dock = DockStyle.Left;
            accordionMenu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { accordionControlElement1, accordionControlElement2, accordionControlElement3 });
            accordionMenu.Location = new Point(0, 217);
            accordionMenu.Name = "accordionMenu";
            accordionMenu.Size = new Size(297, 409);
            accordionMenu.TabIndex = 2;
            accordionMenu.Click += accordionMenu_Click;
            // 
            // accordionControlElement1
            // 
            accordionControlElement1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceSehirler, aceYeniSehir, aceSehirSil, aceMekanlar, aceYeniMekan, aceMekanSil });
            accordionControlElement1.Expanded = true;
            accordionControlElement1.Name = "accordionControlElement1";
            accordionControlElement1.Text = "Destinasyon İşlemleri";
            // 
            // aceSehirler
            // 
            aceSehirler.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceSehirler.ImageOptions.SvgImage");
            aceSehirler.Name = "aceSehirler";
            aceSehirler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceSehirler.Text = "Şehirler";
            // 
            // aceYeniSehir
            // 
            aceYeniSehir.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceYeniSehir.ImageOptions.SvgImage");
            aceYeniSehir.Name = "aceYeniSehir";
            aceYeniSehir.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceYeniSehir.Text = "Şehir Ekle";
            // 
            // aceSehirSil
            // 
            aceSehirSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceSehirSil.ImageOptions.SvgImage");
            aceSehirSil.Name = "aceSehirSil";
            aceSehirSil.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceSehirSil.Text = "Şehir Sil";
            // 
            // aceMekanlar
            // 
            aceMekanlar.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceMekanlar.ImageOptions.SvgImage");
            aceMekanlar.Name = "aceMekanlar";
            aceMekanlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceMekanlar.Text = "Mekanlar";
            // 
            // aceYeniMekan
            // 
            aceYeniMekan.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceYeniMekan.ImageOptions.SvgImage");
            aceYeniMekan.Name = "aceYeniMekan";
            aceYeniMekan.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceYeniMekan.Text = "Mekan Ekle";
            // 
            // aceMekanSil
            // 
            aceMekanSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceMekanSil.ImageOptions.SvgImage");
            aceMekanSil.Name = "aceMekanSil";
            aceMekanSil.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceMekanSil.Text = "Mekan Sil";
            // 
            // accordionControlElement2
            // 
            accordionControlElement2.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceRotalar, aceYeniRota, aceRotaSil, aceAsistan });
            accordionControlElement2.Expanded = true;
            accordionControlElement2.Name = "accordionControlElement2";
            accordionControlElement2.Text = "Seyahat İşlemleri";
            // 
            // aceRotalar
            // 
            aceRotalar.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceRotalar.ImageOptions.SvgImage");
            aceRotalar.Name = "aceRotalar";
            aceRotalar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceRotalar.Text = "Rotalarım";
            // 
            // aceYeniRota
            // 
            aceYeniRota.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceYeniRota.ImageOptions.SvgImage");
            aceYeniRota.Name = "aceYeniRota";
            aceYeniRota.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceYeniRota.Text = "Rota Ekle";
            // 
            // aceRotaSil
            // 
            aceRotaSil.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceRotaSil.ImageOptions.SvgImage");
            aceRotaSil.Name = "aceRotaSil";
            aceRotaSil.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceRotaSil.Text = "Rota Sil";
            // 
            // aceAsistan
            // 
            aceAsistan.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceAsistan.ImageOptions.SvgImage");
            aceAsistan.Name = "aceAsistan";
            aceAsistan.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceAsistan.Text = "Akıllı Asistan";
            // 
            // accordionControlElement3
            // 
            accordionControlElement3.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { ı, aceCikis });
            accordionControlElement3.Expanded = true;
            accordionControlElement3.Name = "accordionControlElement3";
            accordionControlElement3.Text = "Oturum";
            // 
            // ı
            // 
            ı.Expanded = true;
            ı.HeaderVisible = false;
            ı.Name = "ı";
            ı.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            ı.Text = "Çıkış";
            // 
            // aceCikis
            // 
            aceCikis.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("aceCikis.ImageOptions.SvgImage");
            aceCikis.Name = "aceCikis";
            aceCikis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceCikis.Text = "Çıkış";
            // 
            // AnaPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1350, 656);
            Controls.Add(accordionMenu);
            Controls.Add(ribbon);
            Controls.Add(ribbonStatusBar);
            Name = "AnaPanel";
            Ribbon = ribbon;
            StatusBar = ribbonStatusBar;
            Text = "AnaPanel";
            Load += AnaPanel_Load;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)accordionMenu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem btnSehirler;
        private DevExpress.XtraBars.BarButtonItem btnMekanlar;
        private DevExpress.XtraBars.BarButtonItem btnRotalar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem btnAsistan;
        private DevExpress.XtraBars.BarButtonItem btnCikis;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.BarButtonItem btnMekanlarYeni;
        private DevExpress.XtraBars.BarButtonItem btnRotalarYeni;
        private DevExpress.XtraBars.BarButtonItem btnAsistanYeni;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionMenu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSehirler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMekanlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement2;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceRotalar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceAsistan;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement3;
        private DevExpress.XtraBars.Navigation.AccordionControlElement ı;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceCikis;
        private DevExpress.XtraBars.BarButtonItem btnYeniSehir;
        private DevExpress.XtraBars.BarButtonItem btnSehirSil;
        private DevExpress.XtraBars.BarButtonItem btnYeniMekan;
        private DevExpress.XtraBars.BarButtonItem btnMekanSil;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceYeniSehir;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSehirSil;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceYeniMekan;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMekanSil;
        private DevExpress.XtraBars.BarButtonItem btnYeniRota;
        private DevExpress.XtraBars.BarButtonItem btnSilRota;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceYeniRota;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceRotaSil;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage3;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup5;
    }
}