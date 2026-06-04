using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using DemkaVeliki.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace DemkaVeliki;

public partial class CatalogWindow : Window
{
    private User _user;
    public CatalogWindow()
    {
        InitializeComponent();
        LogoBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + "icon.png");
        ProductBox.SelectionChanged -= ProductBox_SelectionChanged;
        Get();
    }

    public CatalogWindow(Models.User user)
    {
        InitializeComponent();
        _user = user;
        LogoBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + "icon.png");
        NameBox.Text = _user.Fullname;
        CheckRoles();
        Get();
    }
    /// <summary>
    /// Метод для разделения ролей
    /// </summary>
    private void CheckRoles()
    {
        if(_user.RoleId == 2)
        {
            AddBut.IsVisible = false;
            ProductBox.SelectionChanged -= ProductBox_SelectionChanged;
        }

        if (_user.RoleId == 3) 
        {
            CountBox.IsVisible = false; 
            CostBox.IsVisible = false;
            FilterBox.IsVisible = false;
            DiscountBox.IsVisible = false;
            ProductBox.SelectionChanged -= ProductBox_SelectionChanged;
            AddBut.IsVisible = false;
            SearchBox.IsVisible = false;    
            OrderBut.IsVisible = false;
        }
    }
    /// <summary>
    /// Метод вывода товаров с сортировками, поиском и фильтрацией
    /// </summary>
    private void Get()
    {
        try
        {
            using var context = new DemoContext();

            var allProducts = context.Products.Include(x => x.Manufacturer).Include(x => x.Category).Include(x => x.Supplier).ToList();

            switch (CountBox.SelectedIndex)
            {
                case 0:
                    allProducts = allProducts.OrderBy(x => x.Countinstock).ToList();
                    break;
                case 1:
                    allProducts = allProducts.OrderByDescending(x => x.Countinstock).ToList();
                    break;
            }

            switch (CostBox.SelectedIndex)
            {
                case 0:
                    allProducts = allProducts.OrderBy(x => x.Total).ToList();
                    break;
                case 1:
                    allProducts = allProducts.OrderByDescending(x => x.Total).ToList();
                    break;
            }

            switch (DiscountBox.SelectedIndex)
            {
                case 0:
                    allProducts = allProducts.OrderBy(x => x.Discount).ToList();
                    break;
                case 1:
                    allProducts = allProducts.OrderByDescending(x => x.Discount).ToList();
                    break;
            }

            if (FilterBox.SelectedIndex != -1)
            {
                switch (FilterBox.SelectedIndex)
                {
                    case 0:
                        allProducts = allProducts;
                        break;
                    case 1:
                        allProducts = allProducts.Where(x => x.Discount >= 0 && x.Discount <= 11.99).ToList();
                        break;
                    case 2:
                        allProducts = allProducts.Where(x => x.Discount >= 12 && x.Discount <= 18.99).ToList();
                        break;
                    case 3:
                        allProducts = allProducts.Where(x => x.Discount >= 19).ToList();
                        break;
                }
            }

            if(SearchBox.Text != null)
            {
                var searchText = SearchBox.Text.ToLower();

                allProducts = allProducts.Where(x=>x.Article.ToLower().Contains(searchText) || 
                x.Title.ToLower().Contains(searchText) || x.Unit.ToLower().Contains(searchText) 
                || x.Description.ToLower().Contains(searchText) || x.Category.CategoryName.ToLower().Contains(searchText) 
                || x.Supplier.SupplierName.ToLower().Contains(searchText) 
                || x.Manufacturer.ManufacturerName.ToLower().Contains(searchText)).ToList();
                    
            }


            ProductBox.ItemsSource = allProducts;
        }
        catch { }
    }

    private void AddBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var add = new AddEditWindow(_user);
        add.Show();
        this.Close();
    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var main = new MainWindow();
        main.Show();
        this.Close();
    }

    private void OrderBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var orders = new OrderWindow(_user);
        orders.Show();
        this.Close();
    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        Get();
    }

    private void CountBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void CostBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void DiscountBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void FilterBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();
    }

    private void ProductBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        try
        {
            if(ProductBox.SelectedItem is Product product)
            {
                var edit = new AddEditWindow(_user, product);
                edit.Show();
                this.Close();
            }
        }
        catch { }
    }
}