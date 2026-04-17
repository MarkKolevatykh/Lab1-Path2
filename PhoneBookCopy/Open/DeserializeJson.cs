using PhoneBook;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PhoneBookCopy.Open
{
    internal class DeserializeJson : IOpen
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

            string json = File.ReadAllText(fileName);
            notes = JsonConvert.DeserializeObject<List<Note>>(json);
            return notes;
        }
    }
}
