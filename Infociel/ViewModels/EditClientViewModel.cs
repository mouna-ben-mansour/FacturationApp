using Infociel.Infrastructure;
using Infociel.Models;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;


namespace Infociel.ViewModels
{
    public class EditClientViewModel: ViewModelBase
    {
        private ClientModel _client = new ClientModel();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event EventHandler<ClientModel>? ClientSaved;
        public event EventHandler? Cancelled;

        public event Action<bool?>? RequestClose;
        public EditClientViewModel()
        {
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        public EditClientViewModel(ClientModel clientToEdit)
     : this() // Reuse default constructor for commands
        {
            Client = clientToEdit?.Clone() ?? new ClientModel();
        }

        public ClientModel Client
        {
            get => _client;
            set
            {
                _client = value;
                OnPropertyChanged(nameof(Client));
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (Client == null)
                {
                    ShowError("Client data is missing.");
                    return;
                }
                // You can add validation here

                ClientSaved?.Invoke(this, Client);
                // Show toast or success message (via event or messaging)
                RequestClose?.Invoke(true); // triggers modal to close
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred while saving the client:\n{ex.Message}");
            }

        }

        private void Cancel(object parameter)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
