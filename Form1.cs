namespace ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly ModelServisi _modelServisi = new ModelServisi();
        private static readonly Font IpucuYazisi = new Font("Segoe UI", 11F);

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            btnResimSec.Click += (s, e) => ResimSec();
            picResim.Click += (s, e) => ResimSec();
            btnEgit.Click += btnEgit_Click;
            picResim.Paint += picResim_Paint;

            // Sürükle-bırak
            DragEnter += Form1_DragEnter;
            DragDrop += Form1_DragDrop;
        }

        // Açılışta daha önce eğitilmiş model varsa yükle
        private void Form1_Load(object? sender, EventArgs e)
        {
            string? hata = _modelServisi.ModeliYukle();
            if (hata == null)
            {
                ModelDurumunuGoster(null);
                Durum("Model yüklendi. Bir resim seçin.");
            }
            else
            {
                lblModelDurumu.Text = "Model yok - önce \"Modeli eğit\"e basın";
                lblModelDurumu.ForeColor = Color.FromArgb(255, 170, 120);
                Durum("Kayıtlı model bulunamadı.");
            }
        }

        // ---------------- Resim seçme ve tahmin ----------------

        private void ResimSec()
        {
            if (!ModelHazirMi()) return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Sınıflandırılacak resmi seçin";
                dialog.Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    ResmiGosterVeTahminEt(dialog.FileName);
            }
        }

        private void Form1_DragEnter(object? sender, DragEventArgs e)
        {
            // Sadece dosya sürükleniyorsa kabul et
            e.Effect = e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void Form1_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] dosyalar && dosyalar.Length > 0)
            {
                if (ModelHazirMi())
                    ResmiGosterVeTahminEt(dosyalar[0]);
            }
        }

        private bool ModelHazirMi()
        {
            if (_modelServisi.ModelHazir) return true;

            MessageBox.Show("Önce modeli eğitmeniz gerekiyor.\n\"Modeli eğit\" düğmesine basın.",
                "Model hazır değil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void ResmiGosterVeTahminEt(string dosyaYolu)
        {
            // 1) Resmi PictureBox'ta göster
            try
            {
                // Dosyayı kilitlememek için önce belleğe okuyup öyle açıyoruz
                using (var akis = new MemoryStream(File.ReadAllBytes(dosyaYolu)))
                using (var resim = Image.FromStream(akis))
                {
                    picResim.Image?.Dispose();
                    picResim.Image = new Bitmap(resim);
                }
                lblDosyaAdi.Text = Path.GetFileName(dosyaYolu);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Seçilen dosya geçerli bir resim değil.", "Geçersiz dosya",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Modelden tahmin al
            try
            {
                Cursor = Cursors.WaitCursor;
                List<SinifSkoru> skorlar = _modelServisi.Tahmin(dosyaYolu);
                SonuclariGoster(skorlar);
                Durum("Tahmin yapıldı: " + Path.GetFileName(dosyaYolu));
            }
            catch (Exception ex)
            {
                SonuclariTemizle();
                MessageBox.Show("Tahmin yapılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SonuclariGoster(List<SinifSkoru> skorlar)
        {
            SinifSkoru enIyi = skorlar[0];
            lblTahmin.Text = Tema.EtiketAdi(enIyi.Etiket);
            lblTahmin.ForeColor = Tema.KategoriRengi(enIyi.Etiket);

            bool yuksek = enIyi.Olasilik >= 0.8f;
            lblGuven.Text = $"Güven: %{enIyi.Olasilik * 100:0.0}  ·  {(yuksek ? "yüksek" : "orta")}";
            lblGuven.ForeColor = yuksek ? Tema.Basarili : Tema.Uyari;

            // Her kategori için bir olasılık çubuğu oluştur
            flpCubuklar.SuspendLayout();
            flpCubuklar.Controls.Clear();
            foreach (SinifSkoru s in skorlar)
            {
                flpCubuklar.Controls.Add(new OlasilikCubugu
                {
                    Etiket = Tema.EtiketAdi(s.Etiket),
                    Olasilik = s.Olasilik,
                    Renk = Tema.KategoriRengi(s.Etiket),
                    Width = flpCubuklar.ClientSize.Width - 6,
                    Margin = new Padding(0, 0, 0, 8)
                });
            }
            flpCubuklar.ResumeLayout();
        }

        private void SonuclariTemizle()
        {
            lblTahmin.Text = "-";
            lblTahmin.ForeColor = Color.FromArgb(31, 36, 48);
            lblGuven.Text = "Güven: -";
            lblGuven.ForeColor = Tema.SolukYazi;
            flpCubuklar.Controls.Clear();
        }

        // Resim yokken PictureBox'ın ortasına açıklama yaz
        private void picResim_Paint(object? sender, PaintEventArgs e)
        {
            if (picResim.Image != null) return;

            TextRenderer.DrawText(e.Graphics,
                "Resim seçmek için tıkla\nveya bir resmi buraya sürükle",
                IpucuYazisi, picResim.ClientRectangle, Tema.SolukYazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        // ---------------- Model eğitimi ----------------

        private async void btnEgit_Click(object? sender, EventArgs e)
        {
            string? veriKlasoru = VeriKlasorunuBul();
            if (veriKlasoru == null)
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "Kategori klasörlerini içeren Veri klasörünü seçin";
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    veriKlasoru = dialog.SelectedPath;
                }
            }

            var cevap = MessageBox.Show(
                "Model şu klasördeki resimlerle eğitilecek:\n" + veriKlasoru +
                "\n\nEğitim bilgisayara göre birkaç dakika sürebilir. İlk seferde internet bağlantısı gerekir. Başlatılsın mı?",
                "Modeli eğit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            var egitimFormu = new EgitimFormu();
            var ilerleme = new Progress<string>(mesaj => egitimFormu.GunlugeYaz(mesaj));

            btnEgit.Enabled = false;
            btnResimSec.Enabled = false;
            Durum("Model eğitiliyor...");
            egitimFormu.Show(this);

            try
            {
                // Eğitimi arka planda yap ki pencere donmasın
                EgitimSonucu sonuc = await Task.Run(() => _modelServisi.Egit(veriKlasoru, ilerleme));

                egitimFormu.Bitir(true,
                    $"Süre: {sonuc.Sure:mm\\:ss}\n" +
                    $"Eğitim resmi: {sonuc.EgitimResimSayisi}, test resmi: {sonuc.TestResimSayisi}\n" +
                    $"Test doğruluğu: %{sonuc.Dogruluk * 100:0.0}\n" +
                    $"Kategoriler: {string.Join(", ", sonuc.Etiketler.Select(Tema.EtiketAdi))}");

                ModelDurumunuGoster(sonuc.Dogruluk);
                lblVeriBilgisi.Text = $"{sonuc.Etiketler.Length} kategori · {sonuc.EgitimResimSayisi} eğitim resmi";
                Durum("Model eğitildi ve kaydedildi.");
            }
            catch (Exception ex)
            {
                egitimFormu.Bitir(false, "HATA: " + ex.Message);
                Durum("Eğitim başarısız.");
            }
            finally
            {
                btnEgit.Enabled = true;
                btnResimSec.Enabled = true;
            }
        }

        // Uygulamanın klasöründen yukarı doğru çıkarak "Veri" klasörünü arar
        private static string? VeriKlasorunuBul()
        {
            DirectoryInfo? klasor = new DirectoryInfo(AppContext.BaseDirectory);
            while (klasor != null)
            {
                string aday = Path.Combine(klasor.FullName, "Veri");
                if (Directory.Exists(aday)) return aday;
                klasor = klasor.Parent;
            }
            return null;
        }

        private void ModelDurumunuGoster(double? dogruluk)
        {
            string metin = "● Model hazır";
            if (dogruluk.HasValue)
                metin += $"  ·  %{dogruluk.Value * 100:0} doğruluk";
            lblModelDurumu.Text = metin;
            lblModelDurumu.ForeColor = Color.FromArgb(127, 224, 168);
        }

        private void Durum(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
