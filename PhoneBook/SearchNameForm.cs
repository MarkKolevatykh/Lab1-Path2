using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBook
{
    public partial class SearchNameForm : Form
    {
        List<Note> PhoneNote;
        public SearchNameForm(List<Note> _PhoneNote)
        {
            InitializeComponent();
            PhoneNote = _PhoneNote;
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            // очищаем окно дял вывода результатов
            ResultTextBox.Text = "";
            // количество найденных результатов
            int i = 0;
            // цикл for для каждого элемента списка - foreach
            foreach (Note MyRecord in PhoneNote)
            {
                // если выполняется условие поиска
                if (MyRecord.LastName.Contains(LastNameTextBox.Text) &&
                    MyRecord.Name.Contains(NameTextBox.Text) &&
                    MyRecord.Patronymic.Contains(PatronymicTextBox.Text))
                {
                    // увеличиваем счётчик найденных записей
                    i++;
                    // дописываем элемент и его номер к результату
                    ResultTextBox.Text = ResultTextBox.Text + i.ToString() + ". " +
                    MyRecord.LastName + " " + MyRecord.Name + " " + MyRecord.Patronymic +
                    ", ул. " + MyRecord.Street + ", д. " + MyRecord.House + ", кв. " +
                    MyRecord.Flat + ", тел. " + MyRecord.Phone + "\r\n";
                }
            }
            // если не найдено ни одной записи, выводим сообщение
            if (i == 0)
                ResultTextBox.Text = 
                "Записей, удовлетворяющих поставленным условиям, в списке абонентов нет! ";
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ResultTextBox.Text = "";
            LastNameTextBox.Text = "";
            NameTextBox.Text = "";
            PatronymicTextBox.Text = "";
        }
    }
}
