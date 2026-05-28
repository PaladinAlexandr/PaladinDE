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

namespace PaladinDE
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

        private void AutorizationButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginUserTextBox.Text;
            var password = PasswordUserPasswordBox.Password;
            var DB = new V1Context();
            var result = DB.Users.Where(x => x.Login == login && x.Password == password).FirstOrDefault();
            if (result != null)
            {
                MainUser.User = result;
                new ListProductWindow().Show();
                Close();
            }
            else
            {
                MessageBox.Show("Введён неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            new ListProductWindow().Show();
            Close();
        }
    }
}