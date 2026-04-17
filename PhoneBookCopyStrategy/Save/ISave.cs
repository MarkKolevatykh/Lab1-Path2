using PhoneBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBookCopy.Save
{
    interface ISave
    {
        void Save(List<Note> notes, String fileName);
    }
}
