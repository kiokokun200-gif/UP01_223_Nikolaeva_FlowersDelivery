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
using UP01_223_Nikolaeva.Model;

namespace UP01_223_Nikolaeva.Windows
{
    /// <summary>
    /// Логика взаимодействия для WindowAddAddress.xaml
    /// </summary>
    public partial class WindowAddAddress : Window
    {
        private List<AvailabilityAddress> _addresses;

        public WindowAddAddress()
        {
            InitializeComponent();
            LoadDate();
            FillExistingData();
        }
        private void FillExistingData()
        {
            if (UserData.SelectedAddress != null)
            {
                CityComboBox.SelectedItem = UserData.SelectedAddress.City;

                StreetComboBox.SelectedItem = UserData.SelectedAddress.Street;

                var selectedHouse = _addresses.FirstOrDefault(a => a.ID == UserData.SelectedAddress.ID);
                HouseComboBox.SelectedItem = selectedHouse;
            }

            if (UserData.DeliveryAddress != null)
            {
                if (UserData.DeliveryAddress.Apartment > 0)
                    ApartmentBox.Text = UserData.DeliveryAddress.Apartment.ToString();

                if (UserData.DeliveryAddress.Floor > 0)
                    FloorBox.Text = UserData.DeliveryAddress.Floor.ToString();

                if (UserData.DeliveryAddress.Entrance > 0)
                    EntranceBox.Text = UserData.DeliveryAddress.Entrance.ToString();
            }
        }

        private void LoadDate()
        {
            _addresses = Core.context.AvailabilityAddress.ToList();

            CityComboBox.ItemsSource = _addresses.Select(a => a.City).Distinct().ToList();

        }

        private void CityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StreetComboBox.ItemsSource = null;
            StreetComboBox.Text = null;
            StreetComboBox.IsEnabled = false;

            HouseComboBox.ItemsSource = null;
            HouseComboBox.Text = null;
            HouseComboBox.IsEnabled = false;

            if (CityComboBox.SelectedItem != null)
            {   
                string city = CityComboBox.SelectedItem.ToString();
                var streets = _addresses.Where(a => a.City == city).Select(s => s.Street).Distinct().ToList();

                StreetComboBox.ItemsSource = streets;
                StreetComboBox.IsEnabled = true;
            }


        }

        private void StreetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            HouseComboBox.ItemsSource = null;
            HouseComboBox.Text = null;
            HouseComboBox.IsEnabled = false;

            if (StreetComboBox.SelectedItem != null && CityComboBox.SelectedItem != null)
            {
                string city = CityComboBox.SelectedItem.ToString();
                string street = StreetComboBox.SelectedItem.ToString();
                var houses = _addresses.Where(a => a.City == city && a.Street == street).ToList();

                HouseComboBox.ItemsSource = houses;
                HouseComboBox.IsEnabled = true;
            }
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
           
            if(!(HouseComboBox.SelectedItem is  AvailabilityAddress address))
            {
                MessageBox.Show("Необходимо выбрать город, улицу и дом");
                return;
            }
            UserData.SelectedAddress = address;

            if (!TryParseOptionalInt(ApartmentBox.Text, "квартиры", out int apt) ||
        !TryParseOptionalInt(FloorBox.Text, "этажа", out int floor) ||
        !TryParseOptionalInt(EntranceBox.Text, "подъезда", out int entrance))
            {
                return;
            }

            UserData.DeliveryAddress = new DeliveryAddress
            {
                AvailabilityAddressID = address.ID,
                Apartment = apt,
                Floor = floor,
                Entrance = entrance
            };

            DialogResult = true;
            Close();

            this.Close();



        }
        private bool TryParseOptionalInt(string input, string fieldName, out int result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input))
                return true; 

            if (int.TryParse(input, out result) && result > 0)
                return true;

            MessageBox.Show($"Номер {fieldName} должен быть положительным числом.");
            return false;
        }
    }
}
