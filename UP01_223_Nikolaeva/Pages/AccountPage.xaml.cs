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
using System.Windows.Navigation;
using System.Windows.Shapes;
using UP01_223_Nikolaeva.Model;
using UP01_223_Nikolaeva.Windows;



namespace UP01_223_Nikolaeva.Pages
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
            this.DataContext = UserData.CurrentUser;
        }

        private void BtnLogOut_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult res = MessageBox.Show("Хотите выйти из аккаунта?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                UserData.CurrentUser = null;
                UserData.SelectedAddress = null;
                UserData.DeliveryAddress = null;

                ThemeChanger.ApplyTheme(true);
                NavigationService.Navigate(new AuthPage());

                //while (NavigationService.CanGoBack)
                //{
                //    NavigationService.RemoveBackEntry();
                //}
            }
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var wind = new ChangePasswordWindow();
            wind.ShowDialog();
        }
    }
}
