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

            if (StreetComboBox.SelectedItem != null && HouseComboBox.SelectedItem != null)
            {
                string city = CityComboBox.SelectedItem.ToString();
                string street = StreetComboBox.SelectedItem.ToString();
                var houses = _addresses.Where(a => a.City == city && a.Street == street).Select(s => s.House).ToList();

                HouseComboBox.ItemsSource = houses;
                StreetComboBox.IsEnabled = true;
            }
        }
    }
}
