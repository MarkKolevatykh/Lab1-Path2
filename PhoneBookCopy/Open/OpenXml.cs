using PhoneBook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace PhoneBookCopy.Open
{
    class OpenXml : IOpen
    {
        public void OpenForAdd(ref List<Note> notes, string fileName)
        {
            try
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.Load(fileName);
                XmlElement xRoot = xDoc.DocumentElement;
                foreach (XmlElement xnode in xRoot)
                {
                    Note node = new Note();
                    foreach (XmlNode cnode in xnode.ChildNodes)
                    {
                        if (cnode.Name == "LastName")
                            node.LastName = cnode.InnerText;
                        else if (cnode.Name == "Name")
                            node.Name = cnode.InnerText;
                        else if (cnode.Name == "Patronymic")
                            node.Patronymic = cnode.InnerText;
                        else if (cnode.Name == "Street")
                            node.Street = cnode.InnerText;
                        else if (cnode.Name == "House")
                            node.House = ushort.Parse(cnode.InnerText);
                        else if (cnode.Name == "Flat")
                            node.Flat = ushort.Parse(cnode.InnerText);
                        else
                            node.Phone = cnode.InnerText;
                    }

                    Note note = notes.Find(obj => obj.Equals(node));

                    if (note == null)
                        notes.Add(node);    
                }
            }
            catch (Exception)
            {
                MessageBox.Show("xml файла не существует");
            }

        }

        public List<Note> OpenForCreate(string fileName)
        {
            try
            {
                List<Note> notes = new List<Note>();
                XmlDocument xDoc = new XmlDocument();
                xDoc.Load(fileName);
                XmlElement xRoot = xDoc.DocumentElement;
                foreach (XmlElement xnode in xRoot)
                {
                    Note node = new Note();
                    foreach (XmlNode cnode in xnode.ChildNodes)
                    {
                        if (cnode.Name == "LastName")
                            node.LastName = cnode.InnerText;
                        else if (cnode.Name == "Name")
                            node.Name = cnode.InnerText;
                        else if (cnode.Name == "Patronymic")
                            node.Patronymic = cnode.InnerText;
                        else if (cnode.Name == "Street")
                            node.Street = cnode.InnerText;
                        else if (cnode.Name == "House")
                            node.House = ushort.Parse(cnode.InnerText);
                        else if (cnode.Name == "Flat")
                            node.Flat = ushort.Parse(cnode.InnerText);
                        else
                            node.Phone = cnode.InnerText;
                    }
                    notes.Add(node);
                }
                
                return notes;
            }
            catch (Exception)
            {
                MessageBox.Show("xml файла не существует");
                return null;
            }

        }
    }
}
