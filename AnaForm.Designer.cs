#nullable disable

namespace ImageClassifier;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        picGoruntu = new PictureBox();
        pnlSag = new Panel();
        sekmeler = new TabControl();
        tabTahmin = new TabPage();
        btnGoruntuSec = new Button();
        lblIpucu = new Label();
        grpSonuc = new GroupBox();
        lblTahmin = new Label();
        lblGuven = new Label();
        lblKararsiz = new Label();
        grpOlasiliklar = new GroupBox();
        tblOlasiliklar = new TableLayoutPanel();
        tabToplu = new TabPage();
        btnTopluSec = new Button();
        btnTopluDurdur = new Button();
        prgToplu = new ProgressBar();
        lblTopluOzet = new Label();
        lstToplu = new ListView();
        btnCsvKaydet = new Button();
        colTopluDosya = new ColumnHeader();
        colTopluGercek = new ColumnHeader();
        colTopluTahmin = new ColumnHeader();
        colTopluGuven = new ColumnHeader();
        colTopluKararsiz = new ColumnHeader();
        tabEgitim = new TabPage();
        btnVeriKlasoruSec = new Button();
        txtVeriKlasoru = new TextBox();
        lstKlasorOzeti = new ListView();
        colKategori = new ColumnHeader();
        colGoruntuSayisi = new ColumnHeader();
        lblKlasorDurumu = new Label();
        lblTur = new Label();
        nudTur = new NumericUpDown();
        btnEgit = new Button();
        btnIptal = new Button();
        lstIlerleme = new ListBox();
        lblEgitimSonucu = new Label();
        btnHazirModeleDon = new Button();
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblModelDurumu = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        pnlSag.SuspendLayout();
        sekmeler.SuspendLayout();
        tabTahmin.SuspendLayout();
        grpSonuc.SuspendLayout();
        grpOlasiliklar.SuspendLayout();
        tabToplu.SuspendLayout();
        tabEgitim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTur).BeginInit();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // picGoruntu
        //
        picGoruntu.BackColor = Color.FromArgb(32, 32, 36);
        picGoruntu.Dock = DockStyle.Fill;
        picGoruntu.Location = new Point(0, 0);
        picGoruntu.Name = "picGoruntu";
        picGoruntu.Size = new Size(710, 678);
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.TabIndex = 0;
        picGoruntu.TabStop = false;
        //
        // pnlSag
        //
        pnlSag.Controls.Add(sekmeler);
        pnlSag.Dock = DockStyle.Right;
        pnlSag.Location = new Point(710, 0);
        pnlSag.Name = "pnlSag";
        pnlSag.Padding = new Padding(6);
        pnlSag.Size = new Size(450, 678);
        pnlSag.TabIndex = 1;
        //
        // sekmeler
        //
        sekmeler.Controls.Add(tabTahmin);
        sekmeler.Controls.Add(tabToplu);
        sekmeler.Controls.Add(tabEgitim);
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.Location = new Point(6, 6);
        sekmeler.Name = "sekmeler";
        sekmeler.SelectedIndex = 0;
        sekmeler.Size = new Size(438, 666);
        sekmeler.TabIndex = 0;
        //
        // tabTahmin
        //
        tabTahmin.Controls.Add(grpOlasiliklar);
        tabTahmin.Controls.Add(grpSonuc);
        tabTahmin.Controls.Add(lblIpucu);
        tabTahmin.Controls.Add(btnGoruntuSec);
        tabTahmin.Location = new Point(4, 24);
        tabTahmin.Name = "tabTahmin";
        tabTahmin.Padding = new Padding(3);
        tabTahmin.Size = new Size(430, 638);
        tabTahmin.TabIndex = 0;
        tabTahmin.Text = "Tahmin";
        tabTahmin.UseVisualStyleBackColor = true;
        //
        // btnGoruntuSec
        //
        btnGoruntuSec.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnGoruntuSec.Font = new Font("Segoe UI", 10F);
        btnGoruntuSec.Location = new Point(12, 12);
        btnGoruntuSec.Name = "btnGoruntuSec";
        btnGoruntuSec.Size = new Size(404, 40);
        btnGoruntuSec.TabIndex = 0;
        btnGoruntuSec.Text = "🖼  Görüntü seç…";
        btnGoruntuSec.Click += btnGoruntuSec_Click;
        //
        // lblIpucu
        //
        lblIpucu.AutoSize = true;
        lblIpucu.ForeColor = SystemColors.GrayText;
        lblIpucu.Location = new Point(12, 58);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.TabIndex = 1;
        lblIpucu.Text = "…ya da bir görüntüyü pencereye sürükleyip bırakın.";
        //
        // grpSonuc
        //
        grpSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSonuc.Controls.Add(lblTahmin);
        grpSonuc.Controls.Add(lblGuven);
        grpSonuc.Controls.Add(lblKararsiz);
        grpSonuc.Location = new Point(12, 84);
        grpSonuc.Name = "grpSonuc";
        grpSonuc.Size = new Size(404, 136);
        grpSonuc.TabIndex = 2;
        grpSonuc.TabStop = false;
        grpSonuc.Text = "Tahmin";
        //
        // lblTahmin
        //
        lblTahmin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTahmin.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTahmin.Location = new Point(10, 20);
        lblTahmin.Name = "lblTahmin";
        lblTahmin.Size = new Size(384, 46);
        lblTahmin.TabIndex = 0;
        lblTahmin.Text = "—";
        //
        // lblGuven
        //
        lblGuven.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblGuven.Font = new Font("Segoe UI", 11F);
        lblGuven.Location = new Point(12, 70);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(382, 24);
        lblGuven.TabIndex = 1;
        lblGuven.Text = "Güven: —";
        //
        // lblKararsiz
        //
        lblKararsiz.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblKararsiz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblKararsiz.ForeColor = Color.FromArgb(200, 90, 0);
        lblKararsiz.Location = new Point(12, 98);
        lblKararsiz.Name = "lblKararsiz";
        lblKararsiz.Size = new Size(382, 32);
        lblKararsiz.TabIndex = 2;
        lblKararsiz.Text = "⚠ Model kararsız: en olası iki kategori birbirine çok yakın.";
        lblKararsiz.Visible = false;
        //
        // grpOlasiliklar
        //
        grpOlasiliklar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpOlasiliklar.Controls.Add(tblOlasiliklar);
        grpOlasiliklar.Location = new Point(12, 228);
        grpOlasiliklar.Name = "grpOlasiliklar";
        grpOlasiliklar.Padding = new Padding(8);
        grpOlasiliklar.Size = new Size(404, 398);
        grpOlasiliklar.TabIndex = 3;
        grpOlasiliklar.TabStop = false;
        grpOlasiliklar.Text = "Tüm kategorilerin olasılıkları";
        //
        // tblOlasiliklar — satırlar model yüklenince koddan eklenir (kategori başına bir satır)
        //
        tblOlasiliklar.AutoScroll = true;
        tblOlasiliklar.ColumnCount = 3;
        tblOlasiliklar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        tblOlasiliklar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblOlasiliklar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        tblOlasiliklar.Dock = DockStyle.Fill;
        tblOlasiliklar.Location = new Point(8, 24);
        tblOlasiliklar.Name = "tblOlasiliklar";
        tblOlasiliklar.Size = new Size(388, 366);
        tblOlasiliklar.TabIndex = 0;
        //
        // tabToplu
        //
        tabToplu.Controls.Add(btnCsvKaydet);
        tabToplu.Controls.Add(lstToplu);
        tabToplu.Controls.Add(lblTopluOzet);
        tabToplu.Controls.Add(prgToplu);
        tabToplu.Controls.Add(btnTopluDurdur);
        tabToplu.Controls.Add(btnTopluSec);
        tabToplu.Location = new Point(4, 24);
        tabToplu.Name = "tabToplu";
        tabToplu.Padding = new Padding(3);
        tabToplu.Size = new Size(430, 638);
        tabToplu.TabIndex = 1;
        tabToplu.Text = "Toplu tahmin";
        tabToplu.UseVisualStyleBackColor = true;
        //
        // btnTopluSec
        //
        btnTopluSec.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnTopluSec.Enabled = false;
        btnTopluSec.Font = new Font("Segoe UI", 10F);
        btnTopluSec.Location = new Point(12, 12);
        btnTopluSec.Name = "btnTopluSec";
        btnTopluSec.Size = new Size(296, 40);
        btnTopluSec.TabIndex = 0;
        btnTopluSec.Text = "📂  Klasördeki tüm görüntüler…";
        btnTopluSec.Click += btnTopluSec_Click;
        //
        // btnTopluDurdur
        //
        btnTopluDurdur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTopluDurdur.Enabled = false;
        btnTopluDurdur.Location = new Point(314, 12);
        btnTopluDurdur.Name = "btnTopluDurdur";
        btnTopluDurdur.Size = new Size(102, 40);
        btnTopluDurdur.TabIndex = 1;
        btnTopluDurdur.Text = "■  Durdur";
        btnTopluDurdur.Click += btnTopluDurdur_Click;
        //
        // prgToplu
        //
        prgToplu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        prgToplu.Location = new Point(12, 60);
        prgToplu.Name = "prgToplu";
        prgToplu.Size = new Size(404, 16);
        prgToplu.TabIndex = 2;
        //
        // lblTopluOzet
        //
        lblTopluOzet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTopluOzet.Location = new Point(12, 82);
        lblTopluOzet.Name = "lblTopluOzet";
        lblTopluOzet.Size = new Size(404, 50);
        lblTopluOzet.TabIndex = 3;
        lblTopluOzet.Text = "Bir klasör seçin: içindeki (ve alt klasörlerindeki) tüm görüntüler sınıflandırılır. Alt klasör adı kategori adıysa doğruluk da hesaplanır.";
        //
        // lstToplu — satıra tıklanınca görüntü solda gösterilir
        //
        lstToplu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstToplu.Columns.AddRange(new ColumnHeader[] { colTopluDosya, colTopluGercek, colTopluTahmin, colTopluGuven, colTopluKararsiz });
        lstToplu.FullRowSelect = true;
        lstToplu.HideSelection = false;
        lstToplu.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lstToplu.Location = new Point(12, 136);
        lstToplu.MultiSelect = false;
        lstToplu.Name = "lstToplu";
        lstToplu.ShowItemToolTips = true;
        lstToplu.Size = new Size(404, 446);
        lstToplu.TabIndex = 4;
        lstToplu.View = View.Details;
        lstToplu.SelectedIndexChanged += lstToplu_SelectedIndexChanged;
        //
        // btnCsvKaydet
        //
        btnCsvKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnCsvKaydet.Enabled = false;
        btnCsvKaydet.Location = new Point(12, 590);
        btnCsvKaydet.Name = "btnCsvKaydet";
        btnCsvKaydet.Size = new Size(404, 34);
        btnCsvKaydet.TabIndex = 5;
        btnCsvKaydet.Text = "💾  Sonuçları CSV'ye kaydet…";
        btnCsvKaydet.Click += btnCsvKaydet_Click;
        //
        // colTopluDosya
        //
        colTopluDosya.Text = "Dosya";
        colTopluDosya.Width = 120;
        //
        // colTopluGercek
        //
        colTopluGercek.Text = "Gerçek";
        colTopluGercek.Width = 72;
        //
        // colTopluTahmin
        //
        colTopluTahmin.Text = "Tahmin";
        colTopluTahmin.Width = 76;
        //
        // colTopluGuven
        //
        colTopluGuven.Text = "Güven";
        colTopluGuven.TextAlign = HorizontalAlignment.Right;
        colTopluGuven.Width = 54;
        //
        // colTopluKararsiz
        //
        colTopluKararsiz.Text = "Kararsız";
        colTopluKararsiz.Width = 56;
        //
        // tabEgitim
        //
        tabEgitim.Controls.Add(btnHazirModeleDon);
        tabEgitim.Controls.Add(lblEgitimSonucu);
        tabEgitim.Controls.Add(lstIlerleme);
        tabEgitim.Controls.Add(btnIptal);
        tabEgitim.Controls.Add(btnEgit);
        tabEgitim.Controls.Add(nudTur);
        tabEgitim.Controls.Add(lblTur);
        tabEgitim.Controls.Add(lblKlasorDurumu);
        tabEgitim.Controls.Add(lstKlasorOzeti);
        tabEgitim.Controls.Add(txtVeriKlasoru);
        tabEgitim.Controls.Add(btnVeriKlasoruSec);
        tabEgitim.Location = new Point(4, 24);
        tabEgitim.Name = "tabEgitim";
        tabEgitim.Padding = new Padding(3);
        tabEgitim.Size = new Size(430, 638);
        tabEgitim.TabIndex = 2;
        tabEgitim.Text = "Eğitim";
        tabEgitim.UseVisualStyleBackColor = true;
        //
        // btnVeriKlasoruSec
        //
        btnVeriKlasoruSec.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnVeriKlasoruSec.Location = new Point(12, 12);
        btnVeriKlasoruSec.Name = "btnVeriKlasoruSec";
        btnVeriKlasoruSec.Size = new Size(404, 32);
        btnVeriKlasoruSec.TabIndex = 0;
        btnVeriKlasoruSec.Text = "📁  Veri klasörü seç…";
        btnVeriKlasoruSec.Click += btnVeriKlasoruSec_Click;
        //
        // txtVeriKlasoru — yol elle de yazılabilir/yapıştırılabilir; her değişiklikte özet yenilenir
        //
        txtVeriKlasoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtVeriKlasoru.Location = new Point(12, 50);
        txtVeriKlasoru.Name = "txtVeriKlasoru";
        txtVeriKlasoru.PlaceholderText = "Her kategori için bir alt klasör içeren klasör";
        txtVeriKlasoru.Size = new Size(404, 23);
        txtVeriKlasoru.TabIndex = 1;
        txtVeriKlasoru.TextChanged += txtVeriKlasoru_TextChanged;
        //
        // lstKlasorOzeti
        //
        lstKlasorOzeti.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lstKlasorOzeti.Columns.AddRange(new ColumnHeader[] { colKategori, colGoruntuSayisi });
        lstKlasorOzeti.FullRowSelect = true;
        lstKlasorOzeti.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lstKlasorOzeti.Location = new Point(12, 80);
        lstKlasorOzeti.MultiSelect = false;
        lstKlasorOzeti.Name = "lstKlasorOzeti";
        lstKlasorOzeti.Size = new Size(404, 110);
        lstKlasorOzeti.TabIndex = 2;
        lstKlasorOzeti.View = View.Details;
        //
        // colKategori
        //
        colKategori.Text = "Kategori (alt klasör)";
        colKategori.Width = 280;
        //
        // colGoruntuSayisi
        //
        colGoruntuSayisi.Text = "Görüntü";
        colGoruntuSayisi.TextAlign = HorizontalAlignment.Right;
        colGoruntuSayisi.Width = 90;
        //
        // lblKlasorDurumu
        //
        lblKlasorDurumu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblKlasorDurumu.ForeColor = SystemColors.GrayText;
        lblKlasorDurumu.Location = new Point(12, 194);
        lblKlasorDurumu.Name = "lblKlasorDurumu";
        lblKlasorDurumu.Size = new Size(404, 34);
        lblKlasorDurumu.TabIndex = 3;
        lblKlasorDurumu.Text = "Henüz klasör seçilmedi.";
        //
        // lblTur
        //
        lblTur.AutoSize = true;
        lblTur.Location = new Point(12, 238);
        lblTur.Name = "lblTur";
        lblTur.TabIndex = 4;
        lblTur.Text = "Tur sayısı (epoch):";
        //
        // nudTur
        //
        nudTur.Location = new Point(150, 234);
        nudTur.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        nudTur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudTur.Name = "nudTur";
        nudTur.Size = new Size(70, 23);
        nudTur.TabIndex = 5;
        nudTur.Value = new decimal(new int[] { 30, 0, 0, 0 });
        //
        // btnEgit
        //
        btnEgit.Enabled = false;
        btnEgit.Location = new Point(12, 266);
        btnEgit.Name = "btnEgit";
        btnEgit.Size = new Size(170, 34);
        btnEgit.TabIndex = 6;
        btnEgit.Text = "▶  Modeli eğit";
        btnEgit.Click += btnEgit_Click;
        //
        // btnIptal
        //
        btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnIptal.Enabled = false;
        btnIptal.Location = new Point(186, 266);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(230, 34);
        btnIptal.TabIndex = 7;
        btnIptal.Text = "■  İptal";
        btnIptal.Click += btnIptal_Click;
        //
        // lstIlerleme
        //
        lstIlerleme.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstIlerleme.Font = new Font("Consolas", 8.25F);
        lstIlerleme.HorizontalScrollbar = true;
        lstIlerleme.IntegralHeight = false;
        lstIlerleme.Location = new Point(12, 308);
        lstIlerleme.Name = "lstIlerleme";
        lstIlerleme.Size = new Size(404, 214);
        lstIlerleme.TabIndex = 8;
        //
        // lblEgitimSonucu
        //
        lblEgitimSonucu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblEgitimSonucu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEgitimSonucu.Location = new Point(12, 528);
        lblEgitimSonucu.Name = "lblEgitimSonucu";
        lblEgitimSonucu.Size = new Size(404, 56);
        lblEgitimSonucu.TabIndex = 9;
        //
        // btnHazirModeleDon
        //
        btnHazirModeleDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnHazirModeleDon.Enabled = false;
        btnHazirModeleDon.Location = new Point(12, 590);
        btnHazirModeleDon.Name = "btnHazirModeleDon";
        btnHazirModeleDon.Size = new Size(404, 34);
        btnHazirModeleDon.TabIndex = 10;
        btnHazirModeleDon.Text = "↺  Hazır modele dön (kendi modelimi sil)";
        btnHazirModeleDon.Click += btnHazirModeleDon_Click;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, lblModelDurumu });
        durumCubugu.Location = new Point(0, 678);
        durumCubugu.Name = "durumCubugu";
        durumCubugu.Size = new Size(1160, 22);
        durumCubugu.TabIndex = 2;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır.";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblModelDurumu
        //
        lblModelDurumu.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblModelDurumu.Name = "lblModelDurumu";
        lblModelDurumu.Text = "Model: yükleniyor…";
        //
        // AnaForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1160, 700);
        Controls.Add(picGoruntu);
        Controls.Add(pnlSag);
        Controls.Add(durumCubugu);
        MinimumSize = new Size(960, 600);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Görüntü Sınıflandırıcı (ML.NET)";
        Shown += AnaForm_Shown;
        FormClosing += AnaForm_FormClosing;
        FormClosed += AnaForm_FormClosed;
        DragEnter += Goruntu_DragEnter;
        DragDrop += Goruntu_DragDrop;
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        pnlSag.ResumeLayout(false);
        sekmeler.ResumeLayout(false);
        tabTahmin.ResumeLayout(false);
        tabTahmin.PerformLayout();
        grpSonuc.ResumeLayout(false);
        grpOlasiliklar.ResumeLayout(false);
        tabToplu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudTur).EndInit();
        tabEgitim.ResumeLayout(false);
        tabEgitim.PerformLayout();
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picGoruntu;
    private Panel pnlSag;
    private TabControl sekmeler;
    private TabPage tabTahmin;
    private Button btnGoruntuSec;
    private Label lblIpucu;
    private GroupBox grpSonuc;
    private Label lblTahmin;
    private Label lblGuven;
    private Label lblKararsiz;
    private GroupBox grpOlasiliklar;
    private TableLayoutPanel tblOlasiliklar;
    private TabPage tabToplu;
    private Button btnTopluSec;
    private Button btnTopluDurdur;
    private ProgressBar prgToplu;
    private Label lblTopluOzet;
    private ListView lstToplu;
    private Button btnCsvKaydet;
    private ColumnHeader colTopluDosya;
    private ColumnHeader colTopluGercek;
    private ColumnHeader colTopluTahmin;
    private ColumnHeader colTopluGuven;
    private ColumnHeader colTopluKararsiz;
    private TabPage tabEgitim;
    private Button btnVeriKlasoruSec;
    private TextBox txtVeriKlasoru;
    private ListView lstKlasorOzeti;
    private ColumnHeader colKategori;
    private ColumnHeader colGoruntuSayisi;
    private Label lblKlasorDurumu;
    private Label lblTur;
    private NumericUpDown nudTur;
    private Button btnEgit;
    private Button btnIptal;
    private ListBox lstIlerleme;
    private Label lblEgitimSonucu;
    private Button btnHazirModeleDon;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblModelDurumu;
}
