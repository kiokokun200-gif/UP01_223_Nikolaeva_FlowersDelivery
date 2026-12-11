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
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private List<Good> goods;
        private List<GoodAvailableAddress> _availableAddresses;
        private List<string> sort = new List<string> ();
        private List<string> goodCategories;
        private string search = "";
        private string selectedSort;
        private string selectefFiltr;
        public MainPage()
        {
            InitializeComponent();
            LoadData();
            LoadSortData();
            
            
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateAddressUI();

            if (UserData.SelectedAddress == null)
            {
                PopupAddress.IsOpen = true;
            }
        }

        private void BtnLocation_Click(object sender, RoutedEventArgs e)
        {
            if (UserData.SelectedAddress == null)
            {
                PopupAddress.IsOpen = !PopupAddress.IsOpen;
            }
            else
            {
                OpenAddressWindow();
            }
        }

        private void BtnSpecifyAddress_Click(object sender, RoutedEventArgs e)
        {
            PopupAddress.IsOpen = false;
            OpenAddressWindow();
        }
        private void BtnClosePopup_Click(object sender, RoutedEventArgs e)
        {
            PopupAddress.IsOpen = false;
        }

        private void OpenAddressWindow()
        {
            WindowAddAddress window = new WindowAddAddress();
            if (window.ShowDialog() == true)
            {
                UpdateAddressUI();
                SearchSortFilrt();
            }
        }

        private void UpdateAddressUI()
        {
            if (UserData.SelectedAddress == null)
            {
                TxtBlockAddress.Text = "Укажите адрес";
            }
            else
            {
                TxtBlockAddress.Text = $"{UserData.SelectedAddress.City}, {UserData.SelectedAddress.Street}, {UserData.SelectedAddress.House}";
            }
        }

        private void LoadData()
        {
            goods = Core.context.Good.ToList();
            _availableAddresses = Core.context.GoodAvailableAddress.ToList();
            SearchSortFilrt();

           
        }
        private void LoadSortData()
        {
            
            sort.Add("Сначала лучшие");
            sort.Add("Сначала дешевле");
            sort.Add("Сначала дороже");
            ComboBoxSort.ItemsSource = sort;
            goodCategories = Core.context.GoodCategory.Select(u => u.Name).ToList();
            goodCategories.Insert(0, "Все категории");
            ComboBoxFiltr.ItemsSource = goodCategories;

            TxtBlockAddress.Text = UserData.FullAddressDisplay;

        }

        private void TxtBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtBoxSearch.Text.Length > 0)
            {
                SearchPlaceHolder.Visibility = Visibility.Collapsed;

            }
            else { SearchPlaceHolder.Visibility = Visibility.Visible; }

            search = TxtBoxSearch.Text;
            SearchSortFilrt();
            

        }

        private void SearchPlaceHolder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            TxtBoxSearch.Focus();
        }

        private void ComboBoxSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxSort.SelectedItem == null) return;
            selectedSort = ComboBoxSort.SelectedItem.ToString();
            SearchSortFilrt();
        }

        private void SearchSortFilrt()
        {
            if (goods == null || ListBoxGoods == null) return;

            var result = goods;

            if (UserData.SelectedAddress != null && _availableAddresses != null)
            {
                var availableIds = _availableAddresses
                    .Where(a => a.AddressID == UserData.SelectedAddress.ID && a.Quantity > 0)
                    .Select(a => a.GoodID)
                    .ToList();

                result = result.Where(g => availableIds.Contains(g.ID)).ToList();
            }
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(s => s.Name.ToLower().Contains(search.ToLower())).ToList();
            }
            if(selectefFiltr != "Все категории")
            {
                result = result.Where(s => s.GoodCategory.Name ==  selectefFiltr).ToList();
            }
            if (selectedSort == "Сначала лучшие")
            {
                result = result.OrderByDescending(s => s.Rating).ToList();
            }
            else if (selectedSort == "Сначала дороже")
            {
                result = result.OrderByDescending(u=> u.Price).ToList();
            }
            else result = result.OrderBy(u=> u.Price).ToList();

            ListBoxGoods.ItemsSource = result;


        }

        private void ComboBoxFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxFiltr.SelectedItem == null) return;
            selectefFiltr = ComboBoxFiltr.SelectedItem.ToString();
            SearchSortFilrt();
        }

        private void ListBoxGoods_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Good good = ListBoxGoods.SelectedItem as Good;
            if (good != null)
            {
                NavigationService.Navigate(new ProductPage(good));
            }

        }
        

        

    }
}
