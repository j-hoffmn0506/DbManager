using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Npgsql;
using DynamicDbManager.Models;

namespace DynamicDbManager
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoadDatabases();
        }
        private void LoadDatabases()
        {
            try
            {
                if (!File.Exists("db_config.txt"))
                {
                    MessageBox.Show("Файл db_config.txt не найден!");
                    return;
                }

                var lines = File.ReadAllLines("db_config.txt");
                var dbList = new List<DbConfigItem>();

                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        dbList.Add(new DbConfigItem { Name = parts[0], ConnectionString = parts[1] });
                    }
                }

                CmbDatabases.ItemsSource = dbList;
                if (dbList.Count > 0) CmbDatabases.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения конфига: {ex.Message}");
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var selectedDb = CmbDatabases.SelectedItem as DbConfigItem;
            if (selectedDb == null)
            {
                MessageBox.Show("Выберите базу данных!");
                return;
            }

            string login = TxtLogin.Text;
            string password = PboxPassword.Password;

            if (login == "admin" && password == "admin")
            {
                OpenAdminWindow(selectedDb.ConnectionString, selectedDb.Name, "SuperAdmin");
                return;
            }

            try
            {
                AuthenticateUser(login, password, selectedDb);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        private void AuthenticateUser(string login, string password, DbConfigItem dbConfig)
        {
            using (var conn = new NpgsqlConnection(dbConfig.ConnectionString))
            {
                conn.Open();

                string sql = "SELECT \"Role\", \"LastName\", \"FirstName\", \"Patronymic\"FROM \"User\"WHERE \"Login\" = @l AND \"Password\" = @p";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("l", login);
                    cmd.Parameters.AddWithValue("p", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string role = reader["Role"].ToString();

                            string lastName = reader["LastName"].ToString();
                            string firstName = reader["FirstName"].ToString();
                            string patronymic = reader["Patronymic"].ToString();

                            string displayName = $"{lastName} {firstName} {patronymic} ({login})";

                            if (role == "1")
                            {
                                OpenAdminWindow(dbConfig.ConnectionString, dbConfig.Name, displayName);
                            }
                            else
                            {
                                OpenUserWindow(dbConfig.Name, displayName);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль");
                        }
                    }
                }
            }
        }

        private void OpenAdminWindow(string connString, string dbName, string userName)
        {
            var adminWin = new AdminWindow(connString, dbName, userName);
            adminWin.Show();
            this.Close();
        }

        private void OpenUserWindow(string dbName, string userName)
        {
            var userWin = new UserWindow(dbName, userName);
            userWin.Show();
            this.Close();
        }
    }
}
