namespace ImageClassifier
{
    // Eğitim sırasında açılan küçük pencere: ilerleme mesajlarını ve sonucu gösterir.
    // Kontrolleri tasarımcı yerine kodla oluşturuyoruz.
    public class EgitimFormu : Form
    {
        private readonly Label _lblBaslik = new Label();
        private readonly ProgressBar _ilerlemeCubugu = new ProgressBar();
        private readonly TextBox _txtGunluk = new TextBox();
        private readonly Button _btnKapat = new Button();

        public bool EgitimSuruyor { get; private set; } = true;

        public EgitimFormu()
        {
            Text = "Model eğitiliyor";
            Size = new Size(620, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Tema.Kart;
            Font = new Font("Segoe UI", 9.75F);
            Padding = new Padding(16);

            _lblBaslik.Text = "Model eğitiliyor, lütfen bekleyin...";
            _lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblBaslik.Dock = DockStyle.Top;
            _lblBaslik.Height = 32;

            _ilerlemeCubugu.Style = ProgressBarStyle.Marquee;
            _ilerlemeCubugu.Dock = DockStyle.Top;
            _ilerlemeCubugu.Height = 8;

            _txtGunluk.Multiline = true;
            _txtGunluk.ReadOnly = true;
            _txtGunluk.ScrollBars = ScrollBars.Vertical;
            _txtGunluk.Font = new Font("Consolas", 9F);
            _txtGunluk.BackColor = Tema.SayfaArka;
            _txtGunluk.BorderStyle = BorderStyle.None;
            _txtGunluk.Dock = DockStyle.Fill;

            _btnKapat.Text = "Kapat";
            _btnKapat.Dock = DockStyle.Bottom;
            _btnKapat.Height = 36;
            _btnKapat.Enabled = false;
            _btnKapat.FlatStyle = FlatStyle.Flat;
            _btnKapat.FlatAppearance.BorderSize = 0;
            _btnKapat.BackColor = Tema.Vurgu;
            _btnKapat.ForeColor = Color.White;
            _btnKapat.Click += (s, e) => Close();

            var bosluk1 = new Panel { Dock = DockStyle.Top, Height = 12 };
            var bosluk2 = new Panel { Dock = DockStyle.Bottom, Height = 12 };

            // Dock sırası: son eklenen en dışa yerleşir
            Controls.Add(_txtGunluk);
            Controls.Add(bosluk1);
            Controls.Add(_ilerlemeCubugu);
            Controls.Add(_lblBaslik);
            Controls.Add(bosluk2);
            Controls.Add(_btnKapat);

            // Eğitim sürerken pencere kapatılamasın
            FormClosing += (s, e) => { if (EgitimSuruyor) e.Cancel = true; };
        }

        public void GunlugeYaz(string mesaj)
        {
            _txtGunluk.AppendText(mesaj + Environment.NewLine);
        }

        public void Bitir(bool basarili, string ozet)
        {
            EgitimSuruyor = false;
            _ilerlemeCubugu.Style = ProgressBarStyle.Continuous;
            _ilerlemeCubugu.Value = basarili ? 100 : 0;
            _lblBaslik.Text = basarili ? "Eğitim tamamlandı" : "Eğitim başarısız";
            _lblBaslik.ForeColor = basarili ? Tema.Basarili : Tema.Hata;
            Text = _lblBaslik.Text;
            GunlugeYaz("");
            GunlugeYaz(ozet);
            _btnKapat.Enabled = true;
            _btnKapat.Focus();
        }
    }
}
