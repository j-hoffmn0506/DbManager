using System;
using System.Collections.Generic;
using System.Windows;
using Npgsql;
using DynamicDbManager.Models;

namespace DynamicDbManager
{
    public partial class AdminWindow : Window
    {
        private string _connectionString;

        public AdminWindow(string connectionString, string dbName, string userName)
        {
            InitializeComponent();
            _connectionString = connectionString;

            TxtDbName.Text = dbName;
            TxtUserName.Text = userName;

            LoadData();
        }

        private void LoadData()
        {
            var users = new List<User>();

            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = "SELECT \"UserID\", \"Login\", \"Password\", \"Role\", \"LastName\", \"FirstName\", \"Patronymic\"FROM \"User\" ORDER BY \"UserID\"";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                users.Add(new User
                                {
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Login = Convert.ToString(reader["Login"]),
                                    Password = Convert.ToString(reader["Password"]),
                                    Role = Convert.ToString(reader["Role"]),
                                    LastName = Convert.ToString(reader["LastName"]),
                                    FirstName = Convert.ToString(reader["FirstName"]),
                                    Patronymic = Convert.ToString(reader["Patronymic"])
                                });
                            }
                        }
                    }
                }
                DgUsers.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            this.Close();
        }
    }
}
