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



namespace UP01_223_Nikolaeva.Pages
{
    public partial class ProductPage : Page
    {
        private Good _good;
        private GoodInCart _currentCartItem;
        private int _maxAvailable = int.MaxValue;

        public ProductPage(Good good)
        {
            InitializeComponent();
            _good = good;
            DataContext = _good;

            CheckDescription();
            CheckStock();
            LoadCartState();
            LoadReviews();
            CheckCanLeaveReview();
        }

        // Скрываем блок описания, если в БД NULL или пусто
        private void CheckDescription()
        {
            if (string.IsNullOrWhiteSpace(_good.Description))
            {
                TxtBlockDescription.Visibility = Visibility.Collapsed;
            }
        }

        // Проверяем остаток, если адрес уже выбран
        private void CheckStock()
        {
            if (UserData.SelectedAddress != null)
            {
                var stock = Core.context.GoodAvailableAddress
                    .FirstOrDefault(a => a.AddressID == UserData.SelectedAddress.ID && a.GoodID == _good.ID);

                _maxAvailable = stock != null ? stock.Quantity : 0;
                TxtBlockStock.Text = _maxAvailable > 0 ? $"В наличии: {_maxAvailable} шт." : "Нет в наличии по выбранному адресу";

                if (_maxAvailable == 0)
                {
                    BtnAddToCart.IsEnabled = false;
                }
            }
            else
            {
                TxtBlockStock.Visibility = Visibility.Collapsed;
            }
        }

        // Проверяем, есть ли товар уже в корзине текущего пользователя
        private void LoadCartState()
        {
            if (UserData.CurrentUser == null) return;

            var cart = Core.context.Cart.FirstOrDefault(c => c.UserID == UserData.CurrentUser.ID);
            if (cart != null)
            {
                _currentCartItem = Core.context.GoodInCart
                    .FirstOrDefault(g => g.CartID == cart.ID && g.GoodID == _good.ID);
            }

            UpdateCartButtons();
        }

        private void UpdateCartButtons()
        {
            if (_currentCartItem != null && _currentCartItem.Quantity > 0)
            {
                BtnAddToCart.Visibility = Visibility.Collapsed;
                StackCartQuantity.Visibility = Visibility.Visible;
                TxtBlockQuantity.Text = _currentCartItem.Quantity.ToString();
            }
            else
            {
                BtnAddToCart.Visibility = Visibility.Visible;
                StackCartQuantity.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (UserData.CurrentUser == null)
            {
                MessageBox.Show("Для добавления товара в корзину необходима авторизация", "Внимание");
                return;
            }

            // Ищем или создаём корзину для пользователя
            var cart = Core.context.Cart.FirstOrDefault(c => c.UserID == UserData.CurrentUser.ID);
            if (cart == null)
            {
                cart = new Cart()
                {
                    UserID = UserData.CurrentUser.ID,
                    Updated_at = DateTime.Now
                };
                Core.context.Cart.Add(cart);
                Core.context.SaveChanges();
            }

            _currentCartItem = new GoodInCart()
            {
                CartID = cart.ID,
                GoodID = _good.ID,
                Quantity = 1
            };
            Core.context.GoodInCart.Add(_currentCartItem);
            cart.Updated_at = DateTime.Now;
            Core.context.SaveChanges();

            UpdateCartButtons();
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCartItem == null) return;

            if (_currentCartItem.Quantity >= _maxAvailable)
            {
                MessageBox.Show("Больше нет в наличии по выбранному адресу");
                return;
            }

            _currentCartItem.Quantity++;
            _currentCartItem.Cart.Updated_at = DateTime.Now;
            Core.context.SaveChanges();
            UpdateCartButtons();
        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCartItem == null) return;

            if (_currentCartItem.Quantity > 1)
            {
                _currentCartItem.Quantity--;
                _currentCartItem.Cart.Updated_at = DateTime.Now;
            }
            else
            {
                Core.context.GoodInCart.Remove(_currentCartItem);
                _currentCartItem = null;
            }

            Core.context.SaveChanges();
            UpdateCartButtons();
        }

        // Загрузка отзывов
        private void LoadReviews()
        {
            var reviews = Core.context.Review
                .Where(r => r.GoodID == _good.ID)
                .OrderByDescending(r => r.Date)
                .ToList();

            ListBoxReview.ItemsSource = reviews;
            TxtBlockNoReviews.Visibility = reviews.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // Проверка: купил ли пользователь товар (StatusID == 4 - Доставлен) и не оставлял ли отзыв ранее
        private void CheckCanLeaveReview()
        {
            if (UserData.CurrentUser == null)
            {
                BorderAddReview.Visibility = Visibility.Collapsed;
                return;
            }

            int userId = UserData.CurrentUser.ID;

            bool hasCompletedOrder = Core.context.OrderGood.Any(og =>
                og.GoodID == _good.ID &&
                og.Order.CustomerID == userId &&
                og.Order.StatusID == 4);

            bool alreadyReviewed = Core.context.Review.Any(r =>
                r.GoodID == _good.ID &&
                r.CustomerID == userId);

            if (hasCompletedOrder && !alreadyReviewed)
            {
                BorderAddReview.Visibility = Visibility.Visible;
            }
            else
            {
                BorderAddReview.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnSendReview_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBoxReviewComment.Text))
            {
                MessageBox.Show("Напишите текст отзыва");
                return;
            }

            int rating = int.Parse(((ComboBoxItem)ComboBoxRating.SelectedItem).Content.ToString());

            Review newReview = new Review()
            {
                GoodID = _good.ID,
                CustomerID = UserData.CurrentUser.ID,
                Rating = rating,
                Comment = TxtBoxReviewComment.Text,
                Date = DateTime.Now
            };

            Core.context.Review.Add(newReview);
            Core.context.SaveChanges();

            // Пересчитываем средний рейтинг товара
            var allRatings = Core.context.Review.Where(r => r.GoodID == _good.ID).Select(r => r.Rating).ToList();
            _good.Rating = Math.Round((decimal)allRatings.Average(), 2);
            Core.context.SaveChanges();

            MessageBox.Show("Спасибо за отзыв!");
            TxtBoxReviewComment.Text = string.Empty;
            BorderAddReview.Visibility = Visibility.Collapsed;
            LoadReviews();
        }
    }
}
