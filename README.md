# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Seçilen bir çiçek fotoğrafının **hangi türe ait olduğunu tahmin eden** bir Windows Forms uygulaması: Papatya, Karahindiba, Gül, Ayçiçeği, Lale.
Model **ML.NET** ile kodla eğitilir (Model Builder kullanılmadı). ImageNet üzerinde önceden eğitilmiş **MobileNetV2** ağı üzerine *transfer learning* yapılır. Uygulama tahmin edilen türü, güven skorunu ve tüm türlerin olasılıklarını gösterir. Bir klasördeki tüm görüntüleri toplu tahmin edip sonuçları CSV'ye kaydedebilir. Kendi veri klasörünüzle modeli yeniden de eğitebilirsiniz.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi (ML.NET Image Classifier)

## Ekran Görüntüleri

**Tahmin:** solda seçilen görüntü, sağda tahmin edilen tür, güven skoru ve **tüm kategorilerin olasılıkları** (büyükten küçüğe, en olası kalın).

![Tahmin ekranı](docs/tahmin.png)

**Kararsız tahmin:** en olası iki kategori birbirine çok yakınsa (fark < 15 puan) turuncu uyarı çıkar. Burada Papatya %50,7, Ayçiçeği %48,4.

![Kararsız tahmin uyarısı](docs/kararsiz.png)

**Toplu tahmin:** klasördeki (alt klasörler dahil) tüm görüntüler arka planda sınıflandırılır. Alt klasör adı kategori adıysa doğruluk hesaplanır, yanlış tahminler kırmızımsı, bozuk dosyalar gri "atlandı" olarak listelenir. Bir satıra tıklayınca görüntü solda açılır. Sonuçlar CSV'ye kaydedilebilir.

![Toplu tahmin](docs/toplu-tahmin.png)

**Eğitim paneli:** veri klasörü seçilir, kategori başına görüntü sayısı gösterilir, model arka planda eğitilir (ilerleme + iptal). Bitince test doğruluğu ve karışıklık matrisi yazılır, yeni model hemen kullanılır.

![Eğitim paneli](docs/egitim-paneli.png)

**Hata bildirimi:** görüntü olmayan ya da bozuk bir dosya açılınca uygulama çökmez. Mesaj gösterilir, durum çubuğuna yazılır, önceki görüntü ekranda kalır.

