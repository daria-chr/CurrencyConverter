using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleRegistrationApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text;
            string age = AgeBox.Text;
            string password = PasswordBox.Password;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя");
                return;
            }
            if (string.IsNullOrEmpty(age))
            {
                MessageBox.Show("Введите возраст");
                return;
            }
            if (!int.TryParse(age, out int agee))
            {
                MessageBox.Show("Возраст должен быть числом");
                return;
            }
            if (agee < 1 || agee > 120)
            {
                MessageBox.Show("Возраст должен быть числом от 1 до 120");
                return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не короче 6 символов");
                return;
            }
            MessageBox.Show("Регистрация успешна!");
        }
        private void AgeBox_Preview(object sender, TextCompositionEventArgs e)
        {
            foreach (char i in e.Text)
            {
                if (!char.IsDigit(i))
                {
                    e.Handled = true;
                    return;
                }
            }
        }
    }
}
