using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Xml;

namespace PhoneBook
{
    public partial class MainForm : Form
    {
        private List<Note> PhoneNote;
        private List<Note> LastPhoneNote;
        private int current;
        
        public MainForm()
        {
            InitializeComponent();
            PhoneNote = new List<Note>();
            LastPhoneNote = new List<Note>();
            current = -1;
            openFileDialog1.FileName = "";
            saveFileDialog1.FileName = "";
        }

        private void PrintELement()
        {
            if ((current >= 0) && (current < PhoneNote.Count))
            { // если есть что выводить
              // MyRecord - запись списка PhoneNote номер current
                Note MyRecord = PhoneNote[current];
                LastNameTextBox.Text = MyRecord.LastName;
                NameTextBox.Text = MyRecord.Name;
                PatronymicTextBox.Text = MyRecord.Patronymic;
                StreetTextBox.Text = MyRecord.Street;
                HouseNumericUpDown.Value = MyRecord.House;
                FlatNumericUpDown.Value = MyRecord.Flat;
                PhoneMaskedTextBox.Text = MyRecord.Phone;
            }
            else // если current равно -1, т. е. список пуст
            {       // очистить поля формы
                LastNameTextBox.Text = "";
                NameTextBox.Text = "";
                PatronymicTextBox.Text = "";
                StreetTextBox.Text = "";
                HouseNumericUpDown.Value = 1;
                FlatNumericUpDown.Value = 1;
                PhoneMaskedTextBox.Text = "";
            }
            // обновление строки состояния
            NumberToolStripStatusLabel.Text = (current + 1).ToString();
            QuantityToolStripStatusLabel.Text = PhoneNote.Count.ToString();
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // создаём запись - экземпляр класса Note
            Note MyRecord = new Note();

            // создаём экземпляр формы AddForm
            AddForm _AddForm = new AddForm(MyRecord, AddOrEdit.Add);

            // открываем форму для добаления записи
            _AddForm.ShowDialog();

            if (_AddForm.isAdded)
            {
                Note note = PhoneNote.Find(obj => obj.Equals(MyRecord));
                if (note != null)
                {
                    MessageBox.Show("Данный абонент уже существует в телефонной книжке!");
                    return;
                }

                // текущей записью становится последняя
                current = PhoneNote.Count;

                // добавляем к списку PhoneNote новый элемент - запись MyRecord,
                // взятую из формы AddForm
                PhoneNote.Add(_AddForm.MyRecord);

                // выводим текущий элемент
                PrintELement();
            }
        }

