using Microsoft.EntityFrameworkCore;
using RepairWPF.Class;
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

namespace RepairWPF
{
    /// <summary>
    /// Логика взаимодействия для EditRequestWindow.xaml
    /// </summary>
    public partial class EditRequestWindow : Window
    {
        private Request _request;

        public EditRequestWindow(Request request)
        {
            InitializeComponent();
            _request = request;
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new AppDbContext())
            {
                var fullRequest = context.Requests
                    .Include(r => r.Device)
                    .Include(r => r.RequestsStatus)
                    .Include(r => r.Master)
                    .FirstOrDefault(r => r.RequestID == _request.RequestID);

                if (fullRequest != null)
                {
                    ProblemDescriptionTextBox.Text = fullRequest.ProblemDescription;
                    DeviceTypeTextBox.Text = fullRequest.Device.DeviceType;
                    DeviceModelTextBox.Text = fullRequest.Device.DeviceModel;

                    StatusComboBox.ItemsSource = context.RequestsStatuses.ToList();
                    StatusComboBox.SelectedItem = fullRequest.RequestsStatus;

                    MasterComboBox.ItemsSource = context.Masters.ToList();
                    MasterComboBox.SelectedItem = fullRequest.Master;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext())
            {
                var requestToUpdate = context.Requests
                    .Include(r => r.Device)
                    .FirstOrDefault(r => r.RequestID == _request.RequestID);

                if (requestToUpdate != null)
                {
                    requestToUpdate.ProblemDescription = ProblemDescriptionTextBox.Text;
                    requestToUpdate.Device.DeviceType = DeviceTypeTextBox.Text;
                    requestToUpdate.Device.DeviceModel = DeviceModelTextBox.Text;
                    requestToUpdate.StatusID = (StatusComboBox.SelectedItem as RequestsStatus)?.StatusID ?? requestToUpdate.StatusID;
                    requestToUpdate.MasterID = (MasterComboBox.SelectedItem as Master)?.MasterID ?? requestToUpdate.MasterID;

                    context.SaveChanges();
                    DialogResult = true;
                    Close();
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
