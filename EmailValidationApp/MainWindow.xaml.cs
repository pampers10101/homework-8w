using System.Windows;
using EmailValidatorLib; // Подключаем нашу библиотеку

namespace EmailValidationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ValidateEmail_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text;
            bool isValid = EmailValidator.IsValid(email);

            if (isValid)
            {
                ResultText.Text = "Email корректен!";
                ResultText.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                ResultText.Text = "Email некорректен!";
                ResultText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}
