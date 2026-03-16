using OborudApp.Classes;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class OrderListPage : Page
    {
        public OrderListPage()
        {
            InitializeComponent();
            refreshOrders_btn.IsEnabled = false;
            refreshOrders_btn.Opacity = 0.5;
            DB_Class.GetConnection();
        }

        private void fillTable_btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                dataGridView.ItemsSource = DB_Class.GetTableOrder().DefaultView;
                SetReadOnlyProperty();

                (sender as Button).IsEnabled = false;
                (sender as Button).Opacity = 0.5;

                refreshOrders_btn.IsEnabled = true;
                refreshOrders_btn.Opacity = 1;
                MessageBox.Show($"Данные успешно загружены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show($"Ошибка загрузки данных, повторите попытку позже!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void SetReadOnlyProperty()
        {
            for (int i = 0; i < dataGridView.Columns.Count; i++)
            {
                dataGridView.Columns[i].IsReadOnly = true;
            }
        }

        private void getBack_btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void editOrder_btn_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridView.SelectedItem != null)
            {
                DataRowView dt = dataGridView.SelectedItem as DataRowView;
                NavigationService.Navigate(new EditOrderPage(dt));
            }
            else
            {
                MessageBox.Show($"Выберите заявку в таблице, которую хотите редактировать!", "Информация", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void refreshOrders_btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DB_Class.RefreshData();
                dataGridView.ItemsSource = DB_Class.GetTableOrder().DefaultView;
                SetReadOnlyProperty();
                MessageBox.Show($"Данные успешно обновлены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch
            {
                MessageBox.Show("Ошибка при обновлении данных!");
            }
        }

        private void deleteOrder_btn_Click(object sender, RoutedEventArgs e)
        {
            DataRowView selectedRow = dataGridView.SelectedItem as DataRowView;
            if (selectedRow != null)
            {
                var item = MessageBox.Show("Вы уверены, что хотите удалить данную заявку?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (item == MessageBoxResult.Yes)
                {
                    int selectedRowNum = Convert.ToInt32(selectedRow[0]);
                    bool isDeleted = DB_Class.DeleteOrder(selectedRowNum);

                    if (isDeleted)
                    {
                        MessageBox.Show($"Заявка №{selectedRowNum} успешно удалена!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        DB_Class.RefreshData();
                        dataGridView.ItemsSource = DB_Class.GetTableOrder().DefaultView;
                        SetReadOnlyProperty();
                    }
                    else
                    {
                        MessageBox.Show($"Произошла ошибка при удалении!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }

            else
            {
                MessageBox.Show($"Выберите строку для удаления!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
