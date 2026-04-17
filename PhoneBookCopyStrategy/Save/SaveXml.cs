using PhoneBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PhoneBookCopy.Save
{
    class SaveXml : ISave
    {
        public void Save(List<Note> notes, string fileName)
        {
            // создание xml документа со строкой <?xml version="1.0" encoding="utf-8"?>
            XmlTextWriter textWritter = new XmlTextWriter(fileName, Encoding.UTF8);
            textWritter.WriteStartDocument(); // запись заголовка документа
            textWritter.WriteStartElement("Notes"); // создание головы
            textWritter.WriteEndElement(); // закрываем голову
            textWritter.Close(); // закрываем документ

            XmlDocument document = new XmlDocument(); // открываем документ
            document.Load(fileName); // загружаем из xml файла

            int i = 0;
            foreach (Note MyRecord in notes)
            {
                // Создаём XML-запись
                XmlElement element = document.CreateElement("Note");
                document.DocumentElement.AppendChild(element); // указываем родителя
                XmlAttribute attribute = document.CreateAttribute("id"); // создаём аттрибут
                attribute.Value = i.ToString(); // устанавливаем значение аттрибута
                element.Attributes.Append(attribute); // добавляем аттрибут

                XmlNode lastnameElem = document.CreateElement("LastName"); // даём фамилию
                lastnameElem.InnerText = MyRecord.LastName; // и значение
                element.AppendChild(lastnameElem); // и указываем, кому принадлежит

                XmlNode nameElem = document.CreateElement("Name");
                nameElem.InnerText = MyRecord.Name;
                element.AppendChild(nameElem);

                XmlNode patronymicElem = document.CreateElement("Patronymic");
                patronymicElem.InnerText = MyRecord.Patronymic;
                element.AppendChild(patronymicElem);

                XmlNode streetElem = document.CreateElement("Street");
                streetElem.InnerText = MyRecord.Street;
                element.AppendChild(streetElem);

                XmlNode houseElem = document.CreateElement("House");
                houseElem.InnerText = MyRecord.House.ToString();
                element.AppendChild(houseElem);

                XmlNode flatElem = document.CreateElement("Flat");
                flatElem.InnerText = MyRecord.Flat.ToString();
                element.AppendChild(flatElem);

                XmlNode phoneElem = document.CreateElement("Phone");
                phoneElem.InnerText = MyRecord.Phone;
                element.AppendChild(phoneElem);
                i++;
            }

            document.Save(fileName);
        }
    }
}
