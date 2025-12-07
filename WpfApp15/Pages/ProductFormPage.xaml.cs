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
using WpfApp15.Models;
using WpfApp15.Services;

namespace WpfApp15.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductFormPage.xaml
    /// </summary>
    public partial class ProductFormPage : Page
    {
        private ProductService _productService = new ProductService();
        private CategoryService _categoryService = new CategoryService();
        private BrandService _brandService = new BrandService();

        private Product _product = new Product();
        private bool _isEdit = false;
        public ProductFormPage(Product editProduct = null)
        {
            InitializeComponent();
            if (editProduct != null)
            {
                _product = editProduct;
                _isEdit = true;
            }
            else
            {
                _product.Rating = 0;
                _product.Stock = 0;
                _product.Price = 0;
            }

            DataContext = _product;

            CategoryCombo.ItemsSource = _categoryService.Categories;
            BrandCombo.ItemsSource = _brandService.Brands;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_product.Name))
            {
                MessageBox.Show("Введите название товара");
                return;
            }

            if (_isEdit)
            {
                _productService.Update(_product);
            }
            else
            {
                _productService.Add(_product);
            }

            NavigationService.GoBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
