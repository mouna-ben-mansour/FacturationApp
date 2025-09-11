using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Globalization;
using System.Resources;

using System.Collections.Concurrent;

namespace Infociel.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        private static LocalizationService _instance;
        private readonly ConcurrentDictionary<string, ResourceManager> _resourceManagers;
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
            _resourceManagers = new ConcurrentDictionary<string, ResourceManager>();
            _currentCulture = CultureInfo.CurrentUICulture;

            // Register default/common resources
            RegisterResourceManager("MainView", new ResourceManager("Infociel.Resources",
                typeof(LocalizationService).Assembly));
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

        // Register a resource manager for a specific view/component
        public void RegisterResourceManager(string key, ResourceManager resourceManager)
        {
            _resourceManagers.AddOrUpdate(key, resourceManager, (k, existing) => resourceManager);
        }

        // Get localized string from a specific resource manager
        public string GetString(string resourceKey, string key)
        {
            try
            {
                if (_resourceManagers.TryGetValue(resourceKey, out var resourceManager))
                {
                    return resourceManager.GetString(key, _currentCulture) ?? key;
                }

                // Fallback to common resources
                if (_resourceManagers.TryGetValue("MainView", out var commonResourceManager))
                {
                    return commonResourceManager.GetString(key, _currentCulture) ?? key;
                }

                return key;
            }
            catch
            {
                return key; // Return key if resource not found
            }
        }

        // Original indexer for backward compatibility (uses Common resources)
        public string this[string key]
        {
            get => GetString("MainView", key);
        }

        // New indexer for specific resource managers
        public string this[string resourceKey, string key]
        {
            get => GetString(resourceKey, key);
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

        // Get list of registered resource keys
        public IEnumerable<string> GetRegisteredResources()
        {
            return _resourceManagers.Keys;
        }

        // Helper method to register view-specific resources
        public void RegisterViewResources(string viewName)
        {
            var resourceName = $"Infociel.Resources.{viewName}Resources";
            var resourceManager = new ResourceManager(resourceName, typeof(LocalizationService).Assembly);
            RegisterResourceManager(viewName, resourceManager);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}