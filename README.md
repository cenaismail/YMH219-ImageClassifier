# YMH219-ImageClassifier — Hayvan Tanıyıcı

ML.NET ile eğitilmiş bir görüntü sınıflandırma modeli kullanarak, seçilen fotoğraftaki hayvanın
**penguen**, **zürafa** ya da **fil** olduğunu tahmin eden bir Windows Forms uygulaması.
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında, hazır bir makine öğrenmesi kütüphanesinin
bir uygulamaya entegre edilmesini göstermek amacıyla geliştirilmiştir.

## Kullanılan teknolojiler ve NuGet paketleri

- C# / .NET 10, Windows Forms
- `Microsoft.ML` 6.0.0
- `Microsoft.ML.Vision` 6.0.0 (görüntü sınıflandırma eğiticisi, transfer öğrenme)
- `Microsoft.ML.ImageAnalytics` 6.0.0 (görüntüleri yükleme)
- `SciSharp.TensorFlow.Redist` 2.10.0 (TensorFlow yerel kütüphanesi)

> Not: ML.NET 6 ile birlikte gelen TensorFlow.NET 0.100 sürümü, TensorFlow 2.10 ile uyumludur.
> Daha eski olan `SciSharp.TensorFlow.Redist` 2.3.1 kurulursa eğitim sırasında
> `EntryPointNotFoundException: TF_StringInit` hatası alınır.

## Veri seti ve eğitim ortamı

| Kategori | `Veri` klasöründeki resim | Ayrı deneme resmi (`TestResimleri`) |
|---|---|---|
| Penguen | 16 | 2 |
| Zürafa | 30 | 2 |
| Fil | 18 | 2 |

- Görüntüler Pinterest'ten toplanmış, kopyaları ayıklanmış `.jpg` fotoğraflardır.
- Her kategori `Veri` klasörü altında ayrı bir alt klasördedir; **klasör adı etiket olarak kullanılır.**
- Model: ML.NET `ImageClassificationTrainer`, **MobileNetV2** mimarisi (hazır model üzerine transfer öğrenme),
  40 epoch, batch size 8, öğrenme oranı 0.01.
- `Veri` klasöründeki 64 resim, eğitim sırasında %80 eğitim (52) / %20 doğrulama (12) olarak ayrılır.
  Doğrulama setinde ölçülen doğruluk: **%100**. `TestResimleri` klasöründeki 6 resim eğitimde hiç kullanılmaz.
- Eğitim ortamı: **CPU** (GPU kullanılmadı). Eğitim birkaç dakika sürer.

## Kurulum ve çalıştırma

1. Depoyu klonlayın:
   `git clone https://github.com/cenaismail/YMH219-ImageClassifier.git`
2. `ImageClassifier.slnx` dosyasını Visual Studio 2022 veya üstü ile açın
   (".NET masaüstü geliştirme" iş yükü yüklü olmalıdır).
3. NuGet paketleri ilk derlemede otomatik olarak indirilir. **F5** ile çalıştırın.
4. Uygulamada önce **Modeli eğit** düğmesine basın. Uygulama `Veri` klasörünü otomatik bulur.
   İlk eğitimde hazır MobileNet modeli internetten indirildiği için bağlantı gerekir.
5. Eğitim bitince **Resim seç** ile (ya da resmi pencereye sürükleyerek) bir fotoğraf seçin.
   `TestResimleri` klasöründeki resimler denemek için hazırdır.

Eğitilen model `bin\...\model.zip` olarak kaydedilir ve uygulama bir sonraki açılışta onu otomatik yükler.

## Özellikler

- Etiketli görüntü klasöründen model eğitme (eğitim ayrı bir pencerede, arayüz donmadan arka planda çalışır)
- Eğitilen modeli kaydetme ve açılışta otomatik yükleme
- Resim seçme veya sürükle-bırak ile tahmin
- Seçilen resmi PictureBox'ta gösterme
- Tahmin edilen kategori ve güven skoru (olasılık)
- **Tüm kategorilerin olasılıklarını** renkli çubuklarla listeleme (isteğe bağlı geliştirme)
- **Üç kategori** (isteğe bağlı geliştirme)

### Hata yönetimi

- Model dosyası yoksa veya bozuksa kullanıcı bilgilendirilir, "Modeli eğit" yönlendirmesi yapılır.
- Bulunamayan, desteklenmeyen (.jpg/.jpeg/.png dışı) veya bozuk resim dosyaları için uyarı gösterilir.
- Veri klasörü bulunamazsa kullanıcıdan klasör seçmesi istenir; 2'den az kategori veya çok az resim varsa eğitim başlatılmaz.
- Eğitim sırasında oluşan hatalar eğitim penceresinde gösterilir, uygulama çökmez.

## Proje yapısı

| Dosya | Görevi |
|---|---|
| `GoruntuVerisi.cs` | Veri sınıfları: eğitim girdisi, model girdisi, tahmin çıktısı, sınıf skoru, eğitim sonucu |
| `ModelServisi.cs` | Model eğitme, kaydetme, yükleme ve tahmin etme (ML.NET işlemleri burada) |
| `OlasilikCubugu.cs` | `Control` sınıfından türeyen, `OnPaint` ile kendini çizen olasılık çubuğu |
| `EgitimFormu.cs` | Eğitim ilerlemesini ve sonucunu gösteren pencere |
| `Tema.cs` | Uygulama renkleri ve etiketlerin ekrandaki adları |
| `Form1.cs` / `Form1.Designer.cs` | Ana pencere ve kullanıcı etkileşimi |

## Ekran görüntüleri

**Fil tahmini**

![Fil tahmini](ekran-goruntuleri/tahmin-fil.png)

**Zürafa tahmini**

![Zürafa tahmini](ekran-goruntuleri/tahmin-zurafa.png)

**Penguen tahmini** (sürü fotoğrafında güven daha düşük)

![Penguen tahmini](ekran-goruntuleri/tahmin-penguen.png)

## Bilinen sınırlamalar / geliştirme notları

- Veri seti küçüktür (64 resim). Eğitim setinde az bulunan türden fotoğraflarda
  (örneğin gün batımında penguen sürüsü) güven skoru düşebilir.
- Doğrulama seti 12 resimden oluştuğu için %100 doğruluk iyimser bir ölçümdür; daha büyük bir test setiyle değer düşebilir.
- Model yalnızca bu üç hayvanı tanır; farklı bir hayvan fotoğrafı verilirse yine bu üçünden birini tahmin eder.
- Eğitim ilk seferde internet bağlantısı gerektirir.
- İleride yapılabilecekler: bir klasördeki tüm resimleri toplu tahmin etme, sonuçları dosyaya kaydetme,
  daha fazla kategori ve daha büyük veri seti.

## Geliştirici

- **Ad Soyad:** Cena İsmail
- **Öğrenci No:** 250541615

## Geliştirme sürecine dair not

Bu projenin geliştirilmesinde yapay zekâ asistanı (Claude) kullanılmıştır.
Asistan; adım adım yönlendirme, kod örnekleri, veri setinin düzenlenmesi ve hata ayıklama konusunda yardımcı oldu.
Veri setinin toplanması, proje kurulumu, test, ekran görüntüleri ve GitHub süreci öğrenci tarafından yürütülmüştür;
kodun tamamı incelenmiş ve açıklanabilir durumdadır.
