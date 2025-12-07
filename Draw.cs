using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace WindowsForms_ArchSpiral
{
    class Draw
    {
        double[] x = new double[2000];
        double[] y = new double[2000];

        // допоміжний пошук max/min
        private void GetMinMax(int n, double[] arr, out double min, out double max)
        {
            min = arr[0];
            max = arr[0];
            for (int i = 1; i < n; i++)
            {
                if (arr[i] < min) min = arr[i];
                if (arr[i] > max) max = arr[i];
            }
        }

        // ГОЛОВНИЙ МЕТОД ПОБУДОВИ
        public void Build(double a1, double b1, int ne, int ngr, PictureBox pb)
        {
            Graphics g = pb.CreateGraphics();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // ---------- 1. Табулювання спіралі ----------
            double h = (b1 - a1) / (ne - 1);
            for (int i = 0; i < ne; i++)
            {
                double phi = a1 + i * h;  // кут
                double r = phi;           // r(φ) = φ, Архімедова спіраль (a = 1)

                x[i] = r * Math.Cos(phi);
                y[i] = r * Math.Sin(phi);
            }

            // ---------- 2. Масштабування ----------
            GetMinMax(ne, x, out double minx, out double maxx);
            GetMinMax(ne, y, out double miny, out double maxy);

            // невеликий запас
            double dx = (maxx - minx) * 0.05;
            double dy = (maxy - miny) * 0.05;
            minx -= dx; maxx += dx;
            miny -= dy; maxy += dy;

            int L = 20; // відступ
            double kx = (pb.Width - 2 * L) / (maxx - minx);
            double ky = (pb.Height - 2 * L) / (miny - maxy); // мінус бо вісь Y вниз

            double zx = (pb.Width * minx - L * (minx + maxx)) / (minx - maxx);
            double zy = (pb.Height * maxy - L * (miny + maxy)) / (maxy - miny);

            // координати центру (0,0) в пікселях
            int cx = (int)Math.Round(kx * 0 + zx);
            int cy = (int)Math.Round(ky * 0 + zy);

            // ---------- 3. Сітка ----------
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            {
                gridPen.DashStyle = DashStyle.Dot;

                int krokx = (pb.Width - 2 * L) / 10;
                int kroky = (pb.Height - 2 * L) / 10;

                for (int i = 0; i <= 10; i++)
                {
                    // горизонтальні
                    g.DrawLine(gridPen,
                        L,
                        cy - i * kroky,
                        pb.Width - L,
                        cy - i * kroky);

                    g.DrawLine(gridPen,
                        L,
                        cy + i * kroky,
                        pb.Width - L,
                        cy + i * kroky);

                    // вертикальні
                    g.DrawLine(gridPen,
                        cx + i * krokx,
                        L,
                        cx + i * krokx,
                        pb.Height - L);

                    g.DrawLine(gridPen,
                        cx - i * krokx,
                        L,
                        cx - i * krokx,
                        pb.Height - L);
                }
            }

            // ---------- 4. Осі ----------
            using (Pen axisPen = new Pen(Color.SteelBlue, 2))
            {
                // Ox
                g.DrawLine(axisPen, L, cy, pb.Width - L, cy);
                // Oy
                g.DrawLine(axisPen, cx, L, cx, pb.Height - L);
            }

            // ---------- 5. Підписи осей (простенько) ----------
            using (Font f = new Font("Segoe UI", 8))
            using (Brush br = Brushes.Black)
            {
                g.DrawString("x", f, br, pb.Width - L - 15, cy - 15);
                g.DrawString("y", f, br, cx + 5, L + 5);
                g.DrawString("0", f, br, cx + 3, cy + 3);
            }

            // ---------- 6. Малювання спіралі ----------
            using (Pen spiralPen = new Pen(Color.Red, 2))
            {
                for (int i = 1; i < ne; i++)
                {
                    Thread.Sleep(2);         // легка анімація
                    int x1 = (int)Math.Round(kx * x[i - 1] + zx);
                    int y1 = (int)Math.Round(ky * y[i - 1] + zy);
                    int x2 = (int)Math.Round(kx * x[i] + zx);
                    int y2 = (int)Math.Round(ky * y[i] + zy);

                    g.DrawLine(spiralPen, x1, y1, x2, y2);
                }
            }
        }
    }
}
