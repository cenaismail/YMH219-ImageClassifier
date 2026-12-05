using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;
using Microsoft.ML.Vision;

namespace ImageClassifier
{
    // Modeli eğitme, kaydetme, yükleme ve tahmin etme işlerini yapan sınıf.
    // Form bu sınıfı kullanır; ML.NET ayrıntılarını bilmek zorunda kalmaz.
    public class ModelServisi
    {
        private static readonly string[] DesteklenenUzantilar = { ".jpg", ".jpeg", ".png" };

        private readonly MLContext _mlContext = new MLContext(seed: 1);
        private PredictionEngine<ModelGirdisi, TahminSonucu>? _tahminMotoru;
        private string[] _etiketler = Array.Empty<string>();

        public string ModelYolu { get; }
        public string EtiketYolu { get; }
        public bool ModelHazir => _tahminMotoru != null;
        public IReadOnlyList<string> Etiketler => _etiketler;

        public ModelServisi()
        {
            ModelYolu = Path.Combine(AppContext.BaseDirectory, "model.zip");
            EtiketYolu = Path.Combine(AppContext.BaseDirectory, "etiketler.txt");
        }

        // ---------------- Eğitim ----------------

        public EgitimSonucu Egit(string veriKlasoru, IProgress<string>? ilerleme = null)
        {
            if (!Directory.Exists(veriKlasoru))
                throw new DirectoryNotFoundException("Veri klasörü bulunamadı:\n" + veriKlasoru);

            var baslangic = DateTime.Now;
            List<GoruntuVerisi> tumResimler = ResimleriOku(veriKlasoru);

            int sinifSayisi = tumResimler.Select(r => r.Label).Distinct().Count();
            if (sinifSayisi < 2)
                throw new InvalidOperationException(
                    "En az 2 kategori gerekli. Veri klasöründe her kategori için ayrı bir alt klasör olmalı.");
            if (tumResimler.Count < 10)
                throw new InvalidOperationException("Eğitim için çok az resim var (en az 10 olmalı).");

            ilerleme?.Report($"{tumResimler.Count} resim, {sinifSayisi} kategori bulundu.");

            // Resimleri karıştırıp %80 eğitim, %20 test olarak ayır
            var rastgele = new Random(1);
            var karisik = tumResimler.OrderBy(_ => rastgele.Next()).ToList();
            int testSayisi = Math.Max(sinifSayisi, karisik.Count / 5);
            List<GoruntuVerisi> testListesi = karisik.Take(testSayisi).ToList();
            List<GoruntuVerisi> egitimListesi = karisik.Skip(testSayisi).ToList();

            IDataView egitimVerisi = _mlContext.Data.LoadFromEnumerable(egitimListesi);
            IDataView testVerisi = _mlContext.Data.LoadFromEnumerable(testListesi);

            // 1) Ön işleme: etiketi sayıya çevir, resmi bayt olarak oku
            var onIsleme = _mlContext.Transforms.Conversion.MapValueToKey(
                    outputColumnName: "LabelAsKey",
                    inputColumnName: "Label",
                    keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue)
                .Append(_mlContext.Transforms.LoadRawImageBytes(
                    outputColumnName: "Image",
                    imageFolder: veriKlasoru,
                    inputColumnName: "ImagePath"));

            ITransformer onIslemeModeli = onIsleme.Fit(egitimVerisi);
            IDataView egitimHazir = onIslemeModeli.Transform(egitimVerisi);
            IDataView testHazir = onIslemeModeli.Transform(testVerisi);

            // Etiketlerin sırası (Score dizisindeki sıra ile aynı)
            VBuffer<ReadOnlyMemory<char>> anahtarlar = default;
            egitimHazir.Schema["LabelAsKey"].GetKeyValues(ref anahtarlar);
            string[] etiketler = anahtarlar.DenseValues().Select(k => k.ToString()).ToArray();

            // 2) Görüntü sınıflandırma eğiticisi (hazır MobileNet modeli üzerine transfer öğrenme)
            var secenekler = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                ValidationSet = testHazir,
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = 40,
                BatchSize = 8,
                LearningRate = 0.01f,
                TestOnTrainSet = false,
                ReuseTrainSetBottleneckCachedValues = true,
                ReuseValidationSetBottleneckCachedValues = true,
                WorkspacePath = Path.Combine(AppContext.BaseDirectory, "egitim-calisma-alani"),
                MetricsCallback = m => ilerleme?.Report(m.ToString())
            };