        private void PreviousButton_Click(object sender, EventArgs e)
        {
            if (current > 0)
            {
                current--;
                PrintELement();
            }
            else
                MessageBox.Show("Предыдущей записи не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            if (current != -1 && current < PhoneNote.Count - 1)
            {
                current++;
                PrintELement();
            }
            else
                MessageBox.Show("Следующей записи не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void UpdateLastPhoneNotes()
        {
            LastPhoneNote.Clear();
            CopyList(ref PhoneNote, ref LastPhoneNote);
        }

        private void SaveToFile(string filename)
        {
            string extension = Path.GetExtension(filename);

            if (extension == ".txt")
                WriteToTxt(filename);
            else if (extension == ".xml")
                WriteToXml(filename);
        }
        private void WriteToTxt(string filename)
        {
            // используем sw (экземпляр класса StreamWriter),
            // создаём файл с заданным в диалоговом окне именем
            using (StreamWriter sw =
                new StreamWriter(filename))
            {
                foreach (Note MyRecord in PhoneNote)
                {
                    // записываем каждое поле в отдельной строке
                    sw.WriteLine(MyRecord.LastName);
                    sw.WriteLine(MyRecord.Name);
                    sw.WriteLine(MyRecord.Patronymic);
                    sw.WriteLine(MyRecord.Street);
                    sw.WriteLine(MyRecord.House);
                    sw.WriteLine(MyRecord.Flat);
                    sw.WriteLine(MyRecord.Phone);
                }
            }
        }
        private void WriteToXml(string filename)
        {
            // создание xml документа со строкой <?xml version="1.0" encoding="utf-8"?>
            XmlTextWriter textWritter = new XmlTextWriter(filename, Encoding.UTF8);
            textWritter.WriteStartDocument(); // запись заголовка документа
            textWritter.WriteStartElement("Notes"); // создание головы
            textWritter.WriteEndElement(); // закрываем голову
            textWritter.Close(); // закрываем документ

            XmlDocument document = new XmlDocument(); // открываем документ
            document.Load(filename); // загружаем из xml файла

            int i = 0;
            foreach (Note MyRecord in PhoneNote)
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

            document.Save(filename);
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            // если в диалоговом окне нажали ОК
            {
                // обработчик исключительных ситуаций
                try
                {
                    SaveToFile(saveFileDialog1.FileName);
                    UpdateLastPhoneNotes();
                }
                catch (Exception ex) // перехватываем ошибку
                {
                    MessageBox.Show("Не удалось сохранить данные! Ошибка: " + ex.Message);
                }
            }
        }

        private void ReadFromTxt()
        {
            try
            {
                using (StreamReader sr =
                    new StreamReader(openFileDialog1.FileName))
                {
                    // пока не дошли до конца файла
                    while (!sr.EndOfStream)
                    {
                        // выделяем место под запись
                        Note MyRecord = new Note();
                        // считываем значения полей записи из файла
                        MyRecord.LastName = sr.ReadLine();
                        MyRecord.Name = sr.ReadLine();
                        MyRecord.Patronymic = sr.ReadLine();
                        MyRecord.Street = sr.ReadLine();
                        MyRecord.House = ushort.Parse(sr.ReadLine());
                        MyRecord.Flat = ushort.Parse(sr.ReadLine());
                        MyRecord.Phone = sr.ReadLine();
                        PhoneNote.Add(MyRecord);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("При открытии txt файла произошла ошибка: " + ex.Message);
            }

        }
        private void ReadFromXml()
        {
            try
            {
                XmlDocument xDoc = new XmlDocument();
                xDoc.Load(openFileDialog1.FileName);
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
                    PhoneNote.Add(node);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("xml файла не существует");
            }
        }

        private void CopyList(ref List<Note> firstList, ref List<Note> secondList)
        {
            foreach (Note note in firstList)
                secondList.Add(note);
        }
        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fileName = openFileDialog1.FileName;

            if (IsHaveChanges())
            {
                if (MessageBox.Show("Сохранить изменения?", "Телефонный справочник", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (fileName == "")
                        сохранитьToolStripMenuItem_Click(sender, e);
                    else
                    {
                        SaveToFile(fileName);
                        UpdateLastPhoneNotes();
                    }
                }
            }

            if (openFileDialog1.ShowDialog() == 
                DialogResult.OK)
            // если в диалоговом окне нажали ОК
            {
                string extension = Path.GetExtension(openFileDialog1.FileName);

                PhoneNote.Clear();
                if (extension == ".txt")
                    ReadFromTxt();
                else if (extension == ".xml")
                    ReadFromXml();
                else
                    throw new IOException("Ошибка: файла с указанным именем не существует!");

                // если список пуст, то current устанавливаем в -1,
                // иначе текущей является первая с начала запись (номер 0)
                if (PhoneNote.Count == 0)
                    current = -1;
                else
                {
                    current = 0;
                    UpdateLastPhoneNotes();
                }
                    
                PrintELement();
            }
        }

        
        private bool IsHaveChanges()
        {
            if (PhoneNote.Count == LastPhoneNote.Count)
            {
                foreach (Note note in PhoneNote)
                {
                    Note searchingElement = LastPhoneNote.Find(obj => obj.Equals(note));
                    if (searchingElement == null)
                        return true;
                }
                return false;
            }
            return true;
        }

        private void IsSaveChanges(string fileName)
        {
            if (MessageBox.Show("Сохранить изменения?", "Телефонный справочник", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SaveToFile(fileName);
                UpdateLastPhoneNotes();
            }
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsHaveChanges())
                IsSaveChanges(openFileDialog1.FileName);
        }

        private void поискПоФИОToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchNameForm _Search = new SearchNameForm(PhoneNote);
            _Search.ShowDialog();
        }

        private void поискПоАдресуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchAddressForm _Search = new SearchAddressForm(PhoneNote);
            _Search.ShowDialog();
        }

        private void поискПоТелефонуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchPhoneForm _Search = new SearchPhoneForm(PhoneNote);
            _Search.ShowDialog();
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                // создаём запись - экземпляр класса Note
                Note MyRecord = new Note();
                // определяем поля записи
                // (берем значения из соответствующих компонентов на форме)
                MyRecord.LastName = LastNameTextBox.Text;
                MyRecord.Name = NameTextBox.Text;
                MyRecord.Patronymic = PatronymicTextBox.Text;
                MyRecord.Street = StreetTextBox.Text;
                MyRecord.House = (ushort)HouseNumericUpDown.Value;
                MyRecord.Flat = (ushort)FlatNumericUpDown.Value;
                MyRecord.Phone = PhoneMaskedTextBox.Text;
                // создаем экземпляр формы и открываем эту форму
                AddForm _AddForm = new AddForm(MyRecord, AddOrEdit.Edit);
                _AddForm.ShowDialog();
                // изменяем текущую запись
                PhoneNote[current] = _AddForm.MyRecord;
            }
            else
                PrintEmptyPhoneBookMessage();
            PrintELement();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                int _current = current;

                if (current == PhoneNote.Count - 1)
                    current--;
                PhoneNote.RemoveAt(_current);
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void PrintEmptyPhoneBookMessage()
        {
            MessageBox.Show("Справочник пуст!", "Телефонный справочник", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void поВозрастаниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByName());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByName());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByLastName());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByLastName());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPatronymic());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPatronymic());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByStreet());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByStreet());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByHouse());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByHouse());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByFlat());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByFlat());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поВозрастаниюToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPhone());
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void поУбываниюToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            if (PhoneNote.Count > 0)
            {
                PhoneNote.Sort(new CompareByPhone());
                PhoneNote.Reverse();
                current = 0;
                PrintELement();
            }
            else
                PrintEmptyPhoneBookMessage();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
    class CompareByLastName : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.LastName, y.LastName);
        }
        #endregion
    }
    class CompareByFlat : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return x.Flat.CompareTo(y.Flat);
        }
        #endregion
    }
    class CompareByName : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Name, y.Name);
        }
        #endregion
    }
    class CompareByPatronymic : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Patronymic, y.Patronymic);
        }
        #endregion
    }
    class CompareByStreet : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Street, y.Street);
        }
        #endregion
    }
    class CompareByHouse : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return x.House.CompareTo(y.House);
        }
        #endregion
    }
    class CompareByPhone : IComparer<Note>
    {
        #region IComparer<Note> Members
        public int Compare(Note x, Note y)
        {
            return string.Compare(x.Phone, y.Phone);
        }
        #endregion
    }
    

    public enum AddOrEdit
    {
        Add,
        Edit
    }
}
