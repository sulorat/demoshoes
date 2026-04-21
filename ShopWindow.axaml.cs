using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using demoShoes.Models;
using demoShoes.Helpers;

namespace demoShoes;



public partial class ShopWindow : Window
{
    public class ProductPresenter : Tovar
    {
        public string ProductName
        {
            get => string.Format("Название: {0}", this.Name);
        }

        public string ProductCategory
        {
            get => string.Format("Категория: {0}", this.Category);
        }

        public string ProductDescription
        {
            get => string.Format("Описание: {0}", this.Description);
        }

        public string ProductManufacturer
        {
            get => string.Format("Производитель: {0}", this.Manufacturer);
        }

        public string ProductProvider
        {
            get => string.Format("Поставщик: {0}", this.Provider);
        }

        public string ProductPrice
        {
            get => string.Format("Цена: {0}", this.Price);
        }

        public double? PriceInDouble
        {
            get => (double?)this.Price;
        }

        public string ProductUnit
        {
            get => string.Format("Единица измерения: {0}", this.Unit);
        }

        public string ProductCount
        {
            get => string.Format("Количество: {0}", this.Count);
        }

        public int? DiscountImInt
        {
            get => this.Discount;
        }

        public string ProductDiscount
        {
            get => string.Format("Скидка: {0}", this.Discount);
        }

        public Bitmap? ProductPhoto
        {
            get
            {
                if (!string.IsNullOrEmpty(this.Photopath))
                {
                    return ImageHelper.LoadFromResource(new Uri($"avares://demoShoes/Assets/{this.Photopath}"));
                }

                return ImageHelper.LoadFromResource(new Uri($"avares://demoShoes/Assets/picture.png"));
            }
        }
    }

    public List<ProductPresenter> _products { get; set; }
    private string searchWord;
    private string[] filtedValues = ["Все поставщики", "Kari", "Обувь для вас"];
    private string ChosedFilter;
    private ProductPresenter selectedItem;

    public ObservableCollection<ProductPresenter> _product_Display { get; set; }


    public ShopWindow()
    {
        InitializeComponent();

        using (var dbcontext = new DemoShoesContext())
        {
            _products = dbcontext.Tovars.Select(tovar => new ProductPresenter
            {
                Id = tovar.Id,
                Articul = tovar.Articul,
                Photopath = tovar.Photopath,
                Name = tovar.Name,
                Description = tovar.Description,
                Count = tovar.Count,
                Price = tovar.Price,
                Manufacturer = tovar.Manufacturer,
                Provider = tovar.Provider,
                Unit = tovar.Unit,
                Category = tovar.Category,
                Discount = tovar.Discount
            }).ToList();
        }

        _product_Display = new ObservableCollection<ProductPresenter>(_products);
        ProductListBox.ItemsSource = _product_Display;
        FilterComboBox.ItemsSource = filtedValues;

    }

    public ShopWindow(User user)
    {
        InitializeComponent();

        using (var dbcontext = new DemoShoesContext())
        {
            _products = dbcontext.Tovars.Select(tovar => new ProductPresenter
            {
                Id = tovar.Id,
                Articul = tovar.Articul,
                Photopath = tovar.Photopath,
                Name = tovar.Name,
                Description = tovar.Description,
                Count = tovar.Count,
                Price = tovar.Price,
                Manufacturer = tovar.Manufacturer,
                Provider = tovar.Provider,
                Unit = tovar.Unit,
                Category = tovar.Category,
                Discount = tovar.Discount
            }).ToList();
        }

        _product_Display = new ObservableCollection<ProductPresenter>(_products);
        ProductListBox.ItemsSource = _product_Display;
        FilterComboBox.ItemsSource = filtedValues;
        FilterComboBox.IsVisible = true;
        SearchingTextBox.IsVisible = true;
        SortComboBox.IsVisible = true;
        UserNameTextBlock.Text = user.Name;
    }

    private void DisplayProducts()
    {
        List<ProductPresenter> displayProductsList = new List<ProductPresenter>(_products);

        if (!string.IsNullOrEmpty(searchWord))
        {
            displayProductsList = displayProductsList.Where(product => product.Name.ToLower().Contains(searchWord)
                                                                       || product.Description.ToLower()
                                                                           .Contains(searchWord)
                                                                       || product.Category.Contains(searchWord)
                                                                       || product.Manufacturer.Contains(searchWord)
                                                                       || product.ProductCategory.Contains(searchWord))
                .ToList();
        }

        if (!string.IsNullOrEmpty(ChosedFilter) && ChosedFilter != "Все поставщики")
        {
            displayProductsList = displayProductsList.Where(p => p.Provider == ChosedFilter).ToList();
        }


        if (_product_Display != null)
        {
            _product_Display.Clear();
        }

        foreach (var product in displayProductsList)
        {
            _product_Display.Add(product);
        }
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        new MainWindow().Show();
        Hide();
    }

    private void SearchingTextBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        searchWord = (sender as TextBox).Text;
        DisplayProducts();
    }

    private void FilterComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ChosedFilter = (sender as ComboBox).SelectedValue.ToString();
        DisplayProducts();
    }


    private void ProductListBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        selectedItem = (ProductPresenter)(sender as ListBox).SelectedItem;

    }

    private void DeleteButtonClick(object? sender, RoutedEventArgs e)
    {
        _products.Remove(selectedItem);
        DisplayProducts();
        using (var dbcontext = new DemoShoesContext())
        {
            var product = dbcontext.Tovars.FirstOrDefault(p => p.Id == selectedItem.Id);
            if (product != null)
            {
                dbcontext.Tovars.Remove(product);
                dbcontext.SaveChanges();
            }
        }

    }

    private async void AddButtonClick(object? sender, RoutedEventArgs e)
    {
        var addWindow = new AddOrEditWindow();

        var result = await addWindow.ShowDialog<ProductPresenter>(this);
        if (result != null)
        {
            _products.Add(result);
            DisplayProducts();

            using (var dbcontext = new DemoShoesContext())
            {
                var tovar = new Tovar
                {
                    Id = dbcontext.Tovars.Select(p=>p.Id).Max()+1,
                    Name = result.Name,
                    Category = result.Category,
                    Description = result.Description,
                    Articul = result.Articul,
                    Price = result.Price,
                    Count = result.Count,
                    Discount = result.Discount,
                    Manufacturer = result.Manufacturer,
                    Provider = result.Provider
                };

                dbcontext.Tovars.Add(tovar);
                dbcontext.SaveChanges();
            }
        }
    }
}