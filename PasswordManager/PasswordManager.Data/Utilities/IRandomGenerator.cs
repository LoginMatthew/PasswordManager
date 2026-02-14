using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Data.Utilities
{
    public interface IRandomGenerator
    {
        string GenerateLetters(int generatedLengthSize);
    }
}
