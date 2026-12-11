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
    public partial class CartPage : Page
    {
        private Cart _currentCart;
        private List<GoodInCart> _cartItems;

        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            if (UserData.CurrentUser == null)
            {
                BorderEmptyCart.Visibility = Visibility.Visible;
                GridCartContent.Visibility = Visibility.Collapsed;
                return;
            }

            _currentCart = Core.context.Cart.FirstOrDefault(c => c.UserID == UserData.CurrentUser.ID);
            _cartItems = _currentCart != null
                ? Core.context.GoodInCart.Where(g => g.CartID == _currentCart.ID).ToList()
                : new List<GoodInCart>();

            if (UserData.SelectedAddress != null && _cartItems.Count > 0)
            {
                CheckAndCleanCartByAddress();
            }

            if (_cartItems.Count == 0)
            {
                BorderEmptyCart.Visibility = Visibility.Visible;
                GridCartContent.Visibility = Visibility.Collapsed;
                TxtBlockItemsCount.Text = string.Empty;
                return;
            }

            BorderEmptyCart.Visibility = Visibility.Collapsed;
            GridCartContent.Visibility = Visibility.Visible;
            BorderAddressWarning.Visibility = UserData.SelectedAddress == null ? Visibility.Visible : Visibility.Collapsed;

            ListBoxCart.ItemsSource = null;
            ListBoxCart.ItemsSource = _cartItems;

            int totalCount = _cartItems.Sum(i => i.Quantity);
            decimal totalPrice = _cartItems.Sum(i => i.TotalItemPrice);

            TxtBlockItemsCount.Text = $"{totalCount} шт.";
            TxtBlockSummaryCount.Text = $"{totalCount} шт.";
            TxtBlockTotalPrice.Text = $"{totalPrice:F2} ₽";
        }

        private void CheckAndCleanCartByAddress()
        {
            bool hasChanges = false;
            List<string> removedNames = new List<string>();
            List<string> reducedNames = new List<string>();

            // Проходим по копии списка (.ToList()), чтобы безопасно удалять элементы
            foreach (var item in _cartItems.ToList())
            {
                int available = item.AvailableQuantity;

                if (available == 0)
                {
                    removedNames.Add(item.Good.Name);
                    Core.context.GoodInCart.Remove(item);
                    _cartItems.Remove(item);
                    hasChanges = true;
                }
                else if (item.Quantity > available)
                {
                    item.Quantity = available;
                    reducedNames.Add($"{item.Good.Name} (осталось {available} шт.)");
                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                _currentCart.Updated_at = DateTime.Now;
                Core.context.SaveChanges();

                string message = "Содержимое корзины обновилось с учётом выбранного адреса:\n";
                if (removedNames.Count > 0)
                    message += $"\nУдалены (нет в наличии): {string.Join(", ", removedNames)}";
                if (reducedNames.Count > 0)
                    message += $"\nУменьшено количество: {string.Join(", ", reducedNames)}";

                MessageBox.Show(message, "Корзина обновлена", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnSelectAddress_Click(object sender, RoutedEventArgs e)
        {
            WindowAddAddress window = new WindowAddAddress();
            if (window.ShowDialog() == true)
            {
                LoadCart();
            }
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as GoodInCart;
            if (item == null) return;

            if (UserData.SelectedAddress != null && item.Quantity >= item.AvailableQuantity)
            {
                MessageBox.Show("Больше нет в наличии по выбранному адресу");
                return;
            }

            item.Quantity++;
            _currentCart.Updated_at = DateTime.Now;
            Core.context.SaveChanges();
            LoadCart();
        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as GoodInCart;
            if (item == null) return;

            if (item.Quantity > 1)
            {
                item.Quantity--;
                _currentCart.Updated_at = DateTime.Now;
            }
            else
            {
                Core.context.GoodInCart.Remove(item);
            }

            Core.context.SaveChanges();
            LoadCart();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as GoodInCart;
            if (item == null) return;

            Core.context.GoodInCart.Remove(item);
            Core.context.SaveChanges();
            LoadCart();
        }

        private void BtnGoToCatalog_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }

        private void BtnGoToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (UserData.SelectedAddress == null)
            {
                MessageBox.Show("Укажите адрес доставки перед переходом к оформлению заказа", "Внимание");
                BtnSelectAddress_Click(null, null);
                return;
            }

            if (_cartItems.Count == 0)
            {
                return;
            }

            NavigationService.Navigate(new OrderCreatePage());
        }
    }
}
