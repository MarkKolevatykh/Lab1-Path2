using PhoneBook;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBookCopy.Open
{
    class DeserializeBin : IOpen
    {
        public void OpenForAdd(ref List<Note> notes, string fileName)
        {
            List<Note> _notes = OpenForCreate(fileName);
            
            foreach (Note _note in _notes)
            {
                if (notes.Find((note) => note.Equals(_note)) == null)
                    notes.Add(_note);
            }
        }

        public List<Note> OpenForCreate(string fileName)
        {
            List<Note> notes;
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate))
            {
                notes = (List<Note>)(formatter.Deserialize(fs));
            }
            return notes;
        }
    }
}