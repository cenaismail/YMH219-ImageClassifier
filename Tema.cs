namespace ImageClassifier
{
    // Uygulamanın renkleri tek yerde. Temayı değiştirmek için sadece burayı düzenlemek yeter.
    public static class Tema
    {
        public static readonly Color BaslikArka = Color.FromArgb(30, 42, 58);
        public static readonly Color BaslikAltYazi = Color.FromArgb(169, 182, 200);
        public static readonly Color Vurgu = Color.FromArgb(47, 128, 237);
        public static readonly Color VurguAcik = Color.FromArgb(238, 241, 246);
        public static readonly Color SayfaArka = Color.FromArgb(244, 246, 250);
        public static readonly Color Kart = Color.White;
        public static readonly Color Kenarlik = Color.FromArgb(227, 230, 236);
        public static readonly Color SolukYazi = Color.FromArgb(122, 131, 148);
        public static readonly Color Basarili = Color.FromArgb(30, 158, 90);
        public static readonly Color Uyari = Color.FromArgb(217, 138, 18);
        public static readonly Color Hata = Color.FromArgb(200, 60, 60);

        // Her kategori için çubuk rengi
        public static Color KategoriRengi(string etiket)
        {
            return etiket switch
            {
                "penguen" => Color.FromArgb(47, 128, 237),
                "zurafa" => Color.FromArgb(242, 169, 59),
                "fil" => Color.FromArgb(142, 111, 216),
                _ => Color.FromArgb(120, 130, 145)
            };
        }

        // Klasör adlarını ekranda Türkçe karakterlerle göster
        public static string EtiketAdi(string etiket)
        {
            return etiket switch
            {
                "penguen" => "Penguen",
                "zurafa" => "Zürafa",
                "fil" => "Fil",
                _ => etiket
            };
        }
    }
}
