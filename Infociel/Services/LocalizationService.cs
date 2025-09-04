using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace Infociel.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        private static LocalizationService _instance;
        private ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        public static LocalizationService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new LocalizationService();
                return _instance;
            }
        }

        private LocalizationService()
        {
            _resourceManager = new ResourceManager("Infociel.Properties.Resources",
                typeof(LocalizationService).Assembly);
            _currentCulture = CultureInfo.CurrentUICulture;
        }

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (_currentCulture != value)
                {
                    _currentCulture = value;
                    CultureInfo.CurrentUICulture = value;
                    CultureInfo.CurrentCulture = value;
                    OnPropertyChanged(nameof(CurrentCulture));
                    OnPropertyChanged("Item[]"); // Notify all indexed properties
                }
            }
        }

        public string this[string key]
        {
            get
            {
                try
                {
                    return _resourceManager.GetString(key, _currentCulture) ?? key;
                }
                catch
                {
                    return key; // Return key if resource not found
                }
            }
        }

        public void SetLanguage(string cultureCode)
        {
            CurrentCulture = new CultureInfo(cultureCode);
        }

        public bool IsCurrentLanguage(string cultureCode)
        {
            return _currentCulture.Name.Equals(cultureCode, StringComparison.OrdinalIgnoreCase) ||
                   _currentCulture.TwoLetterISOLanguageName.Equals(cultureCode, StringComparison.OrdinalIgnoreCase);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
