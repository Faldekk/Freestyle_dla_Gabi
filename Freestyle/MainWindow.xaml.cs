using System.Windows;

namespace Freestyle
{
    public partial class MainWindow : Window
    {
        private readonly string[] _compliments =
        {
            "Gabi jest super",
            "Gabi jest bardzo miła",
            "Gabi ma świetne poczucie humoru",
            "Gabi jest naprawdę wyjątkowa",
            "Gabi ma super energię",
            "Gabi jest bardzo urocza",
            "Gabi jest bardzo inteligentna",
            "Gabi ma świetny styl",
            "Gabi jest niesamowicie sympatyczna",
            "Gabi potrafi poprawić humor",
            "Gabi jest inspirująca",
            "Gabi jest najlepszą psiapsiółką",
            "Gabi ma złote serce",
            "Gabi jest bardzo wspierająca",
            "Gabi jest pełna klasy",
            "Gabi jest po prostu wspaniała"
        };

        private int _selectedComplimentIndex = -1;

        public MainWindow()
        {
           InitializeComponent();
        }
        
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Gabi Roulette — Jaką Gabi dzisiaj jesteś (Aplikacja na polepszenie humoru)", "About");
        }

        private void ApplyCompliment_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedComplimentIndex < 0)
            {
                MessageBox.Show("Najpierw kliknij jeden z przycisków, żeby wybrać komplement do zmiany.", "Info");
                return;
            }

            var newCompliment = ComplimentEditor.Text.Trim();
            if (string.IsNullOrWhiteSpace(newCompliment))
            {
                MessageBox.Show("Wpisz nowy komplement.", "Info");
                return;
            }

            _compliments[_selectedComplimentIndex] = newCompliment;
            MessageText.Text = newCompliment;
        }

        private void SetCompliment(int index)
        {
            _selectedComplimentIndex = index;
            MessageText.Text = _compliments[index];
        }

        private void Button_Click(object sender, RoutedEventArgs e) => SetCompliment(0);
        private void Button_Click1(object sender, RoutedEventArgs e) => SetCompliment(1);
        private void Button_Click2(object sender, RoutedEventArgs e) => SetCompliment(2);
        private void Button_Click3(object sender, RoutedEventArgs e) => SetCompliment(3);
        private void Button_Click4(object sender, RoutedEventArgs e) => SetCompliment(4);
        private void Button_Click5(object sender, RoutedEventArgs e) => SetCompliment(5);
        private void Button_Click6(object sender, RoutedEventArgs e) => SetCompliment(6);
        private void Button_Click7(object sender, RoutedEventArgs e) => SetCompliment(7);
        private void Button_Click8(object sender, RoutedEventArgs e) => SetCompliment(8);
        private void Button_Click9(object sender, RoutedEventArgs e) => SetCompliment(9);
        private void Button_Click10(object sender, RoutedEventArgs e) => SetCompliment(10);
        private void Button_Click11(object sender, RoutedEventArgs e) => SetCompliment(11);
        private void Button_Click12(object sender, RoutedEventArgs e) => SetCompliment(12);
        private void Button_Click13(object sender, RoutedEventArgs e) => SetCompliment(13);
        private void Button_Click14(object sender, RoutedEventArgs e) => SetCompliment(14);
        private void Button_Click15(object sender, RoutedEventArgs e) => SetCompliment(15);
    }
}