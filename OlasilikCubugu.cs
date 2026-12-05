using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier
{
    // Bir kategorinin adını, yüzdesini ve renkli çubuğunu çizen özel kontrol.
    // Control sınıfından kalıtım alır ve OnPaint metodunu override ederek kendini çizer.
    public class OlasilikCubugu : Control
    {
        private string _etiket = "";
        private float _olasilik;
        private Color _renk = Tema.Vurgu;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Etiket
        {
            get => _etiket;
            set { _etiket = value; Invalidate(); }   // Invalidate: kontrolü yeniden çiz
        }

        // 0 ile 1 arasında
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Olasilik
        {
            get => _olasilik;
            set { _olasilik = Math.Clamp(value, 0f, 1f); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Renk
        {
            get => _renk;
            set { _renk = value; Invalidate(); }
        }

        public OlasilikCubugu()
        {
            DoubleBuffered = true;          // titremeden çizim
            Height = 46;
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.Kart;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Üst satır: kategori adı (solda) ve yüzde (sağda)
            string yuzde = $"%{Olasilik * 100:0.0}";
            using (var yaziFircasi = new SolidBrush(Color.FromArgb(31, 36, 48)))
            using (var solukFirca = new SolidBrush(Tema.SolukYazi))
            {
                g.DrawString(Etiket, Font, yaziFircasi, 0, 2);
                SizeF boyut = g.MeasureString(yuzde, Font);
                g.DrawString(yuzde, Font, solukFirca, Width - boyut.Width, 2);
            }

            // Alt satır: gri arka çubuk ve üstünde renkli dolu kısım
            var arka = new RectangleF(0, 26, Width - 1, 10);
            using (var arkaFirca = new SolidBrush(Color.FromArgb(232, 235, 241)))
                YuvarlakDoldur(g, arkaFirca, arka);

            float doluGenislik = arka.Width * Olasilik;
            if (doluGenislik >= 2)
            {
                var dolu = new RectangleF(0, 26, doluGenislik, 10);
                using (var renkFirca = new SolidBrush(Renk))
                    YuvarlakDoldur(g, renkFirca, dolu);
            }
        }

        // Köşeleri yuvarlatılmış dikdörtgen çizer
        private static void YuvarlakDoldur(Graphics g, Brush firca, RectangleF r)
        {
            float cap = Math.Min(r.Height, r.Width);
            using (var yol = new GraphicsPath())
            {
                yol.AddArc(r.X, r.Y, cap, cap, 90, 180);
                yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 180);
                yol.CloseFigure();
                g.FillPath(firca, yol);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }
    }
}
