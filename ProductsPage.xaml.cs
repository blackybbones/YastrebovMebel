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

namespace YastrebovMebel
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        Users currentUser = Manager.User;
        public ProductsPage()
        {
            InitializeComponent();
            if (currentUser.RoleID == 1)
            {
                SortPanel.Visibility = Visibility.Hidden;
                AddButton.Visibility = Visibility.Hidden;
            }
            else if (currentUser.RoleID == 2)
            {
                AddButton.Visibility = Visibility.Hidden;
            }

            UpdatePage();
        }
        public void UpdatePage()
        {
            if (ProductList == null) return;

            var list = YastrebovMebelEntities.GetContext().Products.ToList();

            string q = SearchBox.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(q))
                list = list.Where(p =>
                    p.Name.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q) ||
                    p.Article.ToLower().Contains(q) ||
                    p.Categories.Name.ToLower().Contains(q) ||
                    p.Manufacturers.Name.ToLower().Contains(q) ||
                    p.Suppliers.Name.ToLower().Contains(q)).ToList();

            switch (ComboFilter.SelectedIndex)
            {
                case 1: list = list.Where(p => p.Discount < 11).ToList(); break;
                case 2: list = list.Where(p => p.Discount >= 11 && p.Discount < 15).ToList(); break;
                case 3: list = list.Where(p => p.Discount >= 15).ToList(); break;
            }

            switch (ComboSort.SelectedIndex)
            {
                case 1: list = list.OrderBy(p => p.Cost).ToList(); break;
                case 2: list = list.OrderByDescending(p => p.Cost).ToList(); break;
                case 3: list = list.OrderBy(p => p.Count).ToList(); break;
                case 4: list = list.OrderByDescending(p => p.Count).ToList(); break;
            }

            ProductList.ItemsSource = list;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { UpdatePage(); }
        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e) { UpdatePage(); }
        private void ComboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { UpdatePage(); }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Products));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.No) return;

            var product = (sender as Button).DataContext as Products;

            if (product.OrderItems.Count != 0)
            {
                MessageBox.Show("Этот товар присутствует в заказах — удаление невозможно.",
                    "Запрещённое действие", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var context = YastrebovMebelEntities.GetContext();
            context.Products.Remove(product);
            context.SaveChanges();
            UpdatePage();
        }
    }
}
