using Microsoft.EntityFrameworkCore;
using RepairWPF.Class;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace RepairWPF
{
    /// <summary>
    /// Логика взаимодействия для FirstWindow.xaml
    /// </summary>
    public partial class FirstWindow : Window
    {
        public ObservableCollection<Request> Requests { get; set; } = new ObservableCollection<Request>();
        private User _currentUser;
        private Request _selectedRequest;
        public FirstWindow(User user, string userType)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeTextBlock.Text = $"Добро пожаловать, {userType}!";
            DataContext = this; 
            LoadRequests();
            if (userType == "Менеджер")
            {
                EditButton.Visibility = Visibility.Visible;
                DeleteButton.Visibility = Visibility.Visible;
            }
            else if (userType == "Клиент")
            {
                AddButton.Visibility = Visibility.Visible;
            }
        }
        private void LoadRequests()
        {
            Requests.Clear();
            using (var context = new AppDbContext())
            {
                IQueryable<Request> query = context.Requests
                    .Include(r => r.Device)
                    .Include(r => r.RequestsStatus)
                    .Include(r => r.Master)
                    .Include(r => r.Client);

                if (_currentUser.UsersType.TypeName == "Мастер")
                {
                    var master = context.Masters.FirstOrDefault(m => m.UserID == _currentUser.UserID);
                    if (master != null)
                    {
                        query = query.Where(r => r.MasterID == master.MasterID);
                    }
                }
                else if (_currentUser.UsersType.TypeName == "Клиент")
                {
                    var client = context.Clients.FirstOrDefault(c => c.UserID == _currentUser.UserID);
                    if (client != null)
                    {
                        query = query.Where(r => r.ClientID == client.ClientID);
                    }
                }
                var requests = query.ToList();
                foreach (var request in requests)
                {
                    request.DisplayText = $"Заявка ID: {request.RequestID} - {request.Device.DeviceType} {request.Device.DeviceModel} - Статус: {request.RequestsStatus.StatusName} " +
                        $"- Мастер: {request.Master?.Fio ?? "Не назначен"}";
                    Requests.Add(request);
                }
            }
        }
        private void RequestsListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _selectedRequest = RequestsListBox.SelectedItem as Request;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedRequest != null)
            {
                EditRequestWindow editWindow = new EditRequestWindow(_selectedRequest);
                if (editWindow.ShowDialog() == true)
                {
                    LoadRequests(); 
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для редактирования!");
            }
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedRequest != null)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить заявку ID: {_selectedRequest.RequestID}?",
                                             "Подтверждение удаления",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    using (var context = new AppDbContext())
                    {
                        var requestToDelete = context.Requests.Find(_selectedRequest.RequestID);
                        if (requestToDelete != null)
                        {
                            context.Requests.Remove(requestToDelete);
                            context.SaveChanges();
                            LoadRequests(); 
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для удаления!");
            }
        }
        private void AddRequestButton_Click(object sender, RoutedEventArgs e)
        {
            AddRequestWindow addWindow = new AddRequestWindow(_currentUser);
            if (addWindow.ShowDialog() == true)
            {
                LoadRequests(); // Обновляем список после добавления
            }
        }
    }
}
