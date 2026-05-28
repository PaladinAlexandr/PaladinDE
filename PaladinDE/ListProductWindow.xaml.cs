using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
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

namespace PaladinDE
{
    /// <summary>
    /// Логика взаимодействия для ListProductWindow.xaml
    /// </summary>
    public partial class ListProductWindow : Window
    {
        List<Product> products;
        public ListProductWindow()
        {
            InitializeComponent();
            if (MainUser.User != null)
            {
                FullNameTextBlock.Text = $"{MainUser.User.Surname} {MainUser.User.Name} {MainUser.User.Patronymic}";

                if (MainUser.User.Role == 1)
                {
                    SearchTextBox.Visibility = Visibility.Visible;
                    FilterComboBox.Visibility = Visibility.Visible;
                    SortComboBox.Visibility = Visibility.Visible;
                    DeleteProductButton.Visibility = Visibility.Visible;
                    AddProductButton.Visibility = Visibility.Visible;
                }
                if (MainUser.User.Role == 2)
                {
                    SearchTextBox.Visibility = Visibility.Visible;
                    FilterComboBox.Visibility = Visibility.Visible;
                    SortComboBox.Visibility = Visibility.Visible;
                }
            }


            products = new V1Context().Products.Include(x => x.CategoryNavigation).Include(x => x.ManufactureNavigation).Include(x => x.SupplierNavigation).ToList();

            foreach (var product in products)
            {
                ProductsListBox.Items.Add(new ProductControl(product));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            MainUser.User = null;
            Close();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SortFilterSearchProducts();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortFilterSearchProducts();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortFilterSearchProducts();
        }
        public void SortFilterSearchProducts()
        {
            var resultProduct = products;

            if (SortComboBox.SelectedIndex == 0)
                resultProduct = resultProduct.OrderBy(x => x.Amount).ToList();
            else
                resultProduct = resultProduct.OrderByDescending(x => x.Amount).ToList();

            if (FilterComboBox.SelectedIndex == 1)
                resultProduct = resultProduct.Where(x => x.Supplier == 1).ToList();
            else
                resultProduct = resultProduct.Where(x => x.Supplier == 2).ToList();

            resultProduct = resultProduct.Where(x =>
            x.NameProduct.Contains(SearchTextBox.Text) ||
            x.Article.Contains(SearchTextBox.Text) ||
            x.Descrtiption.Contains(SearchTextBox.Text) ||
            x.ManufactureNavigation.Name.Contains(SearchTextBox.Text) ||
            x.CategoryNavigation.Name.Contains(SearchTextBox.Text) ||
            x.SupplierNavigation.Name.Contains(SearchTextBox.Text)
            ).ToList();

            ProductsListBox.Items.Clear();

            foreach (var product in resultProduct)
            {
                ProductsListBox.Items.Add(new ProductControl(product));
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            new AddEditProductWindow();
            Close();
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить товар?", "предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                ProductControl productControl = (ProductControl)ProductsListBox.SelectedItem;
                if (productControl != null)
                {
                    var product = productControl.CurrentProduct;
                    var DB = new V1Context();
                    if (DB.OrderProducts.Where(x => x.Product == product.Id).FirstOrDefault() == null)
                    {
                        var findProduct = DB.Products.Find(product.Id);
                        DB.Products.Remove(findProduct);
                        DB.SaveChanges();
                        ProductsListBox.Items.Remove(productControl);
                    }
                    else
                    {
                        MessageBox.Show("Нельзя удалять товары присутствующие в заказе", "предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void ProductsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MainUser.User != null && MainUser.User.Role == 1)
            {
                ProductControl productControl = (ProductControl)ProductsListBox.SelectedItem;
                if (productControl != null)
                {
                    new AddEditProductWindow(productControl.CurrentProduct).Show();
                    Close();
                }
            }
        }
    }
}
