using PhoneBook;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PhoneBookCopy.Save
{
    class SerializeXml : ISave
    {
        public void Save(List<Note> notes, string fileName)
        {
            XmlSerializer writer = new XmlSerializer(typeof(List<Note>));
            FileStream file = File.Create(fileName);
            writer.Serialize(file, notes);
            file.Close();
        }
    }
}
