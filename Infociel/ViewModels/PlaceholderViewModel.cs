using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.ViewModels
{
    public class PlaceholderViewModel: ViewModelBase
    {
        public string SectionName { get; set; }
        public string Message => $"Welcome to {SectionName} section. This feature is under development.";

    }
}
