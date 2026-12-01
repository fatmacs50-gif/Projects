using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceManger.Entities
{
   public  class Session
    {

        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public int Room { get; set; }

        //FK
        public int EventId { get; set; }
        public int SpeakerId { get; set; }

        //Navigation Properties
        public Event Event { get; set; } = null!;
        public Speaker Speaker { get; set; } = null!;


        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
