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
    public partial class SearchAddressForm : Form
    {
        List<Note> PhoneNote;
        public SearchAddressForm(List<Note> _PhoneNote)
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
                if (MyRecord.Street.Contains(StreetTextBox.Text) &&
                    MyRecord.House.ToString().Contains(HouseTextBox.Text) &&
                    MyRecord.Flat.ToString().Contains(FlatTextBox.Text))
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
            StreetTextBox.Text = "";
            HouseTextBox.Text = "";
            FlatTextBox.Text = "";

        }
    }
}
