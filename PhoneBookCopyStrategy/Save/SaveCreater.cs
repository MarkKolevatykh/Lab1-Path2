using PhoneBookCopy.Save;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBookCopyStrategy.Save
{
    class SaveCreater
    {
        public static ISave Create(string fileName)
        {
            string extension = Path.GetExtension(fileName);

            if (extension == ".txt")
                return new SaveTxt();
            else if (extension == ".xml")
                return new SerializeXml();
            else if (extension == ".dat")
                return new SerializeBin();
            else if (extension == ".json")
                return new SerializeJson();
            else
                throw new FormatException("Неизвестный тип файла " + fileName);
        }
    }
}
