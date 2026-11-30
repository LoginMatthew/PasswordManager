using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Domain.Models.Config
{
    public class FileTypeList : ObservableCollection<string>
    {
        //public FileTypeList() : base(new[] { "TXT", "JSON", "XML", "MYSQL", "MSSQL", "MONGODB", "ORACLEDB" }) { }
        public FileTypeList() : base(new[] { "TXT", "JSON", "SQLite" }) { }
    }
}
