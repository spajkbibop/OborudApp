using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Data.Common;
using System.Runtime.Remoting.Messaging;

namespace OborudApp.Classes
{
    internal class DB_Class
    {
        public static string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\student-273\\Desktop\\User02_Никоян\\1 модуль\\OborudApp\\OborudApp\\User02.mdf\";Integrated Security=True";
        // public static string _connectionString = "Server=10.118.95.18,1433;Database=OborudDB;Uid=User02;Pwd=q1w2e3";

        public static SqlConnection DB_connection { get; set; }
        public static SqlCommand DB_command { get; set; }
        public static SqlDataAdapter DB_adapter { get; set; }
        public static SqlDataReader DB_reader { get; set; }
        public static DataTable DB_dt { get; set; }

        public static bool GetConnection()
        {
            try
            {
                DB_connection = new SqlConnection(_connectionString);
                DB_connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static string AuthorizeFoo(string login, string password)
        {
            try
            {
                string cmd = $"SELECT user_role FROM [User] WHERE user_login='{login}' AND user_password='{password}'";
                DB_command = new SqlCommand(cmd, DB_connection);

                return (string)DB_command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public static DataTable GetTableOrder()
        {
            try
            {
                string cmd = "SELECT order_num AS 'Номер заявки',\r\nadd_date AS 'Дата добавления',\r\ndev.title_device AS 'Наименование оборудования',\r\ncl.fio_client AS 'ФИО клиента',\r\nex.fio_executor AS 'Исполнитель',\r\nexecutor_comment AS 'Комментарий исполнителя',\r\nproblem_type AS 'Тип проблемы',\r\nstatus_order AS 'Статус заявки',\r\nproblem_description AS 'Описание проблемы'\r\n\r\nFROM [Order] o\r\nJOIN [Device] dev ON o.device_id = dev.id_device\r\nJOIN [Client] cl ON o.client_id = cl.id_client\r\nJOIN [Executor] ex ON o.executor_id = ex.id_executor;";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();

                DB_adapter = new SqlDataAdapter(DB_command);
                DB_dt = new DataTable();

                DB_adapter.Fill(DB_dt);

                return DB_dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public static void GetExecutors()
        {
            try
            {
                ExecutorList.CreateNewExecutorList();
                string cmd = "SELECT fio_executor FROM [Executor]";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();

                DB_reader = DB_command.ExecuteReader();

                if (DB_reader.HasRows) // если есть данные
                {

                    while (DB_reader.Read()) // построчно считываем данные
                    {
                        ExecutorList.executorList.Add(Convert.ToString(DB_reader["fio_executor"]));
                    }
                }

                DB_reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void ChangeExecutor(string newExecutor, int order_num)
        {
            try
            {
                string cmd = $"UPDATE [Order] SET executor_id=(SELECT id_executor FROM [Executor] WHERE fio_executor=N'{newExecutor}')" +
                    $"WHERE order_num={order_num}";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void ChangeStatus(string newStatus, int order_num)
        {
            try
            {
                string cmd = $"UPDATE [Order] SET status_order=N'{newStatus}' WHERE order_num={order_num}";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void RefreshData()
        {
            try
            {
                DB_adapter.UpdateCommand = new SqlCommandBuilder(DB_adapter).GetUpdateCommand();
                DB_adapter.Update(DB_dt);
            }
            catch
            {

            }
        }

        public static bool AddNewOrder(string status_order, string executor_fio, string device_type, string deviceTitle, string device_serialNum,
            string client_fio, string executor_comment, string problem_type, string problem_description,
            string client_passport, string client_phoneNum, string client_email)
        {
            try
            {
                // Проверяем есть ли клиент уже в базе
                bool isExist = CheckClientExist(client_passport);

                if (!isExist)
                {
                    // Создаем клиента
                    CreateNewClient(client_passport, client_fio, client_email, client_phoneNum);
                }

                Random random = new Random();
                int randomNumber = random.Next(1000, 10000);
                CreateNewDevice(deviceTitle, device_serialNum, device_type);

                string cmd = $"INSERT [Order] VALUES ({randomNumber},(SELECT id_device FROM [Device] WHERE serialNum_device={device_serialNum})," +
                    $"(SELECT id_client FROM [Client] WHERE passport_num={client_passport}),(SELECT id_executor FROM [Executor] WHERE fio_executor=N'{executor_fio}')," +
                    $"GETDATE(),N'{executor_comment}',N'{problem_type}',N'{status_order}',N'{problem_description}')";

                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private static void CreateNewDevice(string deviceTitle, string device_serialNum, string device_type)
        {
            try
            {
                string cmd = $"INSERT [Device] VALUES (N'{deviceTitle}','{device_serialNum}',N'{device_type}')";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления в базу!" + ex.Message);
            }
        }

        private static bool CheckClientExist(string client_passport)
        {
            try
            {
                string cmd = $"SELECT id_client FROM [Client] WHERE passport_num='{client_passport}'";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();

                DB_reader = DB_command.ExecuteReader();

                if (DB_reader.HasRows)
                {
                    DB_reader.Close();
                    return true;
                }
                else
                {
                    DB_reader.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private static void CreateNewClient(string client_passport, string client_fio, string client_email, string client_phoneNum)
        {
            try
            {
                string cmd = $"INSERT [Client] VALUES (N'{client_fio}','{client_passport}','{client_phoneNum}','{client_email}')";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления в базу!" + ex.Message);
            }
        }

        public static bool DeleteOrder(int order_num)
        {
            try
            {
                string cmd = $"DELETE FROM [Order] WHERE order_num={order_num}";
                DB_command = new SqlCommand(cmd, DB_connection);
                DB_command.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}