using OborudApp.Classes;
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

namespace OborudApp.Pages
{
    public partial class AuthorizePage : Page
    {
        public AuthorizePage()
        {
            InitializeComponent();
        }

        private void connectBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DB_Class.GetConnection();
                Properties.Settings.Default.user_role = DB_Class.AuthorizeFoo(loginTb.Text, passwordTb.Text);
                if (Properties.Settings.Default.user_role == null)
                {
                    MessageBox.Show($"Данные введены некорректно или такого пользователя нет, повторите попытку!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Вы успешно авторизовались под именем {loginTb.Text}, ваша роль {Properties.Settings.Default.user_role}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    Properties.Settings.Default.Save();
                    NavigationService.Navigate(new MainPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