![Hata mesajı](docs/hata-mesaji.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`), **x64**
- Windows Forms
- NuGet:
  - **Microsoft.ML** 6.0.0: `MLContext`, veri yükleme, eğitim/test bölme, `PredictionEngine`, değerlendirme
  - **Microsoft.ML.Vision** 6.0.0: `ImageClassificationTrainer` (MobileNetV2 ile transfer learning)
  - **Microsoft.ML.ImageAnalytics** 6.0.0: `LoadRawImageBytes` (görüntü dosyasını modele bayt olarak verme)
  - **SciSharp.TensorFlow.Redist** 2.11.4: ML.NET'in arka planda kullandığı yerel TensorFlow kütüphaneleri (yalnızca 64 bit)

## Kurulum ve Çalıştırma

Gereksinim: Windows 10/11 **64 bit**, [.NET 10 SDK](https://dotnet.microsoft.com/download).

**Visual Studio ile:** `YMH219-ImageClassifier.slnx` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**

```bash
git clone https://github.com/mehmet-furkan/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet run
# bir görüntüyle açmak için:
dotnet run -- "C:\yol\resim.jpg"
# bir klasördeki tüm görüntüleri toplu tahmin etmek için:
dotnet run -- "C:\yol\klasor"
```

Eğitilmiş model (`Model/model.zip`, ~22 MB) repoda gelir ve derleme çıktısına kopyalanır, yani **uygulama eğitim yapmadan ilk açılışta tahmin verir**.

### Modeli yeniden eğitmek (isteğe bağlı)

1. Veri setini indirip hazırlayın (~220 MB indirir, her türden ilk 150 fotoğrafı Türkçe adlı klasörlere kopyalar):

   ```powershell
   powershell -ExecutionPolicy Bypass -File tools\veri-hazirla.ps1
   # kategori başına farklı sayı için:
   powershell -ExecutionPolicy Bypass -File tools\veri-hazirla.ps1 -KategoriBasina 300
   ```

   Sonuç: `veri\cicekler\Papatya, Karahindiba, Gül, Ayçiçeği, Lale` (`veri/` `.gitignore`'dadır, repoya girmez).
2. Uygulamada **Eğitim** sekmesi → **Veri klasörü seç…** → `veri\cicekler`.
3. **Modeli eğit**. Bittiğinde yeni model `%LocalAppData%\YMH219-ImageClassifier\model.zip` olarak kaydedilir ve yüklenir. Hazır model dosyası değiştirilmez.
4. **Hazır modele dön** ile kendi modelinizi silip repodaki modele geri dönebilirsiniz.

Kendi kategorilerinizle de eğitebilirsiniz: her kategori için bir alt klasör (klasör adı = kategori adı), en az 2 kategori, her birinde en az 5 görüntü (`.jpg .jpeg .png .bmp`).

## Temel Özellikler

- **Görüntü seçme:** düğme, sürükle-bırak ya da komut satırı argümanı. Görüntü `PictureBox`'ta gösterilir (telefon fotoğraflarının EXIF yönü düzeltilir).
- **Tahmin:** tahmin edilen kategori + **güven skoru** (modelin o kategoriye verdiği olasılık).
- **Tüm kategorilerin olasılıkları:** her kategori için çubuk ve yüzde, büyükten küçüğe.
- **Kararsızlık uyarısı:** en olası iki kategori arasındaki fark 15 puandan azsa uyarı.
- **Toplu tahmin:** klasör seçilir (ya da pencereye klasör sürüklenir). Görüntüler `Task.Run` içinde tahmin edilir, sonuçlar geldikçe listelenir (dosya, gerçek, tahmin, güven, kararsız). **Durdur** ile yarıda kesilebilir.
  - Bozuk dosyalar atlanır, sayısı özette bildirilir.
  - Dosyanın klasör adı bir kategoriyle eşleşiyorsa (ör. `test\Lale\x.jpg`) **doğruluk** hesaplanır: `Doğruluk (klasör adına göre): %88,7 (133/150)`.
- **CSV'ye kaydetme:** UTF-8 (BOM'lu) ve `;` ayırıcılı, Türkçe Excel'de çift tıklayınca Türkçe karakterler ve sütunlar doğru açılır. Her satırda dosya, gerçek kategori, tahmin, güven, kararsız, doğru mu, durum ve her kategorinin olasılığı.
- **Eğitim paneli:** klasör özeti, tur (epoch) sayısı, arka planda eğitim, canlı ilerleme, iptal, test doğruluğu ve karışıklık matrisi, hazır modele dönüş.
- **Arayüz hiç donmaz:** model yükleme, tahmin, toplu tahmin ve eğitim arka planda çalışır.

## Nasıl Çalışır?

```
            ┌─────────────── eğitim (ModelEgitici) ───────────────┐
klasörler ─►│ etiket → anahtar   görüntü → bayt   MobileNetV2      │─► model.zip
(Papatya/…) │ (MapValueToKey)    (LoadRawImage-   (ImageNet'te     │
            │                     Bytes)          eğitilmiş) +     │
            │                                     yeni son katman  │
            └──────────────────────────────────────────────────────┘
görüntü ─► Siniflandirici (PredictionEngine) ─► Score[] (her kategori için olasılık) ─► TahminSonucu
```

- **Transfer learning:** Sıfırdan bir sinir ağı eğitmek milyonlarca görüntü ve güçlü bir GPU ister. Bunun yerine ImageNet'teki 1 milyondan fazla görüntüyle önceden eğitilmiş **MobileNetV2** kullanılır. Bu ağın ilk katmanları zaten kenar, doku, şekil gibi genel görsel özellikleri tanır. Ağ bir "özellik çıkarıcı" olarak dondurulur: her görüntü bir kez ağdan geçirilir ve sayısal bir özellik vektörüne (*bottleneck*) çevrilir. Yalnızca en sondaki sınıflandırma katmanı bizim 5 kategorimiz için yeniden eğitilir. Böylece kategori başına 150 görüntü ve sıradan bir CPU yeterli olur. İlk eğitimde temel model (MobileNetV2) internetten indirilir.
- **Eğitim/test bölme:** veri karıştırılır (sabit tohum, tekrarlanabilir), %80'i eğitime, %20'si teste ayrılır. Test görüntüleri eğitimde hiç görülmez. Doğruluk bu görüntülerde ölçülür.
- **Güven skoru nereden gelir:** modelin son katmanı **softmax** ile her kategori için 0–1 arası, toplamı 1 olan bir olasılık üretir (`Score` sütunu). `Score` dizisindeki sıranın hangi kategoriye karşılık geldiği modelin şemasındaki *slot name*'lerden okunur, bu yüzden kategori adları koda yazılmamıştır. Model değişirse arayüz kendini yeni kategorilere göre kurar.
- **`PredictionEngine` iş parçacığı güvenli değildir:** tahminler arka planda yapıldığı ve toplu tahmin sürerken kullanıcı listeden başka bir görüntü açabildiği için her `Predict` çağrısı bir kilit (`lock`) içinde yapılır.

## Ölçüm

**Eğitim ortamı:** Intel Core i5-12450H (8 çekirdek) **CPU**, 16 GB RAM, GPU kullanılmadı. **5 kategori**, kategori başına 150 görüntü (toplam 750). 30 tur (epoch), MobileNetV2.

| | Sonuç |
|---|---|
| Eğitim / test | 595 / 155 görüntü |
| **Test doğruluğu** | **%87,7** (sınıf ortalaması %87,3) |
| Eğitim süresi (CPU) | ilk eğitim 52 sn (özellik çıkarma dahil), sonraki eğitimler ~30 sn |
| Eğitimde hiç kullanılmamış 200 görüntü | 172/200 doğru (%86) |
| Toplu tahmin denemesi: her türden eğitimde kullanılmamış 30 görüntü + 2 bozuk dosya | 150 görüntüde 133 doğru (**%88,7**), 2 bozuk dosya atlandı, 5 kararsız, ~2 sn |

**Karışıklık matrisi (test kümesi, 155 görüntü).** Satır: gerçek tür, sütun: tahmin.

| Gerçek \ Tahmin | Lale | Gül | Ayçiçeği | Karahindiba | Papatya | Duyarlılık (recall) |
|---|---|---|---|---|---|---|
| **Lale** | **22** | 3 | 1 | 0 | 0 | %84,6 |
| **Gül** | 2 | **34** | 1 | 1 | 1 | %87,2 |
| **Ayçiçeği** | 1 | 0 | **21** | 3 | 1 | %80,8 |
| **Karahindiba** | 1 | 0 | 2 | **27** | 0 | %90,0 |
| **Papatya** | 0 | 0 | 1 | 1 | **32** | %94,1 |

En çok karışan çiftler **Lale ↔ Gül** (ikisi de kırmızı/pembe, kapalı taç yaprak) ve **Ayçiçeği ↔ Karahindiba** (ikisi de sarı). En iyi ayırt edilen Papatya (beyaz yapraklar, sarı göbek).

## Veri Seti

- **TensorFlow flower_photos** (`https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz`): 5 tür, ~3.700 fotoğraf. Fotoğraflar Flickr'dan alınmıştır.
- Lisans: **Creative Commons Attribution 2.0 (CC-BY 2.0)**. Fotoğrafçıların listesi arşivdeki `LICENSE.txt` dosyasındadır (`tools/veri-hazirla.ps1` bunu `veri\cicekler\LISANS-flower_photos.txt` olarak kopyalar).
- Veri seti ve fotoğraflar **repoya konmadı**. Yalnızca eğitilmiş model (`Model/model.zip`) repodadır.
- Ekran görüntülerinde görünen fotoğraflar (CC-BY 2.0, Flickr):
  - Lale: *rajapal* ([3396033831](https://www.flickr.com/photos/rajapal/3396033831/))
  - Papatya: *Shaury Nash* ([4757448834](https://www.flickr.com/photos/shaury/4757448834/))
  - Ayçiçeği tarlası: *Giorgio Minguzzi* ([4868595281](https://www.flickr.com/photos/iz4aks/4868595281/))
  - Ayçiçekleri (eğitim paneli): *liz west* ([1008566138](https://www.flickr.com/photos/calliope/1008566138/))

## Proje Yapısı

```
Models/
  GoruntuVerisi.cs            → eğitim örneği: görüntü yolu + etiket (klasör adı)
  TahminSonucu.cs             → record: tüm kategorilerin skorları (büyükten küçüğe), etiket, güven, kararsız mı
  EgitimSonucu.cs             → record: doğruluk, eğitim/test sayısı, süre, karışıklık matrisi
  TopluTahmin.cs              → TopluTahminSatiri (dosya, gerçek, sonuç ya da hata) + TopluTahminOzeti (doğruluk)
Services/
  VeriSetiOkuyucu.cs          → klasör → etiketli örnekler; desteklenen uzantılar; kategori özeti
  ModelEgitici.cs             → ML.NET pipeline: MapValueToKey → LoadRawImageBytes → ImageClassification (MobileNetV2)
  Siniflandirici.cs           → model.zip yükleme, PredictionEngine (kilitli), görüntü doğrulama, kategori adları
  TopluSiniflandirici.cs      → klasördeki görüntüleri sırayla tahmin, bozukları atlama, klasör adından gerçek etiket
  SonucDosyaServisi.cs        → toplu sonuçları CSV'ye yazma (UTF-8 BOM, ';', tr-TR sayılar)
  SiniflandiriciException.cs  → SiniflandiriciException ← ModelBulunamadiException, GecersizGoruntuException,
                                 VeriSetiException, SonucDosyasiException
AnaForm.cs                    → görüntü açma, tahmin gösterimi, model yükleme
AnaForm.Toplu.cs              → "Toplu tahmin" sekmesi (aynı formun partial parçası)
AnaForm.Egitim.cs             → "Eğitim" sekmesi (partial)
AnaForm.Designer.cs           → form tasarımı
Program.cs                    → giriş noktası; komut satırındaki görüntü/klasör forma verilir
Model/model.zip               → hazır eğitilmiş model (5 çiçek türü)
tools/veri-hazirla.ps1        → veri setini indirip Türkçe klasörlere hazırlayan betik
docs/                         → README ekran görüntüleri
```

Form yalnızca gösterir ve kullanıcı olaylarını iletir. Tüm ML.NET ve dosya işleri `Services` katmanındadır.

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Seçilen dosya yok | `GecersizGoruntuException` → "Dosya bulunamadı." mesajı |
| Desteklenmeyen uzantı (ör. `.txt`) | "Desteklenmeyen dosya türü. Desteklenenler: .jpg, .jpeg, .png, .bmp" |
| Uzantısı `.jpg` ama görüntü değil / bozuk | "Dosya bir görüntü değil ya da bozuk." (ekran görüntüsü yukarıda), önceki görüntü ekranda kalır |
| TensorFlow'un çözemediği görüntü | "Görüntü çözümlenemedi; dosya bozuk olabilir." |
| Model dosyası yok ya da bozuk | `ModelBulunamadiException` → uyarı + aranan yol. Uygulama çökmez, tahmin düğmesi pasif olur, durum çubuğunda "Model: yüklenemedi" yazar |
| Kendi eğittiğiniz model bozuk | Hazır modele otomatik düşülür |
| Eğitim klasörü uygun değil (yok, < 2 kategori, kategori başına < 5 görüntü) | `VeriSetiException` → neden klasör özetinin altında yazar, "Modeli eğit" pasif kalır |
| Eğitim sırasında hata (bozuk görüntü, temel model indirilemedi, disk dolu) | Mesaj gösterilir. Model önce geçici dosyaya kaydedildiği için mevcut model bozulmaz |
| Eğitim iptal edildi | Bir sonraki adımda durur, mevcut model değişmez |
| Eğitim sürerken pencere kapatılıyor | Onay sorulur. Kapatılırsa eğitim iptal edilir, model kaydedilmez |
| Toplu tahminde bozuk dosya | İş durmaz: satır gri "atlandı" yazılır, nedeni ipucunda ve CSV'de, sayısı özette |
| Toplu tahmin klasöründe görüntü yok | "Klasörde görüntü bulunamadı." |
| CSV yazılamadı (dosya Excel'de açık, yazma izni yok) | `SonucDosyasiException` → "Dosya yazılamadı. Başka bir programda (ör. Excel) açık olabilir." |

## Bilinen Sınırlamalar

- **Yalnızca 5 çiçek türünü tanır.** Model "bu nedir?" sorusunu değil, "bu 5 türden hangisine en çok benziyor?" sorusunu cevaplar. Başka bir şey verilirse (kedi, araba, başka bir çiçek) **yine bu 5 türden birini söyler**. Softmax olasılıkları toplamı her zaman 1'dir, "hiçbiri" seçeneği yoktur. **Kararsız** uyarısı bu durumu kısmen yakalar (olasılık iki türe bölünür), ama model yabancı bir nesneye de yüksek güven verebilir. Gerçek bir çözüm için eğitime "diğer" kategorisi eklenmelidir.
- **Küçük veri:** kategori başına 150 görüntü. Benzer renkli türler (Lale–Gül, Ayçiçeği–Karahindiba) birbirine karışabiliyor. `-KategoriBasina 300` ile daha fazla veri doğruluğu artırır, eğitim süresini uzatır.
- **x64 gerekli:** TensorFlow'un yerel kütüphaneleri yalnızca 64 bittir, proje `PlatformTarget=x64` ile derlenir. 32 bit ya da ARM Windows'ta çalışmaz.
- **İlk eğitimde temel model indirilir:** MobileNetV2 (`mobilenet_v2.meta`, ~25 MB) ilk eğitimde internetten `%TEMP%\MLNET` klasörüne indirilir. Eğitim ara dosyaları `%LocalAppData%\YMH219-ImageClassifier\egitim-calisma` klasöründe tutulur. İnternet yoksa eğitim hata verir. Hazır modelle **tahmin için internet gerekmez**.
- Eğitim yalnızca CPU ile denendi. GPU desteği (`Microsoft.ML.Vision` + CUDA) eklenmedi.
- Toplu tahmin sonuçları uygulama kapanınca kaybolur. Saklamak için CSV'ye kaydedilmelidir.

## Öğrenci

**Mehmet Furkan Akyar** — 240541056
