namespace ImageClassifier
{
    // Eğitim için bir görüntü: dosya yolu ve etiketi (klasör adı)
    public class GoruntuVerisi
    {
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";
    }

    // Modele verilen girdi: görüntünün baytları
    public class ModelGirdisi
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public uint LabelAsKey { get; set; }
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";
    }

    // Modelin çıktısı: tahmin edilen etiket ve her sınıfın olasılığı
    public class TahminSonucu
    {
        public string PredictedLabel { get; set; } = "";
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    // Arayüzde gösterilecek tek bir sınıfın skoru
    public class SinifSkoru
    {
        public string Etiket { get; set; } = "";
        public float Olasilik { get; set; }
    }

    // Eğitim bittiğinde döndürülen özet
    public class EgitimSonucu
    {
        public int EgitimResimSayisi { get; set; }
        public int TestResimSayisi { get; set; }
        public double Dogruluk { get; set; }          // 0..1 arası
        public string[] Etiketler { get; set; } = Array.Empty<string>();
        public TimeSpan Sure { get; set; }
    }
}
