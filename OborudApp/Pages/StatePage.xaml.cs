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
    /// <summary>
    /// Логика взаимодействия для StatePage.xaml
    /// </summary>
    public partial class StatePage : Page
    {
        public StatePage()
        {
            InitializeComponent();
        }

        private void getBack_btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void search_btn_Click(object sender, RoutedEventArgs e)
        {
            DataTable dt = DB_Class.GetTableOrder();
            int c = 0;

            if (!String.IsNullOrWhiteSpace(searchTb.Text))
            {
                string order_number = searchTb.Text;
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr[0].ToString() == order_number)
                    {
                        order_num.Text += dr[0].ToString();
                        order_status.Text += dr[7].ToString();
                        c++;
                    }
                }

                if (c == 0)
                {
                    MessageBox.Show("Некорректное значение номера заявки, повторите попытку!");
                }
            }
        }

        private void searchTb_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
