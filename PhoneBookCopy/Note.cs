using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBook
{
    [Serializable]
    public class Note : IEquatable<Note>
    {
        public string LastName { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public string Street { get; set; }
        public ushort House { get; set; } = 1;
        public ushort Flat { get; set; } = 1;
        public string Phone {  get; set; }

        public override bool Equals(object obj)
        {
            return Equals(obj as Note);
        }

        public bool Equals(Note other)
        {
            return !(other is null) &&
                   LastName == other.LastName &&
                   Name == other.Name &&
                   Patronymic == other.Patronymic &&
                   Street == other.Street &&
                   House == other.House &&
                   Flat == other.Flat &&
                   Phone == other.Phone;
        }

        public override int GetHashCode()
        {
            int hashCode = -1239075987;
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LastName);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Patronymic);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Street);
            hashCode = hashCode * -1521134295 + House.GetHashCode();
            hashCode = hashCode * -1521134295 + Flat.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Phone);
            return hashCode;
        }
    }
}
