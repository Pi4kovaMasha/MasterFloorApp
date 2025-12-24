using System.Linq;
using System.Windows;
using System.Data.Entity;
using MasterFloorApp.Models;

namespace MasterFloorApp
{
    public partial class MainWindow : Window
    {
        private DecorationMaterialsEntities _context = new DecorationMaterialsEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var rawData = _context.PartnerProducts
                .Include(p => p.Partners)
                .Include(p => p.Products)
                .Include(p => p.OrderStatuses)
                .ToList();

            var groupedOrders = rawData
                .GroupBy(p => new { p.PartnerID, p.SaleDate, p.StatusID })
                .Select(g =>
                {
                    bool hasPreviousOrders = rawData.Any(x =>
                        x.PartnerID == g.Key.PartnerID &&
                        x.SaleDate < g.Key.SaleDate);

                    int discount = hasPreviousOrders ? 5 : 0;

                    return new OrderViewModel
                    {
                        PartnerID = g.Key.PartnerID,
                        OrderDate = g.Key.SaleDate.Value,
                        PartnerName = g.First().Partners.PartnerName,
                        StatusID = g.Key.StatusID,
                        StatusName = g.First().OrderStatuses.Title,
                        ProductsInOrder = g.ToList(),

                        DiscountPercent = discount
                    };
                })
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            OrdersListView.ItemsSource = groupedOrders;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditWindow(null);
            if (editWindow.ShowDialog() == true)
            {
                _context = new DecorationMaterialsEntities();
                LoadData();
            }
        }

        private void OrdersListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (OrdersListView.SelectedItem is OrderViewModel selectedOrder)
            {
                var editWindow = new EditWindow(selectedOrder);
                if (editWindow.ShowDialog() == true)
                {
                    _context = new DecorationMaterialsEntities();
                    LoadData();
                }
            }
        }
    }
}