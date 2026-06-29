using Microsoft.EntityFrameworkCore;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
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


namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            SeedData();
        }

        private static void SeedData()
        {
            using var db = new ApplicationDbContext();

            if (!db.Roles.Any())
            {
                db.Roles.Add(new Role { Name = "Администратор" });
                db.Roles.Add(new Role { Name = "Регистратор" });
                db.Roles.Add(new Role { Name = "Читатель" });
                db.SaveChanges();
            }

            if (!db.DocTypes.Any())
            {
                db.DocTypes.Add(new DocType { Name = "Приказ" });
                db.DocTypes.Add(new DocType { Name = "Распоряжение" });
                db.DocTypes.Add(new DocType { Name = "Входящее письмо" });
                db.SaveChanges();
            }

            if (!db.DocStatuses.Any())
            {
                db.DocStatuses.Add(new DocStatus { Name = "Проект" });
                db.DocStatuses.Add(new DocStatus { Name = "На подписи" });
                db.DocStatuses.Add(new DocStatus { Name = "Исполнен" });
                db.SaveChanges();
            }

            if (!db.Users.Any())
            {
                var adminRole = db.Roles.First(r => r.Name == "Администратор");
                var registratorRole = db.Roles.First(r => r.Name == "Регистратор");
                var readerRole = db.Roles.First(r => r.Name == "Читатель");

                db.Users.Add(new User { Login = "admin", Password = "123", RoleId = adminRole.Id });
                db.Users.Add(new User { Login = "user1", Password = "123", RoleId = registratorRole.Id });
                db.Users.Add(new User { Login = "guest", Password = "123", RoleId = readerRole.Id });
                db.SaveChanges();
            }

            if (!db.Documents.Any())
            {
                var type = db.DocTypes.First();
                var status = db.DocStatuses.First();

                db.Documents.Add(new Document
                {
                    Number = "№ 01-УД",
                    Title = "Положение о защите персональных данных ГКУ ЦИТ ООР",
                    DocTypeId = type.Id,
                    DocStatusId = status.Id
                });
                db.SaveChanges();
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password.Trim();

            using var db = new ApplicationDbContext();

            var user = db.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                tblError.Visibility = Visibility.Collapsed;

                MainWindow mainWindow = new(user.Role.Name, user.Login);
                mainWindow.Show();

                this.Close();
            }
            else
            {
                tblError.Visibility = Visibility.Visible;
            }
        }
    }
}