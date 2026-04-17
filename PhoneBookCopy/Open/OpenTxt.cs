using PhoneBook;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBookCopy.Open
{
    class OpenTxt : IOpen
    {
        public void OpenForAdd(ref List<Note> notes, string fileName)
        {
            try
            {
                using (StreamReader sr =
                    new StreamReader(fileName))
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

                        Note note = notes.Find(obj => obj.Equals(MyRecord));

                        if (note == null)
                            notes.Add(MyRecord);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("При открытии txt файла произошла ошибка: " + ex.Message);
            }

        }

        public List<Note> OpenForCreate(string fileName)
        {
            try
            {
                using (StreamReader sr =
                    new StreamReader(fileName))
                {
                    List<Note> notes = new List<Note>();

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

                        notes.Add(MyRecord);
                    }
                    return notes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("При открытии txt файла произошла ошибка: " + ex.Message);
                return null;
            }
        }
    }
}
