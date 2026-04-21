using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using demoShoes.Models;
using Microsoft.EntityFrameworkCore;

namespace demoShoes;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Autorisation_OnClick(object? sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text;
        string pass = PasswordTextBox.Text;

        using var dbcontext = new DemoShoesContext();

        var _client = await dbcontext.Users.FirstOrDefaultAsync(u => u.Login == login && u.Password == pass&&u.RoleId==1);
        var _manager = await dbcontext.Users.FirstOrDefaultAsync(u => u.Login == login && u.Password == pass&&u.RoleId==2);
        var _admin = await dbcontext.Users.FirstOrDefaultAsync(u => u.Login == login && u.Password == pass&&u.RoleId==3);

        if (_client != null)
        {
            new ShopWindow(_client).Show();
            Hide();
        }
        else if (_manager != null)
        {
            new ShopWindow(_manager).Show();
            Hide();
        }
        else if(_admin != null)
        {
            new ShopWindow(_admin).Show();
            Hide();
        }
        else
        {
            ErrorTextBlock.Text = "Неверный логин или пароль";
            await Task.Delay(3000);
            ErrorTextBlock.Text = "";
        }

    }

    private void Guest_OnClick(object? sender, RoutedEventArgs e)
    {
        new ShopWindow().Show();
        Hide();
    }
}