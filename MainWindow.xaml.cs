using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp2.Data;
using WpfApp2.Models;


namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string _currentUserRole = "Читатель";
        private readonly string _currentUserLogin = "guest";

        public MainWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadDocuments();
            ApplyPermissions();
        }

        public MainWindow(string userRole, string userLogin)
        {
            InitializeComponent();
            _currentUserRole = userRole;
            _currentUserLogin = userLogin;

            LoadComboBoxes();
            LoadDocuments();
            ApplyPermissions();
        }

        private void LoadDocuments(string searchQuery = "")
        {
            using var db = new ApplicationDbContext();

            var query = db.Documents
                .Include(d => d.DocType)
                .Include(d => d.DocStatus)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(d => d.Title.Contains(searchQuery) || d.Number.Contains(searchQuery));
            }

            dgDocuments.ItemsSource = query.ToList();
        }

        private void LoadComboBoxes()
        {
            using var db = new ApplicationDbContext();
            cbType.ItemsSource = db.DocTypes.ToList();
            cbStatus.ItemsSource = db.DocStatuses.ToList();
        }

        private void ApplyPermissions()
        {
            tblUserLogin.Text = _currentUserLogin;
            tblRoleStatus.Text = _currentUserRole;

            if (_currentUserRole == "Читатель")
            {
                panelAddDocument.IsEnabled = false;
                btnDelete.Visibility = Visibility.Collapsed;
                btnOpenRegister.Visibility = Visibility.Collapsed;
            }
            else if (_currentUserRole == "Регистратор")
            {
                panelAddDocument.IsEnabled = true;
                btnDelete.Visibility = Visibility.Collapsed;
                btnOpenRegister.Visibility = Visibility.Collapsed;
            }
            else if (_currentUserRole == "Администратор")
            {
                panelAddDocument.IsEnabled = true;
                btnDelete.Visibility = Visibility.Visible;
                btnOpenRegister.Visibility = Visibility.Visible;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNum.Text) || string.IsNullOrWhiteSpace(tbTitle.Text) ||
                cbType.SelectedValue == null || cbStatus.SelectedValue == null)
            {
                MessageBox.Show("Заполните, пожалуйста, все поля для регистрации документа!", "ГКУ ЦИТ ООР", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new ApplicationDbContext();

            Document newDoc = new()
            {
                Number = tbNum.Text.Trim(),
                Title = tbTitle.Text.Trim(),
                RegDate = DateTime.Now,
                DocTypeId = (int)cbType.SelectedValue,
                DocStatusId = (int)cbStatus.SelectedValue
            };

            db.Documents.Add(newDoc);
            db.SaveChanges();

            tbNum.Clear();
            tbTitle.Clear();
            cbType.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;

            LoadDocuments();
            MessageBox.Show("Документ успешно зарегистрирован и сохранен в базе данных!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadDocuments(tbSearch.Text.Trim());
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgDocuments.SelectedItem is not Document selectedDoc)
            {
                MessageBox.Show("Выберите из реестра документ, который требуется исключить!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы действительно хотите безвозвратно удалить документ {selectedDoc.Number} из архива?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                using var db = new ApplicationDbContext();
                db.Documents.Remove(selectedDoc);
                db.SaveChanges();

                LoadDocuments();
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new();
            loginWindow.Show();
            this.Close();
        }

        private void BtnOpenRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new()
            {
                Owner = this
            };
            registerWindow.ShowDialog();
        }
    }
}