using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using DemkaVeliki.Models;
using System.Linq;

namespace DemkaVeliki;

public partial class OrderWindow : Window
{
    private User _user;

    public OrderWindow()
    {
        InitializeComponent();
    }

    public OrderWindow(User user)
    {
        InitializeComponent();
        _user = user;
        CheckRole();
        Get();
    }

    private void CheckRole()
    {
        if (_user.RoleId == 1)
        {
            AddBut.IsVisible = true;
        }
    }
    /// <summary>
    /// Метод вывода всех заказов
    /// </summary>
    private void Get()
    {
        using var context = new DemoContext();
        var orders = context.Orders.Include(x => x.Point).Include(x => x.Status).ToList();

        OrdersBox.ItemsSource = orders;
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        var catalog = new CatalogWindow(_user);
        catalog.Show();
        this.Close();
    }

    private void Add_Click(object? sender, RoutedEventArgs e)
    {
        var add = new AddEditOrderWindow(_user);
        add.Show();
        this.Close();
    }
    /// <summary>
    /// Метод перехода в окно редактирования заказа
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OrdersBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_user.RoleId == 1)
        {
            if (OrdersBox.SelectedItem is Order order)
            {
                var edit = new AddEditOrderWindow(_user, order);
                edit.Show();
                this.Close();
            }
        }
    }
}