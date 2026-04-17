using PhoneBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBookCopy.Open
{
    interface IOpen
    {
        List<Note> OpenForCreate(String fileName);
        void OpenForAdd(ref List<Note> notes, String fileName);
    }
}
