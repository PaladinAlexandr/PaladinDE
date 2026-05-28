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
using System.Windows.Shapes;

namespace PaladinDE
{
    /// <summary>
    /// Логика взаимодействия для AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        public Product CurrentProduct;
        public string PathImage;
        public AddEditProductWindow()
        {

        }
        public AddEditProductWindow(Product currentProduct)
        {
            InitializeComponent();
            CurrentProduct = currentProduct;
            CategoryName.SelectedIndex = (int)currentProduct.Category - 1;
            ArticleTextBox.Text = $"{currentProduct.Article}";
            NameTextBox.Text = $"{currentProduct.NameProduct}";
            DescriptionTextBox.Text = $"{currentProduct.Descrtiption}";
            UnitMetricTextBox.Text = $"{currentProduct.UnitMetric}";
            AmountTextBox.Text = $"{currentProduct.Amount}";
            ManufactureComboBox.SelectedIndex = (int)currentProduct.Manufacture;
            SupplierTextBox.Text = $"{currentProduct.SupplierNavigation.Name}";

            PriceTextBox.Text = $"{currentProduct.Price}";
            DiscountTextBox.Text = $"{currentProduct.Discount}";


            if (currentProduct.Photo != null)
            {
                var uri = new Uri($"C:\\Users\\admin\\source\\repos\\PaladinDE\\PaladinDE\\Resources\\{currentProduct.Photo}");
                PhotoProductImage.Source = new BitmapImage(uri);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string result = Validate();
            if (result != "")
            {
                MessageBox.Show(result, "ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Product currentProduct;
            if (CurrentProduct != null)
                currentProduct = new V1Context().Products.Find(CurrentProduct.Id);
            else
                currentProduct = new Product();


            currentProduct.Category = CategoryName.SelectedIndex + 1;
            currentProduct.Article = ArticleTextBox.Text;
            currentProduct.NameProduct = NameTextBox.Text;
            currentProduct.Descrtiption = DescriptionTextBox.Text;
            currentProduct.UnitMetric = UnitMetricTextBox.Text;
            currentProduct.Amount = int.Parse(AmountTextBox.Text);
            currentProduct.Manufacture = ManufactureComboBox.SelectedIndex + 1;
            currentProduct.Supplier = new V1Context().Suppliers.Where(x => x.Name == SupplierTextBox.Text).FirstOrDefault().Id;


            currentProduct.Price = decimal.Parse(PriceTextBox.Text);
            currentProduct.Discount = decimal.Parse(DiscountTextBox.Text);

            if (PathImage != "")
            {
                currentProduct.Photo = PathImage;
            }
            var DB = new V1Context();

            if (CurrentProduct != null)
                DB.Products.Update(currentProduct);
            else
            {
                currentProduct.Id = DB.Products.Max(x => x.Id) + 1;
                DB.Products.Add(currentProduct);
            }
            DB.SaveChanges();
            MessageBox.Show("Товар успешно сохранён!");
            new ListProductWindow();
            Close();

        }

        string Validate()
        {
            string result = "";

            if (
                ArticleTextBox.Text == "" ||
                NameTextBox.Text == "" ||
                PriceTextBox.Text == "" ||
                DiscountTextBox.Text == "" ||
                AmountTextBox.Text == "" ||
                DescriptionTextBox.Text == "")
            {
                result += "ни одно поел не должно оставаться пустым";
            }
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                result += "цена должна быть положительным числом";
            }
            if (!decimal.TryParse(DiscountTextBox.Text, out decimal discount) || discount < 0)
            {
                result += "скидка должна быть положительным числом";
            }
            if (!int.TryParse(AmountTextBox.Text, out int amount) || amount < 0)
            {
                result += "количество на складе должно быть положительным числом";
            }
            if (new V1Context().Suppliers.Where(x => x.Name == SupplierTextBox.Text).FirstOrDefault() == null)
            {
                result += "указанный поставщик должен существовать";
            }
            return result;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            new ListProductWindow();
            Close();
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
       
            if (openFileDialog.ShowDialog() == true)
            {
                PathImage = openFileDialog.FileName.Split("\\").Last();

            }
        }
    }
}
