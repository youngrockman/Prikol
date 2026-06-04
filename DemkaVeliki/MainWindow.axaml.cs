using Avalonia.Controls;
using DemkaVeliki.Models;
using MsBox.Avalonia;
using System.Linq;
using System.Net.WebSockets;

namespace DemkaVeliki
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Метод авторизации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Auth_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            try
            {
                using var context = new DemoContext();
                var login = LoginBox.Text;
                var password = PasswordBox.Text;
                var user = context.Users.FirstOrDefault(x=>x.Login == login && x.Password == password);
                if (user != null) 
                {
                    var catalog = new CatalogWindow(user);
                    catalog.Show();
                    this.Close();
                }

                else
                {
                    var error = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Введите корректный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    await error.ShowAsync();
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// Метод для входа в роли гостя
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Guest_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var catalog = new CatalogWindow();
            catalog.Show();
            this.Close();
        }
    }
}