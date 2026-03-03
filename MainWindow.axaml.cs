using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace AvaloniaApplication4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BtnSquare.Click += BtnSquare_Click;
            BtnRectangle.Click += BtnRectangle_Click;
            BtnCircle.Click += BtnCircle_Click;
            BtnTriangle.Click += BtnTriangle_Click;
            BtnParallelogram.Click += BtnParallelogram_Click;
            BtnRhombus.Click += BtnRhombus_Click;
        }

        

        private void BtnSquare_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double side))
            {
                double area = side * side;
                ResultText.Text = $"Результат: площадь квадрата = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnRectangle_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double side))
            {
                double area = side *  (side / 2);
                ResultText.Text = $"Результат: площадь прямоугольника = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnCircle_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double side))
            {
                double area = Math.PI * Math.Pow(side, 2);
                ResultText.Text = $"Результат: площадь круга = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnTriangle_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double side))
            {
                double area = 0.5 * side * (side / 2);
                ResultText.Text = $"Результат: площадь треугольника = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnParallelogram_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double side))
            {

                double area = side * (side * 0.4);
                ResultText.Text = $"Результат: площадь параллелограмма = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnRhombus_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double diagonal))
            {
                double area = diagonal * (diagonal / 2);
                ResultText.Text = $"Результат: площадь ромба = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }
        private void BtnTeplo_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(InputValue.Text, out double udel))
            {
                double area = udel *  (udel * 0.75);
                ResultText.Text = $"Результат: Выделяемая энергия = {area:F2}";
            }
            else
            {
                ResultText.Text = $"Результат: Ошибка ввода значения";
            }
        }


    }
}