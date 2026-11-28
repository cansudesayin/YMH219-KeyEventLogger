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

        // Ekranda görünecek tuş adı, ör. "A", "Control + C", "Shift + D1"
        public string TusAdi
        {
            get
            {
                bool tusKendisiDegistirici = Tus is Keys.ShiftKey or Keys.ControlKey or Keys.Menu
                    or Keys.LShiftKey or Keys.RShiftKey or Keys.LControlKey or Keys.RControlKey
                    or Keys.LMenu or Keys.RMenu;

                if (Degistiriciler == Keys.None || tusKendisiDegistirici)
                    return Tus.ToString();

                return $"{Degistiriciler.ToString().Replace(", ", " + ")} + {Tus}";
            }
        }

        public override string ToString()
        {
            return $"{Zaman:HH:mm:ss.fff}   {Olay,-7}   {TusAdi}";
        }
    }
}