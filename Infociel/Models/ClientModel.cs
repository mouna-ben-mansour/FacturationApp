using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Infociel.Models
{
    public class ClientModel :  INotifyPropertyChanged
    {
        public int ClientId { get; set; } 
        public string? ClientCode { get; set; } = string.Empty;
        public string? Libelle { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? ZipCode { get; set; } = string.Empty;
        public string? City { get; set; } = string.Empty;
        public string? Siret { get; set; } = string.Empty;
        public string? Telephone { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public string? Representative { get; set; } = string.Empty;
        public string? Modifiedby { get; set; } = string.Empty;

        private bool _isSelected;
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
        public Action? SelectionChanged { get; set; }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
