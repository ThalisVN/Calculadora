using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Data;

namespace Calculadora
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnButtonClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                Display.Text += btn.Content?.ToString();
            }
        }

        private void OnClearClick(object? sender, RoutedEventArgs e)
        {
            Display.Text = "";
        }

        
        private void OnEqualClick(object? sender, RoutedEventArgs e)
        {
            try
            {
                // Troca símbolos visuais pelos operadores do C#
                string expressao = Display.Text
                    .Replace("×", "*")
                    .Replace("÷", "/")
                    .Replace("−", "-");

                var result = new DataTable().Compute(expressao, null);
                Display.Text = result.ToString();
            }
            catch
            {
                Display.Text = "Erro";
            }
        }
    }
}
