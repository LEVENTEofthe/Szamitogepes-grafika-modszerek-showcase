using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Cryptography.X509Certificates;

namespace Vetites_3D
{
    public partial class Form3D : Form
    {
        List<Pont> pontok = new List<Pont>();
        List<(Pont, Pont)> pontOsszekotesLista = new List<(Pont, Pont)>();
        Pont kijeloltPont1;
        Pont kijeloltPont2;

        float kameraMozgasLepeskoz = 10;
        float kameraForgasLepeskoz = 20; //Fokban
        float kameraForgasLepeskozRadiens => (float)(kameraForgasLepeskoz * (Math.PI / 180.0));

        Pont origo = new Pont(0, 0, 0);
        Pont Xaxis = new Pont(25, 0, 0);
        Pont Yaxis = new Pont(0, 25, 0);
        Pont Zaxis = new Pont(0, 0, 25);

        public Form3D()
        {
            InitializeComponent();

            kepernyo.Size = new Size(700, 700);
            kepernyo.Paint += KepernyoRajzolas;
            KeyPreview = true;
        }

        private void KepernyoRajzolas(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            foreach (Pont p in pontok)
            {
                if (TudVetiteni(p, out float kepernyoX, out float kepernyoY))
                {
                    PontGrafika(g, (int)kepernyoX, (int)kepernyoY, Pens.Blue);
                }
            }

            //Koordináta tengely
            osszekotes(origo, Xaxis, Pens.Red);
            osszekotes(origo, Yaxis, Pens.Blue);
            osszekotes(origo, Zaxis, Pens.Green);

            void osszekotes(Pont kezdopont, Pont vegpont, Pen pen)
            {
                if (!TudVetiteni(kezdopont, out float x1, out float y1))
                    return;

                if (!TudVetiteni(vegpont, out float x2, out float y2))
                    return;

                VonalRajzolas(g, (int)x1, (int)y1, (int)x2, (int)y2, pen);
            }

            //Pontok kijelölése, összekötése
            if (kijeloltPont1 != null)
            {
                if (TudVetiteni(kijeloltPont1, out float kepernyoX, out float kepernyoY))
                {
                    PontGrafika(g, (int)kepernyoX, (int)kepernyoY, Pens.Crimson);
                }

                PontKoordinataLabel.Text = $"{kijeloltPont1.X}, {kijeloltPont1.Y}, {kijeloltPont1.Z}";
            }

            if (kijeloltPont2 != null)
            {
                if (TudVetiteni(kijeloltPont2, out float kepernyoX, out float kepernyoY))
                {
                    PontGrafika(g, (int)kepernyoX, (int)kepernyoY, Pens.Crimson);
                }
            }

            foreach (var (pont1, pont2) in pontOsszekotesLista)
            {
                if (!TudVetiteni(pont1, out float x1, out float y1))
                    continue;

                if (!TudVetiteni(pont2, out float x2, out float y2))
                    continue;

                VonalRajzolas(g, (int)x1, (int)y1, (int)x2, (int)y2, Pens.Gray);
            }
        }

        public bool TudVetiteni(Pont pont, out float kepernyoX, out float kepernyoY)
        {
            Pont megfigyeltP = Kamera.KameraNezopont(pont);

            if (megfigyeltP.Z <= 0)
            {
                kepernyoX = 0;
                kepernyoY = 0;
                return false;
            }

            float x = megfigyeltP.X / megfigyeltP.Z;
            float y = megfigyeltP.Y / megfigyeltP.Z;

            kepernyoX = kepernyo.Width / 2 + x * 100;
            kepernyoY = kepernyo.Height / 2 - y * 100;
            return true;
        }

        #region grafika
        private void Pixel(Graphics graphics, int x, int y, Pen pen)
        {
            graphics.DrawRectangle(pen, x, y, 1, 1);
        }

