using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M6AssignmentBushstone
{
    public class ContactGroup : List<Contact>
    {
        public string Letter {  get; set; }
        public ContactGroup(string letter, List<Contact> contacts) : base(contacts)
        {
            Letter = letter;
        }
    }
}
