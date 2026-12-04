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
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblModelDurumu = new ToolStripStatusLabel();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        pnlSag.SuspendLayout();
        sekmeler.SuspendLayout();
        tabTahmin.SuspendLayout();
        grpSonuc.SuspendLayout();
        grpOlasiliklar.SuspendLayout();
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
        pnlSag.Size = new Size(390, 678);
        pnlSag.TabIndex = 1;
        //
        // sekmeler
        //
        sekmeler.Controls.Add(tabTahmin);
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.Location = new Point(6, 6);
        sekmeler.Name = "sekmeler";
        sekmeler.SelectedIndex = 0;
        sekmeler.Size = new Size(378, 666);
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
        tabTahmin.Size = new Size(370, 638);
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
        btnGoruntuSec.Size = new Size(344, 40);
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
        grpSonuc.Size = new Size(344, 136);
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
        lblTahmin.Size = new Size(324, 46);
        lblTahmin.TabIndex = 0;
        lblTahmin.Text = "—";
        //
        // lblGuven
        //
        lblGuven.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblGuven.Font = new Font("Segoe UI", 11F);
        lblGuven.Location = new Point(12, 70);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(322, 24);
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
        lblKararsiz.Size = new Size(322, 32);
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
        grpOlasiliklar.Size = new Size(344, 398);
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
        tblOlasiliklar.Size = new Size(328, 366);
        tblOlasiliklar.TabIndex = 0;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, lblModelDurumu });
        durumCubugu.Location = new Point(0, 678);
        durumCubugu.Name = "durumCubugu";
        durumCubugu.Size = new Size(1100, 22);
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
        ClientSize = new Size(1100, 700);
        Controls.Add(picGoruntu);
        Controls.Add(pnlSag);
        Controls.Add(durumCubugu);
        MinimumSize = new Size(900, 600);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Görüntü Sınıflandırıcı (ML.NET)";
        Shown += AnaForm_Shown;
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
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblModelDurumu;
}
