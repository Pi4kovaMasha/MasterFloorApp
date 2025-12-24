using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity;
using MasterFloorApp.Models;
using System.Text.RegularExpressions;

namespace MasterFloorApp
{
    public partial class EditWindow : Window
    {
        private DecorationMaterialsEntities _context = new DecorationMaterialsEntities();

        private Partners _currentPartner;

        private List<PartnerProducts> _productsList;
        private List<PartnerProducts> _itemsToDelete = new List<PartnerProducts>();

        private DateTime _currentDate;

        public EditWindow(OrderViewModel orderGroup)
        {
            InitializeComponent();
            PartnerTypeComboBox.ItemsSource = _context.PartnerTypes.ToList();
            StatusComboBox.ItemsSource = _context.OrderStatuses.ToList();
            ProductComboBox.ItemsSource = _context.Products.ToList();

            if (orderGroup != null)
            {
                _currentPartner = _context.Partners.Find(orderGroup.PartnerID);
                _currentDate = orderGroup.OrderDate;

                PartnerNameBox.Text = _currentPartner.PartnerName;
                PartnerTypeComboBox.SelectedValue = _currentPartner.PartnerTypeID;
                RatingBox.Text = _currentPartner.Rating.ToString();
                AddressBox.Text = _currentPartner.Address;
                PhoneBox.Text = _currentPartner.Phone;
                EmailBox.Text = _currentPartner.Email;

                DirectorBox.Text = $"{_currentPartner.DirectorSurname} {_currentPartner.DirectorName} {_currentPartner.DirectorPatronymic}".Trim();

                StatusComboBox.SelectedValue = orderGroup.StatusID;

                var productIds = orderGroup.ProductsInOrder.Select(x => x.ID).ToList();
                _productsList = _context.PartnerProducts
                    .Include(p => p.Products)
                    .Where(p => productIds.Contains(p.ID))
                    .ToList();
            }
            else
            {
                _currentPartner = new Partners();

                var now = DateTime.Now;
                _currentDate = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);

                _productsList = new List<PartnerProducts>();
                StatusComboBox.SelectedIndex = 0;
            }

            DateLabel.Content = _currentDate.ToString("g");
            UpdateUI();
        }

        private void UpdateUI()
        {
            OrderProductsListView.ItemsSource = null;
            OrderProductsListView.ItemsSource = _productsList;
            decimal total = _productsList.Sum(p => p.Quantity * p.Products.MinCost);
            TotalCostLabel.Text = $"Итого: {total:N2} ₽";
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductComboBox.SelectedItem as Products;
            if (product == null) { MessageBox.Show("Выберите товар!"); return; }

            if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0) { MessageBox.Show("Введите количество!"); return; }

            var newItem = new PartnerProducts
            {
                ProductID = product.ID,
                Products = product,
                Quantity = qty,
                SaleDate = _currentDate
            };
            _productsList.Add(newItem);
            UpdateUI();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button.DataContext as PartnerProducts;
            if (item != null)
            {
                if (item.ID > 0) _itemsToDelete.Add(item);
                _productsList.Remove(item);
                UpdateUI();
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out int result);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PartnerNameBox.Text))
            {
                MessageBox.Show("Введите наименование партнера!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PartnerTypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип партнера!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(RatingBox.Text, out int rating) || rating < 0 || rating > 10)
            {
                MessageBox.Show("Рейтинг должен быть числом от 0 до 10!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string phonePattern = @"^[0-9\+\-\(\)\s]+$";
            if (string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                !Regex.IsMatch(PhoneBox.Text, phonePattern) ||
                PhoneBox.Text.Length < 6 ||
                PhoneBox.Text.Length > 11)
            {
                MessageBox.Show("Введите корректный номер телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (string.IsNullOrWhiteSpace(EmailBox.Text) || !Regex.IsMatch(EmailBox.Text, emailPattern))
            {
                MessageBox.Show("Введите корректный Email (например, name@mail.ru)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var fioParts = DirectorBox.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (fioParts.Length < 2)
            {
                MessageBox.Show("Введите ФИО директора полностью (Фамилия и Имя обязательны)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StatusComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заявки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentPartner.PartnerName = PartnerNameBox.Text;
            _currentPartner.PartnerTypeID = (int)PartnerTypeComboBox.SelectedValue;
            _currentPartner.Rating = rating;
            _currentPartner.Address = AddressBox.Text;
            _currentPartner.Phone = PhoneBox.Text;
            _currentPartner.Email = EmailBox.Text;

            _currentPartner.DirectorSurname = fioParts[0];
            _currentPartner.DirectorName = fioParts[1];

            if (fioParts.Length >= 3)
            {
                _currentPartner.DirectorPatronymic = fioParts[2];
            }
            else
            {
                _currentPartner.DirectorPatronymic = "";
            }

            if (_currentPartner.ID == 0)
            {
                _context.Partners.Add(_currentPartner);
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении партнера: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int statusId = (int)StatusComboBox.SelectedValue;

            foreach (var item in _itemsToDelete)
            {
                var dbItem = _context.PartnerProducts.Find(item.ID);
                if (dbItem != null) _context.PartnerProducts.Remove(dbItem);
            }

            foreach (var item in _productsList)
            {
                item.PartnerID = _currentPartner.ID;
                item.StatusID = statusId;
                item.SaleDate = _currentDate;

                if (item.ID == 0)
                {
                    _context.PartnerProducts.Add(item);
                }
            }

            try
            {
                _context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}