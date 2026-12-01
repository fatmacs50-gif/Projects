using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceManger.Entities
{
public  class Participant : Person
    {
        public string? Company { get; set; }
        public string? JobTitle { get; set; }

        // Navigation Properties
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
