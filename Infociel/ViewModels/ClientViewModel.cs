using Infociel.Models;
using Infociel.Resources;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.ViewModels
{
    public class ClientViewModel : ViewModelBase
    {
        private readonly IClientRepository _clientRepository;

        private ObservableCollection<ClientModel> _clients;
        public ObservableCollection<ClientModel> Clients
        {
            get => _clients;
            set { _clients = value; OnPropertyChanged(nameof(Clients)); }
        }

        public ClientViewModel(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
            LoadClients();
        }

        private void LoadClients()
        {
            var clientsFromDb = _clientRepository.GetByAll();
            Clients = new ObservableCollection<ClientModel>(clientsFromDb);
        }
    }
}
