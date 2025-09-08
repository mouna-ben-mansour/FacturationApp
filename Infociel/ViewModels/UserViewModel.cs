using Infociel.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.ViewModels
{
    public class UserViewModel : ViewModelBase
    {
        private readonly IUserRepository _userRepository;

        private ObservableCollection<UserModel> _users;
        public ObservableCollection<UserModel> Users
        {
            get => _users;
            set { _users = value; OnPropertyChanged(nameof(Users)); }
        }

        public UserViewModel(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            LoadUsers();
        }

        private void LoadUsers()
        {
            var usersFromDb = _userRepository.GetByAll();
            Users = new ObservableCollection<UserModel>(usersFromDb);
        }
    }
}