        private void PontGrafika(Graphics g, int xKoordinata, int yKoordinata, Pen pen)
        {
            int x = 0;
            int y = 5;
            int d = 1 - 5;

            while (x < y)
            {
                if (d < 0)
                {
                    d += 2 * x + 3;
                }
                else
                {
                    d += 2 * (x - y) + 5;
                    y--;
                }
                x++;
                korTukrozes(g, xKoordinata, yKoordinata, x, y);
            }

            void korTukrozes(Graphics g, int centerX, int centerY, int x, int y)
            {
                Pixel(g, xKoordinata + x, yKoordinata + y, pen);
                Pixel(g, xKoordinata - x, yKoordinata + y, pen);
                Pixel(g, xKoordinata + x, yKoordinata - y, pen);
                Pixel(g, xKoordinata - x, yKoordinata - y, pen);
                Pixel(g, xKoordinata + y, yKoordinata + x, pen);
                Pixel(g, xKoordinata - y, yKoordinata + x, pen);
                Pixel(g, xKoordinata + y, yKoordinata - x, pen);
                Pixel(g, xKoordinata - y, yKoordinata - x, pen);
            }
        }

        private void VonalRajzolas(Graphics g, int kezdopontX, int kezdopontY, int vegpontX, int vegpontY, Pen pen)
        {
            int dx = Math.Abs(vegpontX - kezdopontX);       //A pontok közti vízszintes távolság
            int dy = Math.Abs(vegpontY - kezdopontY);       //A pontok közti függõleges távolság
            int sx = kezdopontX < vegpontX ? 1 : -1;        //Ha a kezdõpont értéke a kissebb, akkor 1 lesz az érték, egyébbként -1. Ez határozza meg hogy vízszintesen melyik irányba halad a vonal
            int sy = kezdopontY < vegpontY ? 1 : -1;        //Ez pedig hogy függõlegesen melyik irányba halad
            int er = dx - dy;                               //Ha az érték kissebb mint nulla akkor az Y tengelyen lépünk, egyébbként az X tengelyen
            while (true)
            {
                Pixel(g, kezdopontX, kezdopontY, pen);

                if (kezdopontX == vegpontX && kezdopontY == vegpontY) break;

                int er2 = 2 * er;
                if (er2 > -dy)
                {
                    er -= dy;
                    kezdopontX += sx;
                }
                if (er2 < dx)
                {
                    er += dx;
                    kezdopontY += sy;
                }
            }
        }
        #endregion

        #region gomb interakciók
        private void pontfelvetel_Click(object sender, EventArgs e)
        {
            pontok.Add(new Pont((float)NewPontX.Value, (float)NewPontY.Value, (float)NewPontZ.Value));
            kepernyo.Invalidate();
        }

        private void kepernyo_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (Pont pont in pontok)
            {
                if (!TudVetiteni(pont, out float centerX, out float centerY))
                    continue;

                if (e.X >= centerX - 10 && e.X <= centerX + 10 &&
                    e.Y >= centerY - 10 && e.Y <= centerY + 10)
                {
                    if (kijeloltPont1 == null)
                    {
                        kijeloltPont1 = pont;
                    }
                    else if (kijeloltPont2 == null)
                    {
                        kijeloltPont2 = pont;
                    }
                    else
                    {
                        kijeloltPont2 = kijeloltPont1;
                        kijeloltPont1 = pont;
                    }

                    kepernyo.Invalidate();
                    break;
                }
            }
        }

        private void kijeloltOsszekotes_Click(object sender, EventArgs e)
        {
            if (kijeloltPont1 != null && kijeloltPont2 != null)
            {
                pontOsszekotesLista.Add((kijeloltPont1, kijeloltPont2));
                kepernyo.Invalidate();
            }
        }

        private void kameraAlaphelyzetbeBtn_Click(object sender, EventArgs e)
        {
            Kamera.X = 0;
            Kamera.Y = 0;
            Kamera.Z = -70;
            Kamera.DolesSzog = 0;
            Kamera.ForgasSzog = 0;
            kepernyo.Invalidate();
        }
        #endregion

