using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceManger.Entities
{
public  class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndTime { get; set; }

        public    string   Location { get; set; } = null!;

        public ICollection<Session> Sessions { get; set; } = new List<Session>();


    }
}
