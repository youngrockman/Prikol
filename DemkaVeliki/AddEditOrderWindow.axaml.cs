using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using DemkaVeliki.Models;
using MsBox.Avalonia;
using System;
using System.Linq;

namespace DemkaVeliki;

public partial class AddEditOrderWindow : Window
{
    private User _user;
    private Order _order;

    public AddEditOrderWindow()
    {
        InitializeComponent();
    }

    public AddEditOrderWindow(User user, Order order)
    {
        InitializeComponent();
        _user = user;
        _order = order;
        DataContext = _order;

        AddBut.IsVisible = false;
        EditBut.IsVisible = true;
        DelBut.IsVisible = true;

        IdBox.IsVisible = true;
        IdBox.IsEnabled = false;
        IdText.IsVisible = true;

        LoadStat();
        LoadPoint();

        StatBox.SelectedItem = _order.Status?.StatusName;
        PointBox.SelectedItem = _order.Point?.PointName;

        if (_order.OrderDate != null)
            OrderDatePicker.SelectedDate = new DateTimeOffset(_order.OrderDate.Value.Year, _order.OrderDate.Value.Month, _order.OrderDate.Value.Day, 0, 0, 0, new TimeSpan());

        if (_order.DeliveryDate != null)
            DeliveryDatePicker.SelectedDate = new DateTimeOffset(_order.DeliveryDate.Value.Year, _order.DeliveryDate.Value.Month, _order.DeliveryDate.Value.Day, 0, 0, 0, new TimeSpan());
    }

    public AddEditOrderWindow(User user)
    {
        InitializeComponent();
        _user = user;
        DataContext = new Order();

        AddBut.IsVisible = true;
        EditBut.IsVisible = false;
        DelBut.IsVisible = false;

        LoadStat();
        LoadPoint();
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        var orders = new OrderWindow(_user);
        orders.Show();
        this.Close();
    }

    /// <summary>
    /// Метод добавления заказов
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void AddBut_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();
            var newOrder = DataContext as Order;

            if (string.IsNullOrEmpty(ArticleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле артикула пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (OrderDatePicker.SelectedDate == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дата заказа не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (DeliveryDatePicker.SelectedDate == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дата выдачи не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (StatBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Статус не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (PointBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Пункт выдачи не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            newOrder.Article = ArticleBox.Text;
            newOrder.OrderDate = new DateOnly(OrderDatePicker.SelectedDate.Value.Year, OrderDatePicker.SelectedDate.Value.Month, OrderDatePicker.SelectedDate.Value.Day);
            newOrder.DeliveryDate = new DateOnly(DeliveryDatePicker.SelectedDate.Value.Year, DeliveryDatePicker.SelectedDate.Value.Month, DeliveryDatePicker.SelectedDate.Value.Day);
            newOrder.StatusId = context.Statuses.FirstOrDefault(x => x.StatusName == StatBox.SelectedItem.ToString())?.StatusId;
            newOrder.PointId = context.Deliverypoints.FirstOrDefault(x => x.PointName == PointBox.SelectedItem.ToString())?.PointId;
            newOrder.UserId = _user.UserId;

            context.Orders.Add(newOrder);
            context.SaveChanges();

            var orders = new OrderWindow(_user);
            orders.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы добавили заказ", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private async void EditBut_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();

            if (string.IsNullOrEmpty(ArticleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле артикула пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (OrderDatePicker.SelectedDate == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дата заказа не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (DeliveryDatePicker.SelectedDate == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Дата выдачи не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (StatBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Статус не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (PointBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Пункт выдачи не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            _order.Article = ArticleBox.Text;
            _order.OrderDate = new DateOnly(OrderDatePicker.SelectedDate.Value.Year, OrderDatePicker.SelectedDate.Value.Month, OrderDatePicker.SelectedDate.Value.Day);
            _order.DeliveryDate = new DateOnly(DeliveryDatePicker.SelectedDate.Value.Year, DeliveryDatePicker.SelectedDate.Value.Month, DeliveryDatePicker.SelectedDate.Value.Day);
            _order.Status = context.Statuses.FirstOrDefault(x => x.StatusName == StatBox.SelectedItem.ToString());
            _order.Point = context.Deliverypoints.FirstOrDefault(x => x.PointName == PointBox.SelectedItem.ToString());

            context.Orders.Update(_order);
            context.SaveChanges();

            var orders = new OrderWindow(_user);
            orders.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы изменили заказ", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }
    /// <summary>
    /// Метод удаления заказов
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void DeleteBut_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();

            if (_order != null)
            {
                var order = context.Orders.FirstOrDefault(x => x.OrderId == _order.OrderId);
                if (order != null)
                {
                    var a = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Вы действительно хотите удалить заказ?", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
                    var b = await a.ShowAsync();

                    if (b == MsBox.Avalonia.Enums.ButtonResult.Yes)
                    {
                        context.Orders.Remove(order);
                        context.SaveChanges();

                        var orders = new OrderWindow(_user);
                        orders.Show();
                        this.Close();

                        var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы удалили заказ", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
                        await suc.ShowAsync();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private void LoadStat()
    {
        using var context = new DemoContext();
        var allStat = context.Statuses.Select(x => x.StatusName).ToList();
        StatBox.ItemsSource = allStat;
    }

    private void LoadPoint()
    {
        using var context = new DemoContext();
        var allPoint = context.Deliverypoints.Select(x => x.PointName).ToList();
        PointBox.ItemsSource = allPoint;
    }
}