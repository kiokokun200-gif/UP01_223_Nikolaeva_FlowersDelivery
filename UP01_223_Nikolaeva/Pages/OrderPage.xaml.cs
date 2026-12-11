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
    public partial class OrderPage : Page
    {
        private Cart _currentCart;
        private List<GoodInCart> _cartGoods;

        public OrderPage()
        {
            InitializeComponent();
            LoadOrderInfo();
        }

        private void LoadOrderInfo()
        {
            DatePickerDelivery.SelectedDate = DateTime.Today;
            ComboBoxPayment.ItemsSource = Core.context.PaymentMethod.ToList();
            if (ComboBoxPayment.Items.Count > 0)
                ComboBoxPayment.SelectedIndex = 0;

            UpdateAddressText();

            _currentCart = Core.context.Cart.FirstOrDefault(c => c.UserID == UserData.CurrentUser.ID);
            _cartGoods = _currentCart != null
                ? Core.context.GoodInCart.Where(g => g.CartID == _currentCart.ID).ToList()
                : new List<GoodInCart>();

            ListBoxOrderGoods.ItemsSource = _cartGoods;
            TxtBlockTotalPrice.Text = $"{_cartGoods.Sum(g => g.TotalItemPrice):F2} ₽";
        }

        private void UpdateAddressText()
        {
            if (UserData.SelectedAddress == null)
            {
                TxtBlockFullAddress.Text = "Не выбран";
                return;
            }

            string addr = $"{UserData.SelectedAddress.City}, {UserData.SelectedAddress.Street}, {UserData.SelectedAddress.House}";
            if (UserData.DeliveryAddress != null &&
                UserData.DeliveryAddress.Apartment > 0 &&
                UserData.DeliveryAddress.Floor > 0 &&
                UserData.DeliveryAddress.Entrance > 0)
            {
                addr += $", кв. {UserData.DeliveryAddress.Apartment}, под. {UserData.DeliveryAddress.Entrance}, эт. {UserData.DeliveryAddress.Floor}";
            }
            else
            {
                addr += " (не указаны квартира, этаж, подъезд)";
            }

            TxtBlockFullAddress.Text = addr;
        }

        private void BtnChangeAddress_Click(object sender, RoutedEventArgs e)
        {
            WindowAddAddress window = new WindowAddAddress();
            if (window.ShowDialog() == true)
            {
                UpdateAddressText();
            }
        }

        private void BtnConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (UserData.SelectedAddress == null ||
                UserData.DeliveryAddress == null ||
                UserData.DeliveryAddress.Apartment <= 0 ||
                UserData.DeliveryAddress.Floor <= 0 ||
                UserData.DeliveryAddress.Entrance <= 0)
            {
                MessageBox.Show("Для оформления заказа необходимо указать квартиру, этаж и подъезд");
                BtnChangeAddress_Click(null, null);
                return;
            }

            foreach (var item in _cartGoods)
            {
                if (item.Quantity > item.AvailableQuantity)
                {
                    MessageBox.Show($"Товара «{item.Good.Name}» по выбранному адресу недостаточно (в наличии: {item.AvailableQuantity} шт.).");
                    return;
                }
            }

            if (DatePickerDelivery.SelectedDate == null || DatePickerDelivery.SelectedDate < DateTime.Today)
            {
                MessageBox.Show("Выберите корректную дату доставки");
                return;
            }

            if (ComboBoxPayment.SelectedValue == null)
            {
                MessageBox.Show("Выберите способ оплаты");
                return;
            }

            TimeSpan deliveryTime = TimeSpan.Parse(((ComboBoxItem)ComboBoxTime.SelectedItem).Content.ToString());
            DateTime fullDeliveryDate = DatePickerDelivery.SelectedDate.Value.Date + deliveryTime;

            if (fullDeliveryDate <= DateTime.Now)
            {
                MessageBox.Show("Время доставки должно быть позже текущего времени");
                return;
            }

            DeliveryAddress newDeliveryAddress = new DeliveryAddress()
            {
                AvailabilityAddressID = UserData.SelectedAddress.ID,
                Apartment = UserData.DeliveryAddress.Apartment,
                Floor = UserData.DeliveryAddress.Floor,
                Entrance = UserData.DeliveryAddress.Entrance
            };
            Core.context.DeliveryAddress.Add(newDeliveryAddress);
            Core.context.SaveChanges();

            Order newOrder = new Order()
            {
                Date = DateTime.Now,
                DeliveryDate = fullDeliveryDate,
                AddressID = newDeliveryAddress.ID,
                TotalPrice = _cartGoods.Sum(i => i.TotalItemPrice),
                CustomerID = UserData.CurrentUser.ID,
                StatusID = 1,
                PaymentMethodID = (int)ComboBoxPayment.SelectedValue
            };
            Core.context.Order.Add(newOrder);
            Core.context.SaveChanges();

            foreach (var item in _cartGoods)
            {
                Core.context.OrderGood.Add(new OrderGood()
                {
                    OrderID = newOrder.ID,
                    GoodID = item.GoodID,
                    Quantity = item.Quantity
                });

                var stock = Core.context.GoodAvailableAddress
                    .FirstOrDefault(a => a.AddressID == UserData.SelectedAddress.ID && a.GoodID == item.GoodID);
                if (stock != null)
                {
                    stock.Quantity -= item.Quantity;
                }

                Core.context.GoodInCart.Remove(item);
            }

            Core.context.SaveChanges();

            MessageBox.Show("Заказ успешно оформлен!");
            NavigationService.Navigate(new MainPage());
        }
    }
}

