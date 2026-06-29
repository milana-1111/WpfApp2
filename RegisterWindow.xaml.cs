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
using System.Windows.Shapes;
using WpfApp2.Data;
using WpfApp2.Models;
using System;
using System.Linq;


namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            using var db = new ApplicationDbContext();
            cbNewRole.ItemsSource = db.Roles.ToList();
        }

        private void BtnCreateUser_Click(object sender, RoutedEventArgs e)
        {
            string login = tbNewLogin.Text.Trim();
            string password = pbNewPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || cbNewRole.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля и выберите роль!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new ApplicationDbContext();

            if (db.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже зарегистрирован в системе!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            User newUser = new()
            {
                Login = login,
                Password = password,
                RoleId = (int)cbNewRole.SelectedValue
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            MessageBox.Show($"Пользователь {login} успешно добавлен в базу данных!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}