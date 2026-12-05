using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier;

/// <summary>
/// Ana pencere: görüntü seçme (düğme, sürükle-bırak ya da komut satırı), tahmin sonucu ve model durumu.
/// Komut satırında ya da sürükle-bırakta klasör verilirse toplu tahmin yapılır.
/// İş mantığı Services katmanındadır; form yalnızca gösterir ve kullanıcı olaylarını iletir.
/// </summary>
public partial class AnaForm : Form
{
    private readonly Siniflandirici _siniflandirici = new();
    private readonly string? _acilisGoruntusu;
    private int _tahminNo; // art arda görüntü açılırsa eski tahminin sonucu yenisini ezmesin
    private string? _acikGoruntu; // ekrandaki görüntü; model değişince yeniden sınıflandırılır

    // Olasılık tablosundaki her satır: kategori adı, çubuk, yüzde.
    private readonly List<(Label Ad, ProgressBar Cubuk, Label Yuzde)> _satirlar = [];
    private readonly Font _kalinYazi;

    public AnaForm(string? acilisGoruntusu = null)
    {
        InitializeComponent();
        _acilisGoruntusu = acilisGoruntusu;
        _kalinYazi = new Font(Font, FontStyle.Bold);

        // PictureBox.AllowDrop tasarımcıda görünmez; formun en büyük alanı resim kutusu olduğu için ona da bağlanır.
        picGoruntu.AllowDrop = true;
        picGoruntu.DragEnter += Goruntu_DragEnter;
        picGoruntu.DragDrop += Goruntu_DragDrop;

        // Toplu tahminde satırlar saniyede onlarca gelir; çift tamponlama listenin titremesini önler.
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(lstToplu, true);
    }

    // Komut satırı görüntüsü Load'da değil Shown'da açılır: Load'da gösterilen MessageBox formun arkasında kalıyordu.
    private async void AnaForm_Shown(object? sender, EventArgs e)
    {
        await AcilisModeliniYukleAsync();
        EgitimDugmeleriniGuncelle();
        if (_acilisGoruntusu is null) return;
        if (Directory.Exists(_acilisGoruntusu))
            await TopluTahminAsync(_acilisGoruntusu);
        else
            await GoruntuAcAsync(_acilisGoruntusu);
    }

