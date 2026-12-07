using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace KresleniObrazcu.Tridy
{
    public class Elipsa : Obrazec
    {
        public Elipsa(double x, double y, double tloustkaCary, Brush vypln)
            : base(x, y, tloustkaCary, vypln)
        {
        }

        public override void Vykresli(Canvas platno)
        {
            Ellipse elipsa = new Ellipse();

            elipsa.Width = Sirka;
            elipsa.Height = Vyska;

            elipsa.Stroke = Brushes.Black;
            elipsa.StrokeThickness = TloustkaCary;
            elipsa.Fill = Vypln;

            Canvas.SetLeft(elipsa, X);
            Canvas.SetTop(elipsa, Y);

            platno.Children.Add(elipsa);
        }

        public override double VypocitejObsah()
        {
            return Math.PI * (Sirka / 2) * (Vyska / 2);
        }
    }
}
