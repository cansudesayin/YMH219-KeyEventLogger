namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly KayitDefteri defter = new KayitDefteri();

        // Arayüz kontrolleri
        private readonly Button btnBaslat = new Button();
        private readonly Button btnDurdur = new Button();
        private readonly Button btnTemizle = new Button();
        private readonly Button btnKaydet = new Button();
        private readonly CheckBox chkKeyUp = new CheckBox();
        private readonly Label lblDurum = new Label();
        private readonly TextBox txtDeneme = new TextBox();
        private readonly ListBox lstKayitlar = new ListBox();
        private readonly Label lblToplam = new Label();
        private readonly ListBox lstEnSik = new ListBox();
        private readonly StatusStrip durumCubugu = new StatusStrip();
        private readonly ToolStripStatusLabel lblBilgi = new ToolStripStatusLabel();

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();

            // Tuş olaylarını önce form yakalar. Bu olaylar yalnızca bu pencere aktifken tetiklenir;
            // sistem genelinde dinleme (global hook) yapılmaz.
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;

            DurumuGuncelle();
            IstatistikleriGuncelle();
        }

        // Tüm kontrolleri kodla oluşturup yerleştirir
        private void ArayuzuOlustur()
        {
            Text = "Key Event Logger - YMH219";
            ClientSize = new Size(900, 620);
            MinimumSize = new Size(720, 450);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            btnBaslat.Text = "▶ Başlat";
            btnBaslat.AutoSize = true;
            btnBaslat.Click += BtnBaslat_Click;

            btnDurdur.Text = "■ Durdur";
            btnDurdur.AutoSize = true;
            btnDurdur.Click += BtnDurdur_Click;

            btnTemizle.Text = "Temizle";
            btnTemizle.AutoSize = true;
            btnTemizle.Click += BtnTemizle_Click;

            btnKaydet.Text = "TXT Olarak Kaydet";
            btnKaydet.AutoSize = true;
            btnKaydet.Click += BtnKaydet_Click;

            chkKeyUp.Text = "KeyUp olaylarını da kaydet";
            chkKeyUp.AutoSize = true;
            chkKeyUp.Margin = new Padding(12, 8, 3, 3);

            // Kayıt durumu göstergesi (yeşil = açık, gri = kapalı)
            lblDurum.AutoSize = false;
            lblDurum.Size = new Size(190, 32);
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.ForeColor = Color.White;
            lblDurum.Margin = new Padding(12, 3, 3, 3);

            FlowLayoutPanel aracCubugu = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            aracCubugu.Controls.AddRange(new Control[] { btnBaslat, btnDurdur, btnTemizle, btnKaydet, chkKeyUp, lblDurum });

            Label lblUyari = new Label
            {
                Text = "ℹ Bu uygulama yalnızca kendi penceresi aktifken basılan tuşları gösterir. " +
                       "Arka planda çalışmaz, başka uygulamalardan veri toplamaz ve kayıtları hiçbir yere göndermez.",
                Dock = DockStyle.Fill,
                ForeColor = Color.DimGray
            };

            Label lblDeneme = new Label
            {
                Text = "Deneme alanı (buraya yazabilirsiniz):",
                AutoSize = true,
                Margin = new Padding(3, 6, 3, 3)
            };
            txtDeneme.Dock = DockStyle.Fill;

            lstKayitlar.Dock = DockStyle.Fill;
            lstKayitlar.Font = new Font("Consolas", 10F);
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.HorizontalScrollbar = true;

            // ----- İstatistik paneli -----
            lblToplam.AutoSize = true;
            lblToplam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToplam.Margin = new Padding(3, 6, 3, 6);

            Label lblEnSikBaslik = new Label { Text = "En sık kullanılan 5 tuş:", AutoSize = true };

            lstEnSik.Dock = DockStyle.Fill;
            lstEnSik.Font = new Font("Consolas", 10F);
            lstEnSik.IntegralHeight = false;

            TableLayoutPanel istatistikIc = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            istatistikIc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            istatistikIc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            istatistikIc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            istatistikIc.Controls.Add(lblToplam, 0, 0);
            istatistikIc.Controls.Add(lblEnSikBaslik, 0, 1);
            istatistikIc.Controls.Add(lstEnSik, 0, 2);

            GroupBox grpIstatistik = new GroupBox { Text = "İstatistikler", Dock = DockStyle.Fill };
            grpIstatistik.Controls.Add(istatistikIc);

            // Kayıt listesi (sol, %70) ve istatistikler (sağ, %30) yan yana
            TableLayoutPanel altBolum = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            altBolum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            altBolum.Controls.Add(lstKayitlar, 0, 0);
            altBolum.Controls.Add(grpIstatistik, 1, 0);

            TableLayoutPanel ana = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(8)
            };
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // butonlar ve durum
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));     // bilgilendirme metni
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // "Deneme alanı" etiketi
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // deneme kutusu
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));     // kayıtlar + istatistikler

            ana.Controls.Add(aracCubugu, 0, 0);
            ana.Controls.Add(lblUyari, 0, 1);
            ana.Controls.Add(lblDeneme, 0, 2);
            ana.Controls.Add(txtDeneme, 0, 3);
            ana.Controls.Add(altBolum, 0, 4);

            lblBilgi.Text = "Hazır. Kayda başlamak için Başlat'a basın.";
            durumCubugu.Items.Add(lblBilgi);

            Controls.Add(ana);
            Controls.Add(durumCubugu);
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            defter.Baslat();
            DurumuGuncelle();
            txtDeneme.Focus();          // yazmaya hemen başlanabilsin
            Bilgi("Kayıt başladı. Tuşlara basabilirsiniz.");
        }

        private void BtnDurdur_Click(object? sender, EventArgs e)
        {
            defter.Durdur();
            DurumuGuncelle();
            Bilgi($"Kayıt durduruldu. Toplam kayıt: {defter.Kayitlar.Count}");
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            defter.Temizle();
            lstKayitlar.Items.Clear();
            IstatistikleriGuncelle();
            Bilgi("Ekrandaki kayıtlar temizlendi.");
        }

        // Kayıtları kullanıcının seçtiği konuma .txt olarak yazar
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (defter.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek tuş kaydı yok.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog pencere = new SaveFileDialog
            {
                Title = "Kayıtları TXT olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                defter.TxtOlarakKaydet(pencere.FileName);
                Bilgi($"{defter.Kayitlar.Count} kayıt dosyaya yazıldı: {Path.GetFileName(pencere.FileName)}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Kaydetme hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                Bilgi("Kaydetme başarısız!");
            }
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            TusKaydi? kayit = defter.Ekle(OlayTuru.KeyDown, e.KeyCode, e.Modifiers);
            if (kayit != null)
                ListeyeEkle(kayit);
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (!chkKeyUp.Checked) return;

            TusKaydi? kayit = defter.Ekle(OlayTuru.KeyUp, e.KeyCode, e.Modifiers);
            if (kayit != null)
                ListeyeEkle(kayit);
        }

        private void ListeyeEkle(TusKaydi kayit)
        {
            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;     // en son kayıt görünsün
            IstatistikleriGuncelle();
            Bilgi($"Toplam kayıt: {defter.Kayitlar.Count}");
        }

        // Toplam tuş sayısını ve en sık kullanılan 5 tuşu günceller
        private void IstatistikleriGuncelle()
        {
            lblToplam.Text = $"Toplam tuş basımı: {defter.ToplamTusBasimi}";

            lstEnSik.BeginUpdate();
            lstEnSik.Items.Clear();
            foreach ((string tus, int adet) in defter.EnSikKullanilanlar(5))
                lstEnSik.Items.Add($"{tus,-12} {adet,3} kez");
            lstEnSik.EndUpdate();
        }

        // Kayıt durumuna göre göstergeyi, butonları ve pencere başlığını günceller
        private void DurumuGuncelle()
        {
            bool acik = defter.KayitAcik;

            lblDurum.Text = acik ? "● KAYIT AÇIK" : "○ KAYIT KAPALI";
            lblDurum.BackColor = acik ? Color.SeaGreen : Color.Gray;
            btnBaslat.Enabled = !acik;
            btnDurdur.Enabled = acik;
            Text = acik ? "Key Event Logger - YMH219  [KAYIT AÇIK]" : "Key Event Logger - YMH219";
        }

        private void Bilgi(string mesaj)
        {
            lblBilgi.Text = mesaj;
        }
    }
}