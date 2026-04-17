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
    public partial class SearchPhoneForm : Form
    {
        List<Note> PhoneNote;
        public SearchPhoneForm(List<Note> _PhoneNote)
        {
            InitializeComponent();
            PhoneNote = _PhoneNote;
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            ResultTextBox.Text = "";
            int i = 0;

            foreach (Note MyRecord in PhoneNote)
            {
                if (MyRecord.Phone.Contains(PhoneMaskedTextBox.Text))
                {
                    i++;
                    ResultTextBox.Text = ResultTextBox.Text + i.ToString() + ". " +
                    MyRecord.LastName + " " + MyRecord.Name + " " + MyRecord.Patronymic +
                    ", ул. " + MyRecord.Street + ", д. " + MyRecord.House + ", кв. " +
                    MyRecord.Flat + ", тел. " + MyRecord.Phone + "\r\n";
                }
            }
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
            PhoneMaskedTextBox.Text = "";
        }
    }
}
