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

namespace ToysStore
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            User? authUser = DbControl.GetAuthUser(LoginBox.Text, PasswordBox.Password);

            if (authUser != null)
            {
                ProductWindow productWindow = new ProductWindow(authUser);
                productWindow.Show();
                this.Close();
            }
            else
                MessageBox.Show("Неверный логин или пароль");
        }

        private void GuestLogin_Click(object sender, RoutedEventArgs e)
        {
            ProductWindow productWindow = new ProductWindow();
            productWindow.Show();
            this.Close();
        }
    }
}