            var egitimHatti = _mlContext.MulticlassClassification.Trainers.ImageClassification(secenekler)
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            ilerleme?.Report("Eğitim başladı (ilk seferde hazır model internetten indirilir)...");
            ITransformer model = egitimHatti.Fit(egitimHazir);

            // 3) Modeli ve etiketleri kaydet
            _mlContext.Model.Save(model, egitimHazir.Schema, ModelYolu);
            File.WriteAllLines(EtiketYolu, etiketler);

            _tahminMotoru = _mlContext.Model.CreatePredictionEngine<ModelGirdisi, TahminSonucu>(model);
            _etiketler = etiketler;

            // 4) Test resimleriyle doğruluğu ölç
            int dogru = 0;
            foreach (GoruntuVerisi resim in testListesi)
            {
                string tahmin = Tahmin(resim.ImagePath)[0].Etiket;
                if (tahmin == resim.Label) dogru++;
            }

            return new EgitimSonucu
            {
                EgitimResimSayisi = egitimListesi.Count,
                TestResimSayisi = testListesi.Count,
                Dogruluk = (double)dogru / testListesi.Count,
                Etiketler = etiketler,
                Sure = DateTime.Now - baslangic
            };
        }

        // Klasördeki alt klasörleri kategori, içlerindeki resimleri örnek olarak okur
        private static List<GoruntuVerisi> ResimleriOku(string veriKlasoru)
        {
            var liste = new List<GoruntuVerisi>();
            foreach (string kategoriKlasoru in Directory.GetDirectories(veriKlasoru))
            {
                string etiket = Path.GetFileName(kategoriKlasoru);
                foreach (string dosya in Directory.GetFiles(kategoriKlasoru))
                {
                    if (DesteklenenUzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant()))
                        liste.Add(new GoruntuVerisi { ImagePath = dosya, Label = etiket });
                }
            }
            return liste;
        }

        // ---------------- Yükleme ----------------

        // Daha önce kaydedilmiş modeli yükler. Başarılıysa null, değilse hata mesajı döndürür.
        public string? ModeliYukle()
        {
            if (!File.Exists(ModelYolu) || !File.Exists(EtiketYolu))
                return "Kayıtlı model bulunamadı. Önce \"Modeli Eğit\" düğmesiyle modeli eğitin.";

            try
            {
                ITransformer model = _mlContext.Model.Load(ModelYolu, out DataViewSchema _);
                _tahminMotoru = _mlContext.Model.CreatePredictionEngine<ModelGirdisi, TahminSonucu>(model);
                _etiketler = File.ReadAllLines(EtiketYolu).Where(s => s.Trim() != "").ToArray();
                return null;
            }
            catch (Exception ex)
            {
                _tahminMotoru = null;
                return "Model dosyası okunamadı (bozuk olabilir). Modeli yeniden eğitin.\n\nAyrıntı: " + ex.Message;
            }
        }

        // ---------------- Tahmin ----------------

        // Tüm sınıfların olasılıklarını büyükten küçüğe sıralı döndürür
        public List<SinifSkoru> Tahmin(string resimYolu)
        {
            if (_tahminMotoru == null)
                throw new InvalidOperationException("Model yüklenmedi. Önce modeli eğitin.");
            if (!File.Exists(resimYolu))
                throw new FileNotFoundException("Resim dosyası bulunamadı.", resimYolu);
            if (!DesteklenenUzantilar.Contains(Path.GetExtension(resimYolu).ToLowerInvariant()))
                throw new NotSupportedException("Sadece .jpg, .jpeg ve .png dosyaları desteklenir.");

            var girdi = new ModelGirdisi { Image = File.ReadAllBytes(resimYolu), ImagePath = resimYolu };
            TahminSonucu sonuc = _tahminMotoru.Predict(girdi);

            var skorlar = new List<SinifSkoru>();
            for (int i = 0; i < sonuc.Score.Length; i++)
            {
                string etiket = i < _etiketler.Length ? _etiketler[i] : $"Sınıf {i + 1}";
                skorlar.Add(new SinifSkoru { Etiket = etiket, Olasilik = sonuc.Score[i] });
            }
            return skorlar.OrderByDescending(s => s.Olasilik).ToList();
        }
    }
}
