using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBook
{
    public partial class AddForm : Form
    {
        public Note MyRecord;
        public bool isAdded = false;
        public AddForm(Note _MyRecord, AddOrEdit MyType)
        {
            InitializeComponent();
            MyRecord = _MyRecord;
            // если форма открыта для добавления
            if (MyType == AddOrEdit.Add)
            {
                Text = "Добавление элемента";
                AddButton.Text = "Добавить";
            }
            // если форма открыта для изменения записи
            else
            {
                Text = "Изменение абонента";
                AddButton.Text = "Изменить";
                // определяем значение компонентов на форме
                LastNameTextBox.Text = MyRecord.LastName;
                NameTextBox.Text = MyRecord.Name;
                PatronymicTextBox.Text = MyRecord.Patronymic;
                StreetTextBox.Text = MyRecord.Street;
                HouseNumericUpDown.Value = MyRecord.House;
                FlatNumericUpDown.Value = MyRecord.Flat;
                PhoneMaskedTextBox.Text = MyRecord.Phone;
            }

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            // определяем поля записи
            // берём значения из соответсвующих компонентов на форме
            MyRecord.LastName = LastNameTextBox.Text;
            MyRecord.Name = NameTextBox.Text;
            MyRecord.Patronymic = PatronymicTextBox.Text;
            MyRecord.Street = StreetTextBox.Text;
            MyRecord.House = (ushort)HouseNumericUpDown.Value;
            MyRecord.Flat = (ushort)FlatNumericUpDown.Value;
            MyRecord.Phone = PhoneMaskedTextBox.Text;

            isAdded = true;

            // закрываем форму
            Close();
        }

        private void AddForm_Load(object sender, EventArgs e)
        {

        }
    }
}
