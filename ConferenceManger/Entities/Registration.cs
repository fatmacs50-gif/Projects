using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConferenceManger.Entities;
namespace ConferenceManger.Entities
{
    public  class Registration
    {  
        public int ParticipantId { get; set; }
        public int SessionId { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;


        //Foregin key

        public Participant participant { get; set; } = null!;

        public Session session { get; set; } = null!;


        




    }
}
