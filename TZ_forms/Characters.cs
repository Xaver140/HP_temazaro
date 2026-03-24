using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TZ_forms
{
    public class Character
    {
        public int CharacterId { get; set; }
        public int Index { get; set; }
        public string FullName { get; set; }
        public string Nickname { get; set; }
        public string HogwartsHouse { get; set; }
        public string InterpretedBy { get; set; }
        public string ImageUrl { get; set; }
        public DateTime? Birthdate { get; set; }
        public List<Spell> KnownSpells { get; set; } = new List<Spell>();
        public List<Child> Children { get; set; } = new List<Child>();
    }
}