    private void AnaForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        picGoruntu.Image?.Dispose();
        _siniflandirici.Dispose();
        _kalinYazi.Dispose();
    }

    // ---------------------------------------------------------------- model

    /// <summary>
    /// Açılışta önce kullanıcının eğittiği model, yoksa hazır model yüklenir.
    /// Kullanıcı modeli bozuksa hazır modele düşülür; hiçbiri yüklenemezse uygulama çökmez, tahmin kapalı kalır.
    /// </summary>
    private async Task AcilisModeliniYukleAsync()
    {
        var yol = Siniflandirici.VarsayilanModelYolu;
        if (await ModeliYukleAsync(yol) || yol == Siniflandirici.HazirModelYolu)
            return;
        await ModeliYukleAsync(Siniflandirici.HazirModelYolu);
    }

    /// <summary>Modeli arka planda yükler. Başarısızsa uyarı gösterir, tahmin düğmesini pasif yapar ve false döner.</summary>
    private async Task<bool> ModeliYukleAsync(string modelYolu)
    {
        btnGoruntuSec.Enabled = false;
        lblModelDurumu.Text = "Model: yükleniyor…";
        lblDurum.Text = "Model yükleniyor…";
        try
        {
            await Task.Run(() => _siniflandirici.Yukle(modelYolu)); // TensorFlow ilk yüklemede birkaç saniye sürer
        }
        catch (ModelBulunamadiException ex)
        {
            // Önceden yüklü bir model varsa (ör. eğitimden sonra yeniden yükleme) o kullanılmaya devam eder.
            btnGoruntuSec.Enabled = _siniflandirici.Yuklendi;
            lblModelDurumu.Text = _siniflandirici.Yuklendi ? ModelDurumMetni() : "Model: yüklenemedi";
            lblDurum.Text = "Model yüklenemedi: " + ex.DosyaYolu;
            MessageBox.Show(this,
                $"{ex.Message}\n\n{ex.DosyaYolu}\n\n" +
                (ex.InnerException is { } ic ? $"Ayrıntı: {ic.Message}\n\n" : "") +
                "Tahmin yapmak için \"Eğitim\" sekmesinden bir model eğitin.",
                "Model yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        KategorileriHazirla(_siniflandirici.Kategoriler);
        btnGoruntuSec.Enabled = true;
        lblModelDurumu.Text = ModelDurumMetni();
        lblModelDurumu.ToolTipText = modelYolu;
        lblDurum.Text = "Hazır. Bir görüntü seçin ya da pencereye sürükleyin.";
        if (_acikGoruntu is { } acik && File.Exists(acik))
            await GoruntuAcAsync(acik); // yeni modelin kategorileriyle tahmin yenilenir
        return true;
    }

    private string ModelDurumMetni()
    {
        var kaynak = _siniflandirici.ModelYolu == Siniflandirici.KullaniciModelYolu
            ? "kendi eğittiğiniz model" : "hazır model";
        return $"Model: {kaynak} — {_siniflandirici.Kategoriler.Count} kategori ({string.Join(", ", _siniflandirici.Kategoriler)})";
    }

    // ---------------------------------------------------------------- görüntü açma

    private async void btnGoruntuSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = "Görüntüler|" + string.Join(";", VeriSetiOkuyucu.Uzantilar.Select(u => "*" + u)) + "|Tüm dosyalar|*.*",
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await GoruntuAcAsync(dlg.FileName);
    }

    private void Goruntu_DragEnter(object? sender, DragEventArgs e)
    {
        // Tek dosya ya da tek klasör kabul edilir; klasör bırakılırsa toplu tahmin yapılır.
        e.Effect = e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: 1 }
            ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void Goruntu_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] { Length: 1 } yollar) return;
        if (Directory.Exists(yollar[0]))
            await TopluTahminAsync(yollar[0]);
        else
            await GoruntuAcAsync(yollar[0]);
    }

    /// <summary>Görüntüyü doğrular, gösterir ve (model yüklüyse) sınıflandırır.</summary>
    /// <remarks>Hatalar burada yakalanır: olay işleyicileri async void olduğu için kaçan bir hata uygulamayı kapatır.</remarks>
    private async Task GoruntuAcAsync(string yol)
    {
        int no = ++_tahminNo;
        try
        {
            Siniflandirici.GoruntuyuDogrula(yol); // geçersizse önceki görüntü ekranda kalır
            GoruntuyuGoster(yol);
            _acikGoruntu = yol;
            SonucuTemizle();

            if (!_siniflandirici.Yuklendi)
            {
                lblDurum.Text = $"{Path.GetFileName(yol)} açıldı, ancak model yüklü olmadığı için tahmin yapılamadı.";
                return;
            }

            lblDurum.Text = $"{Path.GetFileName(yol)} sınıflandırılıyor…";
            var sonuc = await Task.Run(() => _siniflandirici.Tahmin(yol));
            if (no != _tahminNo) return;

            SonucuGoster(sonuc);
            lblDurum.Text = sonuc.ToString();
        }
        catch (GecersizGoruntuException ex)
        {
            if (no != _tahminNo) return;
            SonucuTemizle();
            HataGoster("Geçersiz görüntü", $"Geçersiz görüntü: {Path.GetFileName(ex.DosyaYolu)} — {ex.Message}",
                $"{ex.Message}\n\n{ex.DosyaYolu}");
        }
        catch (ModelBulunamadiException ex)
        {
            HataGoster("Model bulunamadı", "Model yüklenemedi: " + ex.DosyaYolu, $"{ex.Message}\n\n{ex.DosyaYolu}");
        }
        catch (SiniflandiriciException ex)
        {
            HataGoster("Tahmin yapılamadı", "Tahmin yapılamadı: " + ex.Message, ex.Message);
        }
    }

    /// <summary>Hatayı hem durum çubuğuna yazar hem de kullanıcıya iletişim kutusuyla gösterir.</summary>
    private void HataGoster(string baslik, string durumMetni, string mesaj)
    {
        lblDurum.Text = durumMetni;
        MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void GoruntuyuGoster(string yol)
    {
        // Dosya kilitli kalmasın diye görüntü belleğe kopyalanır.
        Bitmap kopya;
        using (var akis = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var resim = Image.FromStream(akis))
        {
            kopya = new Bitmap(resim);
            YonuDuzelt(resim, kopya);
        }
        var eski = picGoruntu.Image;
        picGoruntu.Image = kopya;
        eski?.Dispose();
    }

    /// <summary>Telefon fotoğraflarındaki EXIF yön bilgisine göre görüntüyü döndürür (yalnızca gösterim için).</summary>
    private static void YonuDuzelt(Image kaynak, Bitmap hedef)
    {
        const int YonEtiketi = 0x0112;
        if (!kaynak.PropertyIdList.Contains(YonEtiketi)) return;
        var yon = kaynak.GetPropertyItem(YonEtiketi)?.Value?[0] ?? 1;
        var donus = yon switch
        {
            3 => RotateFlipType.Rotate180FlipNone,
            6 => RotateFlipType.Rotate90FlipNone,
            8 => RotateFlipType.Rotate270FlipNone,
            _ => RotateFlipType.RotateNoneFlipNone,
        };
        hedef.RotateFlip(donus);
    }

    // ---------------------------------------------------------------- sonuç gösterimi

    /// <summary>Olasılık tablosunu modelin kategorilerine göre yeniden kurar (kategori başına bir satır).</summary>
    private void KategorileriHazirla(IReadOnlyList<string> kategoriler)
    {
        tblOlasiliklar.SuspendLayout();
        foreach (Control c in tblOlasiliklar.Controls.Cast<Control>().ToList()) c.Dispose();
        tblOlasiliklar.Controls.Clear();
        tblOlasiliklar.RowStyles.Clear();
        _satirlar.Clear();

        tblOlasiliklar.RowCount = kategoriler.Count + 1; // son satır boşluğu doldurur
        for (int i = 0; i < kategoriler.Count; i++)
        {
            var ad = new Label { Name = $"lblKategori{i}", Text = kategoriler[i], AutoSize = true, Anchor = AnchorStyles.Left };
            var cubuk = new ProgressBar { Name = $"prgKategori{i}", Maximum = 1000, Height = 18, Dock = DockStyle.Fill, Margin = new Padding(3, 7, 3, 7) };
            var yuzde = new Label { Name = $"lblYuzde{i}", Text = "—", AutoSize = true, Anchor = AnchorStyles.Right };
            tblOlasiliklar.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblOlasiliklar.Controls.Add(ad, 0, i);
            tblOlasiliklar.Controls.Add(cubuk, 1, i);
            tblOlasiliklar.Controls.Add(yuzde, 2, i);
            _satirlar.Add((ad, cubuk, yuzde));
        }
        tblOlasiliklar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblOlasiliklar.ResumeLayout();
        SonucuTemizle();
    }

    /// <summary>Satırlar olasılığa göre büyükten küçüğe doldurulur; en olası kategori kalın yazılır.</summary>
    private void SonucuGoster(TahminSonucu sonuc)
    {
        lblTahmin.Text = sonuc.Etiket;
        lblGuven.Text = $"Güven: %{sonuc.Guven * 100:0.0}";
        lblKararsiz.Visible = sonuc.Kararsiz;

        for (int i = 0; i < _satirlar.Count && i < sonuc.Skorlar.Count; i++)
        {
            var (ad, cubuk, yuzde) = _satirlar[i];
            var skor = sonuc.Skorlar[i];
            ad.Text = skor.Kategori;
            ad.Font = i == 0 ? _kalinYazi : Font;
            cubuk.Value = Math.Clamp((int)Math.Round(skor.Olasilik * 1000), 0, 1000);
            yuzde.Text = $"%{skor.Olasilik * 100:0.0}";
        }
    }

    private void SonucuTemizle()
    {
        lblTahmin.Text = "—";
        lblGuven.Text = "Güven: —";
        lblKararsiz.Visible = false;
        foreach (var (_, cubuk, yuzde) in _satirlar)
        {
            cubuk.Value = 0;
            yuzde.Text = "—";
        }
    }
}
