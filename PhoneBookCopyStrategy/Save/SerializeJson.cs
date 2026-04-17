using PhoneBook;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PhoneBookCopy.Save
{
    internal class SerializeJson : ISave
    {
        public void Save(List<Note> notes, string fileName)
        {
            string json = JsonConvert.SerializeObject(notes, Formatting.Indented);
            File.WriteAllText(fileName, json);
        }
    }
}
