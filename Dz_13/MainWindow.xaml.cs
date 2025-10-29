using System;
using System.Windows;
using System.Windows.Controls;

namespace Dz_13
{
    public partial class MainWindow : Window
    {
        private readonly string[] quotes = new string[]
        {
            "Всё, что ни делается — всё к лучшему.",
            "Секрет перемен — начать действовать.",
            "Не считай дни, делай дни считаемыми.",
            "Успех — это идти от неудачи к неудаче без потери энтузиазма.",
            "Ты — то, что ты делаешь каждый день.",
            "Мечты сбываются, если верить и действовать.",
            "Самое трудное — начать. Остальное приложится.",
            "Не жди идеального момента — создай его."
        };

        private readonly Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }
        private void ShowQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            int index = random.Next(quotes.Length);
            QuoteTextBlock.Text = quotes[index];
        }
    }
}