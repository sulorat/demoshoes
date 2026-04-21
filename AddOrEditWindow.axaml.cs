using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demoShoes.Models;

namespace demoShoes;

public partial class AddOrEditWindow : Window
{
    private ShopWindow.ProductPresenter? _product = new ShopWindow.ProductPresenter();
    public AddOrEditWindow()
    {
        InitializeComponent();
        TitleOfWindow.Text = "Окно добавления";
        SaveButton.Content = "Добавить";
    }
    public AddOrEditWindow(ShopWindow.ProductPresenter product)
    {
        InitializeComponent();
        
        
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        _product.Name = TitleTextBox.Text;
        _product.Description = DescriptionTextBox.Text;
        if (int.TryParse(CostTextBox.Text, out int price))
        {
            _product.Price = price;
        }
        if (int.TryParse(CountTextBox.Text, out int count))
        {
            _product.Count = price;
        }

        _product.Manufacturer = ManufacturerTextBox.Text;
        _product.Provider = ProviderTextBox.Text;
        _product.Articul = ArticulTextBox.Text;
        if (int.TryParse(DiscountTextBox.Text, out int discount))
        {
            _product.Discount = discount;
        }
        this.Close(_product);
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}