using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

using System.Windows.Controls;


namespace Infociel.Extensions
{
    [MarkupExtensionReturnType(typeof(BindingExpression))]
  

        public class LocalizeExtension : MarkupExtension
        {
            public string? Key { get; set; }
            public string? ViewName { get; set; }

            public LocalizeExtension()
            {
            }

            public LocalizeExtension(string key)
            {
                Key = key;
            }

            public LocalizeExtension(string key, string viewName)
            {
                Key = key;
                ViewName = viewName;
            }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (string.IsNullOrEmpty(Key))
                return string.Empty;

            if (string.IsNullOrEmpty(ViewName))
            {
                var target = (serviceProvider as IProvideValueTarget)?.TargetObject;
                ViewName = DetectViewName(target ?? new object());
            }

            var binding = new Binding($"[{ViewName},{Key}]")
            {
                Source = Services.LocalizationService.Instance,
                Mode = BindingMode.OneWay
            };

            return binding.ProvideValue(serviceProvider);
        }



        private string DetectViewName(object targetObject)
        {
            if (targetObject is DependencyObject current)
            {
                while (current != null)
                {
                    if (current is UserControl uc)
                        return uc.GetType().Name;

                    if (current is Window win)
                        return win.GetType().Name;

                    current = LogicalTreeHelper.GetParent(current); // ✅ Universal
                }
            }

            return "MainView"; // Fallback default
        }

    }

}
