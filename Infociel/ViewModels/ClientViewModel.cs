using Infociel.Infrastructure;
using Infociel.Models;
using Infociel.Views;
using Infociel.Resources;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Infociel.ViewModels
{
    public class ClientViewModel : ViewModelBase
    {
        private readonly IClientRepository _clientRepository;
        public ICommand AddClientCommand { get; }

        private ObservableCollection<ClientModel> _clients = new ObservableCollection<ClientModel>();
        public ObservableCollection<ClientModel> Clients
        {
            get => _clients;
            set { _clients = value; OnPropertyChanged(nameof(Clients)); }
        }

        public ClientViewModel(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
            AddClientCommand = new RelayCommand(ExecuteAddClient);
            LoadClients();
        }

        private void LoadClients()
        {
            var clientsFromDb = _clientRepository.GetByAll();
            Clients = new ObservableCollection<ClientModel>(clientsFromDb);
        }

        private void ExecuteAddClient(object parameter)
        {

            // Create and show the modal window
            var addClientWindow = new AddClientView();

            // Create and assign the AddClientViewModel
            var addClientVM = new AddClientViewModel
            {
                Client = new ClientModel() // Empty client to bind to the form
            };
            addClientWindow.DataContext = addClientVM;

            // Subscribe to events
            addClientVM.ClientSaved += (s, newClient) =>
            {
                _clientRepository.Add(newClient);
                ShowSuccessNotification("✅ Client added successfully!");
                addClientWindow.Close(); // Close dialog when saved
            };

            addClientVM.Cancelled += (s, e) =>
            {
                addClientWindow.Close(); // Close dialog on cancel
            };

            // Show the modal
            addClientWindow.Owner = Application.Current.MainWindow;
            addClientWindow.ShowDialog();
        }
        private void ShowSuccessNotification(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

    }
}
