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
    public partial class EditOrderPage : Page
    {
        DataRowView dtSelected {  get; set; }

        public EditOrderPage(DataRowView dt)
        {
            dtSelected = dt;
            InitializeComponent();
            DB_Class.GetConnection();
            DB_Class.GetExecutors();

            order_statusList.ItemsSource = StatusOfOrder.statusOfOrderList;
            executor_fioList.ItemsSource = ExecutorList.executorList;

            order_statusList.SelectedItem = dtSelected[4].ToString();

            order_num.Text = dtSelected[0].ToString();
            order_addDate.Text = dtSelected[1].ToString();
            device_title.Text = dtSelected[2].ToString();
            client_fio.Text = dtSelected[3].ToString();
            executor_order.Text += dtSelected[4].ToString();
            executor_comment.Text = dtSelected[5].ToString();
            problem_type.Text = dtSelected[6].ToString();
            status_order.Text += dtSelected[7].ToString();
            problem_description.Text = dtSelected[8].ToString();
        }

        private void getBack_btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void saveChanges_btn_Click(object sender, RoutedEventArgs e)
        {
            if (executor_fioList.SelectedItem != null)
            {
                DB_Class.ChangeExecutor(executor_fioList.SelectedValue.ToString(), Convert.ToInt32(dtSelected[0]));
                MessageBox.Show("Данные успешно изменены!");
            }
            else if(order_statusList.SelectedItem != null)
            {
                DB_Class.ChangeStatus(order_statusList.SelectedValue.ToString(), Convert.ToInt32(dtSelected[0]));
                MessageBox.Show("Данные успешно изменены!");
            }
            else if (executor_fioList.SelectedItem != null && order_statusList.SelectedItem != null)
            {
                DB_Class.ChangeStatus(order_statusList.SelectedValue.ToString(), Convert.ToInt32(dtSelected[0]));
                DB_Class.ChangeExecutor(executor_fioList.SelectedValue.ToString(), Convert.ToInt32(dtSelected[0]));
                MessageBox.Show("Данные успешно изменены!");
            }
        }
    }
}
