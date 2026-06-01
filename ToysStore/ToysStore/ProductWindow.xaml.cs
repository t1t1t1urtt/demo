using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ToysStore
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {

        User authUser = null;
        public ProductWindow(User? user = null)
        {
            InitializeComponent();
            authUser = user;

            if (authUser != null) 
            {
                userName.Text = authUser.Lastname + " " + authUser.Firstname + " " + authUser.Surname;
            }

            bool isAdminOrManager = authUser != null && (authUser.RoleId == 1 || authUser.RoleId == 2);
            OrderButton.Visibility = isAdminOrManager ? Visibility.Visible : Visibility.Collapsed;

            LoadProduct();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void LoadProduct()
        {
            var products = DbControl.GetProducts();
            productList.ItemsSource = products;
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            OrderWindow orderWindow = new OrderWindow();
            orderWindow.Show();
            this.Close();
        }
    }
}
