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
using PhoneBookCopy.Save;
using PhoneBookCopy.Open;
using System.Xml.Serialization;

namespace PhoneBook
{
    public partial class MainForm : Form
    {
        ISave saveBehavior;
        IOpen openBehavior;

        [XmlElement("Notes")]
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

        private void SaveToFile(string fileName)
        {
            string extension = Path.GetExtension(fileName);

            if (extension == ".txt")
                saveBehavior = new SaveTxt();
            else if (extension == ".xml")
                saveBehavior = new SerializeXml();
            else if (extension == ".dat")
                saveBehavior = new SerializeBin();
            else if (extension == ".json")
                saveBehavior = new SerializeJson();
            else
                throw new FormatException("Неизвестный тип файла " + fileName);

            saveBehavior.Save(PhoneNote, fileName);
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
        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fileName = openFileDialog1.FileName;
            DialogResult dialogResult = MessageBox.Show("Создать новый список (Да) или добавить данные из файла (Нет)?", "Открытие файла", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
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
            }
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(openFileDialog1.FileName);

                if (extension == ".txt")
                    openBehavior = new OpenTxt();
                else if (extension == ".xml")
                    openBehavior = new DeserializeXml();
                else if (extension == ".dat")
                    openBehavior = new DeserializeBin();
                else if (extension == ".json")
                    openBehavior = new DeserializeJson();
                else
                    throw new FormatException("Неизвестный тип файла " + openFileDialog1.FileName);

                if (dialogResult == DialogResult.Yes)
                {
                    PhoneNote = openBehavior.OpenForCreate(openFileDialog1.FileName);

                    if (PhoneNote.Count == 0)
                        current = -1;
                    else
                    {
                        current = 0;
                        UpdateLastPhoneNotes();
                    }
                }
                else if (dialogResult == DialogResult.No)
                {
                    openBehavior.OpenForAdd(ref PhoneNote, openFileDialog1.FileName);
                    openFileDialog1.FileName = fileName;

                    current = PhoneNote.Count - 1;
                }
                PrintELement();
            }
        }
        private void CopyList(ref List<Note> firstList, ref List<Note> secondList)
        {
            foreach (Note note in firstList)
                secondList.Add(note);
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

        private void IsSaveChanges(string filename)
        {
            if (MessageBox.Show("Сохранить изменения?", "Телефонный справочник", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SaveToFile(filename);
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
