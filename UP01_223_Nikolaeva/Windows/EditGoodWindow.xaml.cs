using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Win32;

namespace UP01_223_Nikolaeva.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditGoodWindow.xaml
    /// </summary>
    public partial class EditGoodWindow : Window
    {
        private Good _currentGood;
        private bool _isNew = false;
        public EditGoodWindow(Good good)
        {
            InitializeComponent();
            ComboCategory.ItemsSource = Core.context.GoodCategory.ToList();

            if (good == null)
            {
                _isNew = true;
                _currentGood = new Good();
                TxtBlockHeader.Text = "Добавление товара";
                TxtBlockID.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
            }
            else
            {
                _currentGood = good;
                TxtBlockHeader.Text = "Редактирование товара";
            }

            DataContext = _currentGood;

        }

        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string folderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "res");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = System.IO.Path.GetFileName(dialog.FileName);
                    string destPath = System.IO.Path.Combine(folderPath, fileName);

                    File.Copy(dialog.FileName, destPath, true);

                    _currentGood.ImagePath = "/res/" + fileName;
                    ImageGood.Source = new BitmapImage(new Uri(destPath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке изображения: " + ex.Message);
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBoxName.Text))
            {
                MessageBox.Show("Введите наименование товара");
                return;
            }

            if (ComboCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию товара");
                return;
            }

            if (!PriceParser.TryParse(TxtBoxPrice.Text, out decimal priceDecimal, out string error))
            {
                MessageBox.Show(error);
                return;
            }

            _currentGood.Name = TxtBoxName.Text.Trim();
            _currentGood.CategoryID = (int)ComboCategory.SelectedValue;
            _currentGood.Price = priceDecimal;
            _currentGood.Description = string.IsNullOrWhiteSpace(TxtBoxDescription.Text) ? null : TxtBoxDescription.Text.Trim();

            if (_isNew)
            {
                Core.context.Good.Add(_currentGood);
            }

            Core.context.SaveChanges();
            MessageBox.Show("Товар успешно сохранён");
            this.Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show($"Удалить товар «{_currentGood.Name}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                Core.context.Good.Remove(_currentGood);
                Core.context.SaveChanges();
                MessageBox.Show("Товар удалён");
                this.Close();
            }
        }
    }
}
