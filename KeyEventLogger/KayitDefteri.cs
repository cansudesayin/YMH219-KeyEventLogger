using System.Text;

namespace KeyEventLogger
{
    // Tuş kayıtlarını tutar, kaydın açık/kapalı durumunu yönetir ve kayıtları dosyaya yazar
    public class KayitDefteri
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

        public IReadOnlyList<TusKaydi> Kayitlar => kayitlar;
        public bool KayitAcik { get; private set; }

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

        // Tüm kayıtları başlık bilgileriyle birlikte .txt dosyasına yazar
        public void TxtOlarakKaydet(string dosyaYolu)
        {
            using StreamWriter yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8);
            yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
            yazici.WriteLine($"Dosya oluşturma zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Toplam kayıt           : {kayitlar.Count}");
            yazici.WriteLine(new string('-', 50));
            yazici.WriteLine("Zaman          Olay      Tuş");

            foreach (TusKaydi kayit in kayitlar)
                yazici.WriteLine(kayit.ToString());
        }
    }
}