using PhoneBook;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PhoneBookCopy.Open
{
    class DeserializeXml : IOpen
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
            XmlSerializer reader = new XmlSerializer(typeof(List<Note>));
            StreamReader file = new StreamReader(fileName);

            notes = (List<Note>)reader.Deserialize(file);
            file.Close();
            return notes;
        }
    }
}
