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
    /// <summary>
    /// Логика взаимодействия для AddNewOrderPage.xaml
    /// </summary>
    public partial class AddNewOrderPage : Page
    {
        public AddNewOrderPage()
        {
            InitializeComponent();

            DB_Class.GetConnection();
            DB_Class.GetExecutors();

            order_statusList.ItemsSource = StatusOfOrder.statusOfOrderList;
            executor_fioList.ItemsSource = ExecutorList.executorList;
            deviceTypeList.ItemsSource = DeviceTypeList.deviceTypeList;
        }

        private void getBack_btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private bool IsAllFieldsFilled()
        {
            bool allFieldsFilled = true;

            // Получаем все TextBox и ComboBox на форме
            var textBoxes = FindVisualChildren<TextBox>(this);
            var comboBoxes = FindVisualChildren<ComboBox>(this);

            // Проверяем каждый TextBox и ComboBox на пустое значение
            foreach (var textBox in textBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    allFieldsFilled = false;
                    break;
                }
            }

            foreach (var comboBox in comboBoxes)
            {
                if (comboBox.SelectedIndex == -1)
                {
                    allFieldsFilled = false;
                    break;
                }
            }

            return allFieldsFilled;
        }

        // Рекурсивный метод для поиска всех контролов определенного типа
        private IEnumerable<T> FindVisualChildren<T>(DependencyObject dependencyObject) where T : DependencyObject
        {
            if (dependencyObject != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(dependencyObject, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        private void addNewOrder_btn_Click(object sender, RoutedEventArgs e)
        {
            if (IsAllFieldsFilled())
            {
                // Все поля заполнены
                bool isCreated = DB_Class.AddNewOrder(order_statusList.SelectedItem.ToString(),
                    executor_fioList.SelectedItem.ToString(),
                    deviceTypeList.SelectedItem.ToString(),
                    device_title.Text,
                    device_serialNum.Text,
                    client_fio.Text,
                    executor_comment.Text,
                    problem_type.Text,
                    problem_description.Text,
                    client_passport.Text,
                    client_phoneNum.Text,
                    client_email.Text
                    );

                if (isCreated)
                {
                    MessageBox.Show("Заявка успешно создана!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NavigationService.GoBack();
                }
                else
                {
                    MessageBox.Show("Ошибка при создании новой заявки!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                // Не все поля заполнены
                MessageBox.Show("Пожалуйста, заполните все поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