        #region kamera mozgás
        //UI gombnyomásra
        private void eloreBtn_Click(object sender, EventArgs e)
        {
            Kamera.Z += kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void hatraBtn_Click(object sender, EventArgs e)
        {
            Kamera.Z -= kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void balraBtn_Click(object sender, EventArgs e)
        {
            Kamera.X -= kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void jobbraBtn_Click(object sender, EventArgs e)
        {
            Kamera.X += kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void felBtn_Click(object sender, EventArgs e)
        {
            Kamera.Y += kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void leBtn_Click(object sender, EventArgs e)
        {
            Kamera.Y -= kameraMozgasLepeskoz;
            kepernyo.Invalidate();
        }

        private void doltesEloreBtn_Click(object sender, EventArgs e)
        {
            Kamera.DolesSzog += kameraForgasLepeskozRadiens;
            kepernyo.Invalidate();
        }

        private void doltesHatraBtn_Click(object sender, EventArgs e)
        {
            Kamera.DolesSzog -= kameraForgasLepeskozRadiens;
            kepernyo.Invalidate();
        }

        private void forogBalraBtn_Click(object sender, EventArgs e)
        {
            Kamera.ForgasSzog -= kameraForgasLepeskozRadiens;
            kepernyo.Invalidate();
        }

        private void forogJobbraBtn_Click(object sender, EventArgs e)
        {
            Kamera.ForgasSzog += kameraForgasLepeskozRadiens;
            kepernyo.Invalidate();
        }

        //Billentyûzet gombnyomásra
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                    Kamera.ForgasSzog -= kameraForgasLepeskozRadiens;
                    break;

                case Keys.Right:
                    Kamera.ForgasSzog += kameraForgasLepeskozRadiens;
                    break;

                case Keys.Up:
                    Kamera.DolesSzog += kameraForgasLepeskozRadiens;
                    break;

                case Keys.Down:
                    Kamera.DolesSzog -= kameraForgasLepeskozRadiens;
                    break;

                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            kepernyo.Invalidate();
            return true;
        }

        private void Form3D_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.NumPad8:
                    Kamera.MozgasHelyi(0, 0, kameraMozgasLepeskoz);
                    break;
                case Keys.NumPad2:
                    Kamera.MozgasHelyi(0, 0, -kameraMozgasLepeskoz);
                    break;
                case Keys.NumPad4:
                    Kamera.MozgasHelyi(-kameraMozgasLepeskoz, 0, 0);
                    break;
                case Keys.NumPad6:
                    Kamera.MozgasHelyi(kameraMozgasLepeskoz, 0, 0);
                    break;
                case Keys.Add:
                    Kamera.MozgasHelyi(0, kameraMozgasLepeskoz, 0);
                    break;
                case Keys.Subtract:
                    Kamera.MozgasHelyi(0, -kameraMozgasLepeskoz, 0);
                    break;
                case Keys.PageUp:
                    Kamera.MozgasHelyi(0, kameraMozgasLepeskoz, 0);
                    break;
                case Keys.PageDown:
                    Kamera.MozgasHelyi(0, -kameraMozgasLepeskoz, 0);
                    break;

            }
            kepernyo.Invalidate();
        }
        #endregion

        #region elõre betáplált alakzatok
        private void teglatestGomb_Click(object sender, EventArgs e)
        {
            pontok.Clear();
            pontOsszekotesLista.Clear();
            kijeloltPont1 = null;
            kijeloltPont2 = null;

            pontok.Add(new Pont(-50, -25, 0));
            pontok.Add(new Pont(-50, 75, 0));
            pontok.Add(new Pont(50, -25, 0));
            pontok.Add(new Pont(50, 75, 0));
            pontok.Add(new Pont(-50, -25, 100));
            pontok.Add(new Pont(-50, 75, 100));
            pontok.Add(new Pont(50, -25, 100));
            pontok.Add(new Pont(50, 75, 100));

            pontOsszekotesLista.Add((pontok[0], pontok[1]));
            pontOsszekotesLista.Add((pontok[0], pontok[2]));
            pontOsszekotesLista.Add((pontok[1], pontok[3]));
            pontOsszekotesLista.Add((pontok[2], pontok[3]));
            pontOsszekotesLista.Add((pontok[4], pontok[5]));
            pontOsszekotesLista.Add((pontok[4], pontok[6]));
            pontOsszekotesLista.Add((pontok[5], pontok[7]));
            pontOsszekotesLista.Add((pontok[6], pontok[7]));
            pontOsszekotesLista.Add((pontok[0], pontok[4]));
            pontOsszekotesLista.Add((pontok[1], pontok[5]));
            pontOsszekotesLista.Add((pontok[2], pontok[6]));
            pontOsszekotesLista.Add((pontok[3], pontok[7]));

            kepernyo.Invalidate();
        }

        private void tetrahedronGomb_Click(object sender, EventArgs e)
        {
            pontok.Clear();
            pontOsszekotesLista.Clear();
            kijeloltPont1 = null;
            kijeloltPont2 = null;

            pontok.Add(new Pont(0, 100, 0));
            pontok.Add(new Pont(0, -100, 25));
            pontok.Add(new Pont(100, -100, -25));
            pontok.Add(new Pont(-100, -100, -25));

            pontOsszekotesLista.Add((pontok[0], pontok[1]));
            pontOsszekotesLista.Add((pontok[0], pontok[2]));
            pontOsszekotesLista.Add((pontok[0], pontok[3]));
            pontOsszekotesLista.Add((pontok[1], pontok[2]));
            pontOsszekotesLista.Add((pontok[2], pontok[3]));
            pontOsszekotesLista.Add((pontok[3], pontok[1]));

            kepernyo.Invalidate();
        }

        private void piramisGomb_Click(object sender, EventArgs e)
        {
            pontok.Clear();
            pontOsszekotesLista.Clear();
            kijeloltPont1 = null;
            kijeloltPont2 = null;

            pontok.Add(new Pont(-200, -200, 100));
            pontok.Add(new Pont(200, -200, 100));
            pontok.Add(new Pont(-200, -200, 0));
            pontok.Add(new Pont(200, -200, 0));
            pontok.Add(new Pont(0, 100, 50));

            pontOsszekotesLista.Add((pontok[0], pontok[1]));
            pontOsszekotesLista.Add((pontok[0], pontok[2]));
            pontOsszekotesLista.Add((pontok[1], pontok[3]));
            pontOsszekotesLista.Add((pontok[2], pontok[3]));
            pontOsszekotesLista.Add((pontok[4], pontok[0]));
            pontOsszekotesLista.Add((pontok[4], pontok[1]));
            pontOsszekotesLista.Add((pontok[4], pontok[2]));
            pontOsszekotesLista.Add((pontok[4], pontok[3]));

            kepernyo.Invalidate();
        }
        #endregion

        #region UI
        private void NewPontX_Enter(object sender, EventArgs e)
        {
            NumericUpDown numUpDown = sender as NumericUpDown;

            if (numUpDown != null)
            {
                BeginInvoke(new Action(() =>
                {
                    numUpDown.Select(0, numUpDown.Text.Length);
                }));
            }
        }

        private void NewPontY_Enter(object sender, EventArgs e)
        {
            NumericUpDown numUpDown = sender as NumericUpDown;

            if (numUpDown != null)
            {
                BeginInvoke(new Action(() =>
                {
                    numUpDown.Select(0, numUpDown.Text.Length);
                }));
            }
        }

        private void NewPontZ_Enter(object sender, EventArgs e)
        {
            NumericUpDown numUpDown = sender as NumericUpDown;

            if (numUpDown != null)
            {
                BeginInvoke(new Action(() =>
                {
                    numUpDown.Select(0, numUpDown.Text.Length);
                }));
            }
        }
        #endregion
    }
}
