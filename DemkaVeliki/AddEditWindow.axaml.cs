using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using DemkaVeliki.Models;
using System;
using System.IO;
using System.Linq;

namespace DemkaVeliki;

public partial class AddEditWindow : Window
{
    string imageName = Guid.NewGuid().ToString("N") + ".png";
    private User _user;
    private Product _product;

    public AddEditWindow()
    {
        InitializeComponent();
    }
    public AddEditWindow(User user, Product product)
    {
        InitializeComponent();
        _user = user;
        _product = product;
        DataContext = _product;

        AddBut.IsVisible = false;
        EditBut.IsVisible = true;
        DelBut.IsVisible = true;

        IdBox.IsVisible = true;
        IdBox.IsEnabled = false;
        IdText.IsVisible = true;

        imageName = _product.Photo ?? Guid.NewGuid().ToString("N") + ".png";


        try
        {
            if (_product.Photo == null)
            {
                ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/picture.png");
            }
            else
            {
                ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + _product.Photo);
            }
        }
        catch
        {
            ImageBox.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/picture.png");
        }

        LoadCat();
        LoadMan();
        LoadSup();
        CatBox.SelectedItem = _product.Category?.CategoryName;
        ManBox.SelectedItem = _product.Manufacturer?.ManufacturerName;
        SupBox.SelectedItem = _product.Supplier?.SupplierName;
    }

    public AddEditWindow(User user)
    {
        InitializeComponent();
        _user = user;
        DataContext = new Product();

        AddBut.IsVisible = true;
        EditBut.IsVisible = false;
        DelBut.IsVisible = false;

        LoadCat();
        LoadMan();
        LoadSup();
    }

    private void Back_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var catalog = new CatalogWindow(_user);
        catalog.Show();
        this.Close();
    }

    /// <summary>
    /// Метод для добавления товаров
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void AddBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();
            var newProduct = DataContext as Product;

            if (string.IsNullOrEmpty(ArticleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле артикула пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(TitleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле наименования пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(UnitBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле единицы измерения пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле цены пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DiscountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле скидки пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле описания пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле количества на складе пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            decimal.TryParse(CostBox.Text, out decimal cost);
            int.TryParse(CountBox.Text, out int count);
            int.TryParse(DiscountBox.Text, out int discount);

            if (SupBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поставщик не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ManBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Производитель не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (CatBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Категория не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Цена меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Скидка меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (count < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Количество меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ImageBox.Source == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Картинка не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }


            newProduct.ManufacturerId = context.Manufacturers.FirstOrDefault(x => x.ManufacturerName == ManBox.SelectedItem.ToString()).ManufacturerId;
            newProduct.SupplierId = context.Suppliers.FirstOrDefault(x => x.SupplierName == SupBox.SelectedItem.ToString()).SupplierId;
            newProduct.CategoryId = context.Categories.FirstOrDefault(x => x.CategoryName == CatBox.SelectedItem.ToString()).CategoryId;

            newProduct.Photo = imageName;

            context.Products.Add(newProduct);
            context.SaveChanges();

            var catalog = new CatalogWindow(_user);
            catalog.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы добавили товар", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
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
    /// Метод редактирования товара
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void EditBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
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

            if (string.IsNullOrEmpty(TitleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле наименования пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(UnitBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле единицы измерения пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле цены пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DiscountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле скидки пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле описания пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поле количества на складе пустое", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            decimal.TryParse(CostBox.Text, out decimal cost);
            int.TryParse(CountBox.Text, out int count);
            int.TryParse(DiscountBox.Text, out int discount);

            if (SupBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Поставщик не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ManBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Производитель не выбран", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (CatBox.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Категория не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Цена меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Скидка меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (count < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Количество меньше 0", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ImageBox.Source == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Картинка не выбрана", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            _product.Manufacturer = context.Manufacturers.FirstOrDefault(x => x.ManufacturerName == ManBox.SelectedItem.ToString());
            _product.Supplier = context.Suppliers.FirstOrDefault(x => x.SupplierName == SupBox.SelectedItem.ToString());
            _product.Category = context.Categories.FirstOrDefault(x => x.CategoryName == CatBox.SelectedItem.ToString());



            _product.Photo = imageName;

            context.Products.Update(_product);
            context.SaveChanges();

            var catalog = new CatalogWindow(_user);
            catalog.Show();
            this.Close();

            var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы изменили товар", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await suc.ShowAsync();
        }
        catch (Exception ex)
        {
            var exec = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", exec, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();
        }
    }

    private async void AddImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var topLevel = TopLevel.GetTopLevel(this);

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
            {
                Title = "Выберите картинку",
                FileTypeFilter = new[] { FilePickerFileTypes.ImageAll },
                AllowMultiple = false
            });

            var file = files.FirstOrDefault();
            if (file != null)
            {
                if (_product != null && !string.IsNullOrEmpty(_product.Photo))
                {
                    var oldPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _product.Photo);
                    if (File.Exists(oldPath))
                    {
                        File.Delete(oldPath);
                    }
                }
                imageName = Guid.NewGuid().ToString("N") + ".png";
                var targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);
                File.Copy(file.Path.LocalPath, targetPath, true);

                ImageBox.Source = new Bitmap(targetPath);
            }
        }
        catch
        {
        }
    }

    private async void DeleteBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new DemoContext();

            if (_product != null)
            {
                var product = context.Products.FirstOrDefault(x => x.ProductId == _product.ProductId);
                if (product != null)
                {
                    bool hasOrder = context.Ordersproducts.Any(x => x.ProductId == product.ProductId);

                    if (hasOrder)
                    {
                        var warning = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Невозможно удалить товар, так как он присутствует в заказах.", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Warning);
                        await warning.ShowAsync();
                        return;
                    }

                    var a = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Вы действительно хотите удалить товар?", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
                    var b = await a.ShowAsync();

                    if (b == MsBox.Avalonia.Enums.ButtonResult.Yes)
                    {
                        context.Products.Remove(product);
                        context.SaveChanges();

                        var catalog = new CatalogWindow(_user);
                        catalog.Show();
                        this.Close();

                        var suc = MessageBoxManager.GetMessageBoxStandard("Успех", "Вы удалили товар", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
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

    private void LoadCat()
    {
        using var context = new DemoContext();
        var allCat = context.Categories.Select(x => x.CategoryName).ToList();
        CatBox.ItemsSource = allCat;
    }

    private void LoadSup()
    {
        using var context = new DemoContext();
        var allTypes = context.Suppliers.Select(x => x.SupplierName).ToList();
        SupBox.ItemsSource = allTypes;
    }

    private void LoadMan()
    {
        using var context = new DemoContext();
        var allMan = context.Manufacturers.Select(x => x.ManufacturerName).ToList();
        ManBox.ItemsSource = allMan;
    }
}