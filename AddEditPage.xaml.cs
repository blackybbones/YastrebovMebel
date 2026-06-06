using Microsoft.Win32;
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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        Products currentProduct;
        bool isAdd = false;

        public AddEditPage(Products product)
        {
            InitializeComponent();

            if (product == null)
            {
                currentProduct = new Products();
                isAdd = true;
            }
            else
                currentProduct = product;

            var context = YastrebovMebelEntities.GetContext();
            CategoryBox.ItemsSource = context.Categories.ToList();
            ManufacturerBox.ItemsSource = context.Manufacturers.ToList();
            SupplierBox.ItemsSource = context.Suppliers.ToList();

            DataContext = currentProduct;
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(currentProduct.Name)) errors.Add("- Не заполнено наименование.");
            if (string.IsNullOrWhiteSpace(currentProduct.Article)) errors.Add("- Не заполнен артикул.");
            if (currentProduct.CategoryID == 0) errors.Add("- Не выбрана категория.");
            if (currentProduct.ManufacturerID == 0) errors.Add("- Не выбран производитель.");
            if (currentProduct.SupplierID == 0) errors.Add("- Не выбран поставщик.");
            if (currentProduct.Cost <= 0) errors.Add("- Цена должна быть больше 0.");
            if (currentProduct.Discount < 0 || currentProduct.Discount > 100) errors.Add("- Скидка от 0 до 100.");
            if (currentProduct.Count < 0) errors.Add("- Количество не может быть отрицательным.");

            if (errors.Count > 0)
            {
                MessageBox.Show("Ошибки:\n" + string.Join("\n", errors), "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(currentProduct.Unit))
                currentProduct.Unit = "шт.";

            var context = YastrebovMebelEntities.GetContext();
            if (isAdd) context.Products.Add(currentProduct);
            context.SaveChanges();

            MessageBox.Show("Данные сохранены", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Manager.MainFrame.GoBack();
        }

        private void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                currentProduct.Photo = System.IO.Path.GetFileName(openFileDialog.FileName);
                ImageCurrent.Source = new BitmapImage(new Uri(openFileDialog.FileName));
            }
        }
    }
}
