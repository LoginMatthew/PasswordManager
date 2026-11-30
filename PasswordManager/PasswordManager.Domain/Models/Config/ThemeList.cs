using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Domain.Models.Config
{
    public class ThemeList : ObservableCollection<string>
    {
        public ThemeList() : base(new[] { "orange", "blue", "purple", "green", "dark" }) { }
    }
}
