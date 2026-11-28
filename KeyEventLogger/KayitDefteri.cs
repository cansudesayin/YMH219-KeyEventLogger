using System.Text;

namespace KeyEventLogger
{
    // Tuş kayıtlarını tutar, kaydın açık/kapalı durumunu yönetir, istatistik çıkarır ve dosyaya yazar
    public class KayitDefteri
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

        public IReadOnlyList<TusKaydi> Kayitlar => kayitlar;
        public bool KayitAcik { get; private set; }

        // İstatistiklerde yalnızca KeyDown olayları sayılır (her tuş basışı bir kez)
        public int ToplamTusBasimi => kayitlar.Count(k => k.Olay == OlayTuru.KeyDown);

        public void Baslat()
        {
            KayitAcik = true;
        }

        public void Durdur()
        {
            KayitAcik = false;
        }

        // Kayıt açıksa yeni kaydı ekleyip döndürür; kapalıysa hiçbir şey eklemez ve null döner
        public TusKaydi? Ekle(OlayTuru olay, Keys tus, Keys degistiriciler)
        {
            if (!KayitAcik) return null;

            TusKaydi kayit = new TusKaydi(DateTime.Now, olay, tus, degistiriciler);
            kayitlar.Add(kayit);
            return kayit;
        }

        public void Temizle()
        {
            kayitlar.Clear();
        }

        // En sık basılan tuşları (tuş adı, adet) olarak döndürür
        public List<(string Tus, int Adet)> EnSikKullanilanlar(int adet)
        {
            return kayitlar
                .Where(k => k.Olay == OlayTuru.KeyDown)
                .GroupBy(k => k.TusAdi)
                .Select(g => (Tus: g.Key, Adet: g.Count()))
                .OrderByDescending(x => x.Adet)
                .ThenBy(x => x.Tus)
                .Take(adet)
                .ToList();
        }

        // Tüm kayıtları, başlık bilgileri ve istatistiklerle birlikte .txt dosyasına yazar
        public void TxtOlarakKaydet(string dosyaYolu)
        {
            using StreamWriter yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8);
            yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
            yazici.WriteLine($"Dosya oluşturma zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Toplam kayıt           : {kayitlar.Count}");
            yazici.WriteLine($"Toplam tuş basımı      : {ToplamTusBasimi}");
            yazici.WriteLine();

            yazici.WriteLine("En sık kullanılan tuşlar:");
            foreach ((string tus, int adet) in EnSikKullanilanlar(5))
                yazici.WriteLine($"  {tus,-15} {adet} kez");
            yazici.WriteLine();

            yazici.WriteLine(new string('-', 50));
            yazici.WriteLine("Zaman          Olay      Tuş");
            foreach (TusKaydi kayit in kayitlar)
                yazici.WriteLine(kayit.ToString());
        }
    }
}