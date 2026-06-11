using System;
using System.Text.RegularExpressions;
using System.Windows;

namespace QuadraticEquationSolver
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string equation = EquationTextBox.Text;
                Match match = Regex.Match(equation, @"(?<a>-?\d*\.?\d*)x\^2(?:\s*\+\s*(?<b>-?\d*\.?\d*)x)?(?:\s*\+\s*(?<c>-?\d*\.?\d*))?");

                if (!match.Success)
                {
                    ResultTextBlock.Text = "Ошибка: Неверный формат уравнения.  Формат: ax^2 + bx + c";
                    return;
                }

                double a = ParseCoefficient(match.Groups["a"].Value, 1); 
                double b = ParseCoefficient(match.Groups["b"].Value, 0); 
                double c = ParseCoefficient(match.Groups["c"].Value, 0); 

                if (Math.Abs(a) < 1e-9) 
                {
                    ResultTextBlock.Text = "Ошибка: Коэффициент 'a' не может быть равен нулю.";
                    return;
                }

                // Вычисляем дискриминант
                double discriminant = b * b - 4 * a * c;

                if (discriminant > 0)
                {
                    double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                    ResultTextBlock.Text = $"x1 = {x1:F2}, x2 = {x2:F2}";
                }
                else if (discriminant == 0)
                {
                    double x = -b / (2 * a);
                    ResultTextBlock.Text = $"x = {x:F2}";
                }
                else
                {
                    double realPart = -b / (2 * a);
                    double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                    ResultTextBlock.Text = $"x1 = {realPart:F2} + {imaginaryPart:F2}i, x2 = {realPart:F2} - {imaginaryPart:F2}i";
                }
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: Неверный числовой формат.";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }


        private double ParseCoefficient(string coefficientString, double defaultValue)
        {
            if (string.IsNullOrEmpty(coefficientString))
            {
                return defaultValue;
            }

            if (coefficientString == "-") 
            {
                return -1;
            }
            if (coefficientString == "+") 
            {
                return 1;
            }

            if (coefficientString.StartsWith("-"))
            {
                return -double.Parse(coefficientString.Remove(0, 1));
            }
            else if (coefficientString.StartsWith("+"))
            {
                return double.Parse(coefficientString.Remove(0, 1));
            }

            return double.Parse(coefficientString);
        }


    }
}
