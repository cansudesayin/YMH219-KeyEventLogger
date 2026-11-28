namespace KeyEventLogger
{
    public enum OlayTuru
    {
        KeyDown,
        KeyUp
    }

    // Tek bir klavye olayının kaydı: ne zaman, hangi olay, hangi tuş
    public class TusKaydi
    {
        public DateTime Zaman { get; }
        public OlayTuru Olay { get; }
        public Keys Tus { get; }
        public Keys Degistiriciler { get; }     // o anda basılı olan Ctrl, Shift, Alt

        public TusKaydi(DateTime zaman, OlayTuru olay, Keys tus, Keys degistiriciler)
        {
            Zaman = zaman;
            Olay = olay;
            Tus = tus;
            Degistiriciler = degistiriciler;
        }

        // Ekranda görünecek tuş adı, ör. "A", "Ctrl + C", "Shift + 1"
        public string TusAdi
        {
            get
            {
                string ad = OkunabilirAd(Tus);

                if (Degistiriciler == Keys.None || DegistiriciTusMu(Tus))
                    return ad;

                List<string> parcalar = new List<string>();
                if (Degistiriciler.HasFlag(Keys.Control)) parcalar.Add("Ctrl");
                if (Degistiriciler.HasFlag(Keys.Shift)) parcalar.Add("Shift");
                if (Degistiriciler.HasFlag(Keys.Alt)) parcalar.Add("Alt");
                parcalar.Add(ad);

                return string.Join(" + ", parcalar);
            }
        }

        public override string ToString()
        {
            return $"{Zaman:HH:mm:ss.fff}   {Olay,-7}   {TusAdi}";
        }

        private static bool DegistiriciTusMu(Keys tus)
        {
            return tus is Keys.ShiftKey or Keys.ControlKey or Keys.Menu
                or Keys.LShiftKey or Keys.RShiftKey or Keys.LControlKey or Keys.RControlKey
                or Keys.LMenu or Keys.RMenu;
        }

        // Teknik tuş adlarını (Capital, Back, ControlKey...) kullanıcının anlayacağı adlara çevirir
        private static string OkunabilirAd(Keys tus)
        {
            return tus switch
            {
                Keys.Capital => "CapsLock",
                Keys.Back => "Backspace",
                Keys.Return => "Enter",
                Keys.Space => "Boşluk",
                Keys.Escape => "Esc",
                Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
                Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
                Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
                Keys.LWin or Keys.RWin => "Windows",
                _ when tus >= Keys.D0 && tus <= Keys.D9 => ((int)tus - (int)Keys.D0).ToString(),
                _ => tus.ToString()
            };
        }
    }
}