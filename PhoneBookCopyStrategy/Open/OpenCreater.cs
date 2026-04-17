using PhoneBookCopy.Open;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBookCopyStrategy.Open
{
    class OpenCreater
    {
        public static IOpen Create(string fileName)
        {
            string extension = Path.GetExtension(fileName);

            if (extension == ".txt")
                return new OpenTxt();
            else if (extension == ".xml")
                return new DeserializeXml();
            else if (extension == ".dat")
                return new DeserializeBin();
            else if (extension == ".json")
                return new DeserializeJson();
            else
                throw new FormatException("Неизвестный тип файла " + fileName);
        }
    }
}
