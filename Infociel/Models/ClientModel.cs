using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Infociel.Models
{
    public class ClientModel :  INotifyPropertyChanged
    {
        private int _clientId;
        public int ClientId
        {
            get => _clientId;
            set => SetProperty(ref _clientId, value);
        }

        private string? _clientCode = string.Empty;
        public string? ClientCode
        {
            get => _clientCode;
            set => SetProperty(ref _clientCode, value);
        }

        private string? _libelle = string.Empty;
        public string? Libelle
        {
            get => _libelle;
            set => SetProperty(ref _libelle, value);
        }

        private string? _address = string.Empty;
        public string? Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        private string? _zipCode = string.Empty;
        public string? ZipCode
        {
            get => _zipCode;
            set => SetProperty(ref _zipCode, value);
        }

        private string? _city = string.Empty;
        public string? City
        {
            get => _city;
            set => SetProperty(ref _city, value);
        }

        private string? _siret = string.Empty;
        public string? Siret
        {
            get => _siret;
            set => SetProperty(ref _siret, value);
        }

        private string? _telephone = string.Empty;
        public string? Telephone
        {
            get => _telephone;
            set => SetProperty(ref _telephone, value);
        }

        private string? _phone = string.Empty;
        public string? Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        private string? _representative = string.Empty;
        public string? Representative
        {
            get => _representative;
            set => SetProperty(ref _representative, value);
        }

        private string? _modifiedby = string.Empty;
        public string? Modifiedby
        {
            get => _modifiedby;
            set => SetProperty(ref _modifiedby, value);
        }


        private bool _isSelected;

        private bool _isDirty;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                    SelectionChanged?.Invoke(); // Notify ViewModel
                }
            }
        }

        

        public bool IsDirty
        {
            get => _isDirty;
            protected set => SetProperty(ref _isDirty, value);
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            IsDirty = true;
            OnPropertyChanged(propertyName);
            return true;
        }

        public void MarkAsClean() => IsDirty = false;
        public Action? SelectionChanged { get; set; }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ClientModel Clone()
        {
            return new ClientModel
            {
                ClientId = this.ClientId,
                ClientCode = this.ClientCode,
                Libelle = this.Libelle,
                Address = this.Address,
                ZipCode = this.ZipCode,
                City = this.City,
                Siret = this.Siret,
                Telephone = this.Telephone,
                Phone = this.Phone,
                Representative = this.Representative,
                Modifiedby = this.Modifiedby
            };
        }

    }
}
