using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceManger.Entities
{
  public  class Speaker : Person
    {
        public string? Bio { get; set; }
        public string? Website { get; set; }


        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
