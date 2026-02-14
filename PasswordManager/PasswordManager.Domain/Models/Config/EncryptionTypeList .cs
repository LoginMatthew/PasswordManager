using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Domain.Models.Config
{
    public class EncryptionTypeList : ObservableCollection<string>
    {
        //public EncryptionTypeList() : base(new[] { "Hashing", "Symetric AES", "Symetric Rijndael" }) { }
        public EncryptionTypeList() : base(new[] { "Symetric AES", "Symetric Rijndael" }) { }
    }
}
