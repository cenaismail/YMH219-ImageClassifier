namespace ImageClassifier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlBaslik = new Panel();
            lblModelDurumu = new Label();
            lblAltBaslik = new Label();
            lblUygulamaAdi = new Label();
            pnlAraclar = new Panel();
            lblIpucu = new Label();
            btnEgit = new Button();
            pnlButonBosluk = new Panel();
            btnResimSec = new Button();
            tblIcerik = new TableLayoutPanel();
            pnlResimKart = new Panel();
            picResim = new PictureBox();
            lblDosyaAdi = new Label();
            pnlSag = new Panel();
            pnlSkorKart = new Panel();
            flpCubuklar = new FlowLayoutPanel();
            lblSkorBaslik = new Label();
            pnlKartBosluk = new Panel();
            pnlTahminKart = new Panel();
            lblGuven = new Label();
            lblTahmin = new Label();
            lblTahminBaslik = new Label();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblVeriBilgisi = new ToolStripStatusLabel();
            pnlBaslik.SuspendLayout();
            pnlAraclar.SuspendLayout();
            tblIcerik.SuspendLayout();
            pnlResimKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picResim).BeginInit();
            pnlSag.SuspendLayout();
            pnlSkorKart.SuspendLayout();
            pnlTahminKart.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // pnlBaslik
            //
            pnlBaslik.BackColor = Color.FromArgb(30, 42, 58);
            pnlBaslik.Controls.Add(lblAltBaslik);
            pnlBaslik.Controls.Add(lblUygulamaAdi);
            pnlBaslik.Controls.Add(lblModelDurumu);
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Padding = new Padding(18, 8, 18, 8);
            pnlBaslik.Size = new Size(1000, 64);
            pnlBaslik.TabIndex = 0;
            //
            // lblModelDurumu
            //
            lblModelDurumu.Dock = DockStyle.Right;
            lblModelDurumu.ForeColor = Color.FromArgb(127, 224, 168);
            lblModelDurumu.Location = new Point(582, 8);
            lblModelDurumu.Name = "lblModelDurumu";
            lblModelDurumu.Size = new Size(400, 48);
            lblModelDurumu.TabIndex = 2;
            lblModelDurumu.Text = "Model durumu kontrol ediliyor...";
            lblModelDurumu.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblAltBaslik
            //
            lblAltBaslik.Dock = DockStyle.Top;
            lblAltBaslik.Font = new Font("Segoe UI", 8.25F);
            lblAltBaslik.ForeColor = Color.FromArgb(169, 182, 200);
            lblAltBaslik.Location = new Point(18, 38);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(564, 18);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "ML.NET görüntü sınıflandırma";
            //
            // lblUygulamaAdi
            //
            lblUygulamaAdi.Dock = DockStyle.Top;
            lblUygulamaAdi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUygulamaAdi.ForeColor = Color.White;
            lblUygulamaAdi.Location = new Point(18, 8);
            lblUygulamaAdi.Name = "lblUygulamaAdi";
            lblUygulamaAdi.Size = new Size(564, 30);
            lblUygulamaAdi.TabIndex = 0;
            lblUygulamaAdi.Text = "Hayvan Tanıyıcı";
            //
            // pnlAraclar
            //
            pnlAraclar.BackColor = Color.White;
            pnlAraclar.Controls.Add(lblIpucu);
            pnlAraclar.Controls.Add(btnEgit);
            pnlAraclar.Controls.Add(pnlButonBosluk);
            pnlAraclar.Controls.Add(btnResimSec);
            pnlAraclar.Dock = DockStyle.Top;
            pnlAraclar.Location = new Point(0, 64);
            pnlAraclar.Name = "pnlAraclar";
            pnlAraclar.Padding = new Padding(18, 10, 18, 10);
            pnlAraclar.Size = new Size(1000, 56);
            pnlAraclar.TabIndex = 1;
            //
            // lblIpucu
            //
            lblIpucu.Dock = DockStyle.Fill;
            lblIpucu.ForeColor = Color.FromArgb(122, 131, 148);
            lblIpucu.Location = new Point(298, 10);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(684, 36);
            lblIpucu.TabIndex = 3;
            lblIpucu.Text = "Resmi pencereye sürükleyip de bırakabilirsin";
            lblIpucu.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnEgit
            //
            btnEgit.BackColor = Color.FromArgb(238, 241, 246);
            btnEgit.Cursor = Cursors.Hand;
            btnEgit.Dock = DockStyle.Left;
            btnEgit.FlatAppearance.BorderSize = 0;
            btnEgit.FlatStyle = FlatStyle.Flat;
            btnEgit.Location = new Point(168, 10);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(130, 36);
            btnEgit.TabIndex = 2;
            btnEgit.Text = "Modeli eğit";
            btnEgit.UseVisualStyleBackColor = false;
            //
            // pnlButonBosluk
            //
            pnlButonBosluk.Dock = DockStyle.Left;
            pnlButonBosluk.Location = new Point(158, 10);
            pnlButonBosluk.Name = "pnlButonBosluk";
            pnlButonBosluk.Size = new Size(10, 36);
            pnlButonBosluk.TabIndex = 1;
            //
            // btnResimSec
            //
            btnResimSec.BackColor = Color.FromArgb(47, 128, 237);
            btnResimSec.Cursor = Cursors.Hand;
            btnResimSec.Dock = DockStyle.Left;
            btnResimSec.FlatAppearance.BorderSize = 0;
            btnResimSec.FlatStyle = FlatStyle.Flat;
            btnResimSec.ForeColor = Color.White;
            btnResimSec.Location = new Point(18, 10);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(140, 36);
            btnResimSec.TabIndex = 0;
            btnResimSec.Text = "Resim seç";
            btnResimSec.UseVisualStyleBackColor = false;
            //
            // tblIcerik
            //
            tblIcerik.ColumnCount = 2;
            tblIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblIcerik.Controls.Add(pnlResimKart, 0, 0);
            tblIcerik.Controls.Add(pnlSag, 1, 0);
            tblIcerik.Dock = DockStyle.Fill;
            tblIcerik.Location = new Point(0, 120);
            tblIcerik.Name = "tblIcerik";
            tblIcerik.Padding = new Padding(12);
            tblIcerik.RowCount = 1;
            tblIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblIcerik.Size = new Size(1000, 476);
            tblIcerik.TabIndex = 2;
            //
            // pnlResimKart
            //
            pnlResimKart.BackColor = Color.White;
            pnlResimKart.BorderStyle = BorderStyle.FixedSingle;
            pnlResimKart.Controls.Add(picResim);
            pnlResimKart.Controls.Add(lblDosyaAdi);
            pnlResimKart.Dock = DockStyle.Fill;
            pnlResimKart.Location = new Point(18, 18);
            pnlResimKart.Margin = new Padding(6);
            pnlResimKart.Name = "pnlResimKart";
            pnlResimKart.Padding = new Padding(10);
            pnlResimKart.Size = new Size(523, 440);
            pnlResimKart.TabIndex = 0;
            //
            // picResim
            //
            picResim.BackColor = Color.FromArgb(244, 246, 250);
            picResim.Cursor = Cursors.Hand;
            picResim.Dock = DockStyle.Fill;
            picResim.Location = new Point(10, 10);
            picResim.Name = "picResim";
            picResim.Size = new Size(501, 394);
            picResim.SizeMode = PictureBoxSizeMode.Zoom;
            picResim.TabIndex = 0;
            picResim.TabStop = false;
            //
            // lblDosyaAdi
            //
            lblDosyaAdi.Dock = DockStyle.Bottom;
            lblDosyaAdi.Font = new Font("Segoe UI", 8.25F);
            lblDosyaAdi.ForeColor = Color.FromArgb(122, 131, 148);
            lblDosyaAdi.Location = new Point(10, 404);
            lblDosyaAdi.Name = "lblDosyaAdi";
            lblDosyaAdi.Size = new Size(501, 24);
            lblDosyaAdi.TabIndex = 1;
            lblDosyaAdi.Text = "Henüz resim seçilmedi";
            lblDosyaAdi.TextAlign = ContentAlignment.BottomLeft;
            //
            // pnlSag
            //
            pnlSag.Controls.Add(pnlSkorKart);
            pnlSag.Controls.Add(pnlKartBosluk);
            pnlSag.Controls.Add(pnlTahminKart);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(553, 18);
            pnlSag.Margin = new Padding(6);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(429, 440);
            pnlSag.TabIndex = 1;
            //
            // pnlSkorKart
            //
            pnlSkorKart.BackColor = Color.White;
            pnlSkorKart.BorderStyle = BorderStyle.FixedSingle;
            pnlSkorKart.Controls.Add(flpCubuklar);
            pnlSkorKart.Controls.Add(lblSkorBaslik);
            pnlSkorKart.Dock = DockStyle.Fill;
            pnlSkorKart.Location = new Point(0, 142);
            pnlSkorKart.Name = "pnlSkorKart";
            pnlSkorKart.Padding = new Padding(16, 12, 16, 12);
            pnlSkorKart.Size = new Size(429, 298);
            pnlSkorKart.TabIndex = 2;
            //
            // flpCubuklar
            //
            flpCubuklar.AutoScroll = true;
            flpCubuklar.Dock = DockStyle.Fill;
            flpCubuklar.FlowDirection = FlowDirection.TopDown;
            flpCubuklar.Location = new Point(16, 40);
            flpCubuklar.Name = "flpCubuklar";
            flpCubuklar.Size = new Size(395, 244);
            flpCubuklar.TabIndex = 1;
            flpCubuklar.WrapContents = false;
            //
            // lblSkorBaslik
            //
            lblSkorBaslik.Dock = DockStyle.Top;
            lblSkorBaslik.ForeColor = Color.FromArgb(122, 131, 148);
            lblSkorBaslik.Location = new Point(16, 12);
            lblSkorBaslik.Name = "lblSkorBaslik";
            lblSkorBaslik.Size = new Size(395, 28);
            lblSkorBaslik.TabIndex = 0;
            lblSkorBaslik.Text = "Tüm kategorilerin olasılıkları";
            //
            // pnlKartBosluk
            //
            pnlKartBosluk.Dock = DockStyle.Top;
            pnlKartBosluk.Location = new Point(0, 130);
            pnlKartBosluk.Name = "pnlKartBosluk";
            pnlKartBosluk.Size = new Size(429, 12);
            pnlKartBosluk.TabIndex = 1;
            //
            // pnlTahminKart
            //
            pnlTahminKart.BackColor = Color.White;
            pnlTahminKart.BorderStyle = BorderStyle.FixedSingle;
            pnlTahminKart.Controls.Add(lblGuven);
            pnlTahminKart.Controls.Add(lblTahmin);
            pnlTahminKart.Controls.Add(lblTahminBaslik);
            pnlTahminKart.Dock = DockStyle.Top;
            pnlTahminKart.Location = new Point(0, 0);
            pnlTahminKart.Name = "pnlTahminKart";
            pnlTahminKart.Padding = new Padding(16, 12, 16, 12);
            pnlTahminKart.Size = new Size(429, 130);
            pnlTahminKart.TabIndex = 0;
            //
            // lblGuven
            //
            lblGuven.Dock = DockStyle.Top;
            lblGuven.Font = new Font("Segoe UI", 10.5F);
            lblGuven.Location = new Point(16, 86);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(395, 26);
            lblGuven.TabIndex = 2;
            lblGuven.Text = "Güven: -";
            //
            // lblTahmin
            //
            lblTahmin.Dock = DockStyle.Top;
            lblTahmin.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTahmin.ForeColor = Color.FromArgb(31, 36, 48);
            lblTahmin.Location = new Point(16, 36);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(395, 50);
            lblTahmin.TabIndex = 1;
            lblTahmin.Text = "-";
            //
            // lblTahminBaslik
            //
            lblTahminBaslik.Dock = DockStyle.Top;
            lblTahminBaslik.ForeColor = Color.FromArgb(122, 131, 148);
            lblTahminBaslik.Location = new Point(16, 12);
            lblTahminBaslik.Name = "lblTahminBaslik";
            lblTahminBaslik.Size = new Size(395, 24);
            lblTahminBaslik.TabIndex = 0;
            lblTahminBaslik.Text = "Tahmin edilen kategori";
            //
            // statusStrip1
            //
            statusStrip1.BackColor = Color.White;
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, lblVeriBilgisi });
            statusStrip1.Location = new Point(0, 596);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1000, 24);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 3;
            //
            // lblDurum
            //
            lblDurum.ForeColor = Color.FromArgb(122, 131, 148);
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblVeriBilgisi
            //
            lblVeriBilgisi.ForeColor = Color.FromArgb(122, 131, 148);
            lblVeriBilgisi.Name = "lblVeriBilgisi";
            lblVeriBilgisi.Text = "";
            //
            // Form1
            //
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1000, 620);
            Controls.Add(tblIcerik);
            Controls.Add(statusStrip1);
            Controls.Add(pnlAraclar);
            Controls.Add(pnlBaslik);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(820, 520);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hayvan Tanıyıcı - ML.NET";
            pnlBaslik.ResumeLayout(false);
            pnlAraclar.ResumeLayout(false);
            tblIcerik.ResumeLayout(false);
            pnlResimKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picResim).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSkorKart.ResumeLayout(false);
            pnlTahminKart.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblModelDurumu;
        private Label lblAltBaslik;
        private Label lblUygulamaAdi;
        private Panel pnlAraclar;
        private Label lblIpucu;
        private Button btnEgit;
        private Panel pnlButonBosluk;
        private Button btnResimSec;
        private TableLayoutPanel tblIcerik;
        private Panel pnlResimKart;
        private PictureBox picResim;
        private Label lblDosyaAdi;
        private Panel pnlSag;
        private Panel pnlSkorKart;
        private FlowLayoutPanel flpCubuklar;
        private Label lblSkorBaslik;
        private Panel pnlKartBosluk;
        private Panel pnlTahminKart;
        private Label lblGuven;
        private Label lblTahmin;
        private Label lblTahminBaslik;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblVeriBilgisi;
    }
}
