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
        private ClientModel? _selectedClient;
        public ObservableCollection<ClientModel> Clients { get; private set; } = new();

        public ClientModel? SelectedClient
        {
            get => _selectedClient;
            set
            {
                _selectedClient = value;
                OnPropertyChanged(nameof(SelectedClient));
                OnPropertyChanged(nameof(CanRemoveClient));
                OnPropertyChanged(nameof(CanRemoveSelectedClients));
            }
        }
        private bool _areAllClientsSelected;
        public bool AreAllClientsSelected
        {
            get => _areAllClientsSelected;
            set
            {
                if (_areAllClientsSelected != value)
                {
                    _areAllClientsSelected = value;
                    OnPropertyChanged(nameof(AreAllClientsSelected));

                    foreach (var client in Clients)
                    {
                        client.IsSelected = value;
                    }
                }
            }
        }

        public bool CanRemoveClient => SelectedClient != null;
        public bool CanRemoveSelectedClients => Clients.Count(c => c.IsSelected) > 1;
        public ICommand AddClientCommand { get; }
        public ICommand RemoveClientCommand { get; }
        public ICommand RemoveSelectedClientsCommand { get; }



       

        public ClientViewModel(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
            AddClientCommand = new RelayCommand(ExecuteAddClient);
            RemoveClientCommand = new RelayCommand(ExecuteRemoveClient, param => param is ClientModel);
            RemoveSelectedClientsCommand = new RelayCommand(ExecuteRemoveSelectedClients, _ => CanRemoveSelectedClients);

            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                var clientsFromDb = _clientRepository.GetByAll();
                Clients = new ObservableCollection<ClientModel>(clientsFromDb);

                foreach (var client in Clients)
                {
                    client.SelectionChanged = () =>
                    {
                        OnPropertyChanged(nameof(CanRemoveSelectedClients));
                        (RemoveSelectedClientsCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    };
                }

                OnPropertyChanged(nameof(Clients));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                try
                {
                    _clientRepository.Add(newClient);
                    Clients.Add(newClient);
                    MessageBox.Show("✅ Client added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    addClientWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving client: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            addClientVM.Cancelled += (s, e) =>
            {
                addClientWindow.Close(); // Close dialog on cancel
            };

            // Show the modal
            addClientWindow.Owner = Application.Current.MainWindow;
            addClientWindow.ShowDialog();
        }

        private void ExecuteRemoveClient(object? parameter)
        {
            if (parameter is not ClientModel client)
                return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete client '{client.Libelle}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _clientRepository.Remove(client.ClientId);
                Clients.Remove(client);
                MessageBox.Show("✅ Client deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

             
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting client: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ExecuteRemoveSelectedClients(object? parameter)
        {
            var selectedClients = Clients.Where(c => c.IsSelected).ToList();
            if (!selectedClients.Any())
            {
                MessageBox.Show("Please select at least one client to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);

                return;
            }
            var confirm = MessageBox.Show($"Are you sure you want to delete {selectedClients.Count} selected client(s)?", "Confirm Bulk Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes)
                return;
            try
            {
                _clientRepository.RemoveMultiple(selectedClients.Select(c => c.ClientId));
                foreach (var client in selectedClients)
                    Clients.Remove(client);
                MessageBox.Show("✅ Selected clients deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting selected clients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
