using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFF_Core_session_2.Models
{
    public class Event
    {
        public int Id { get; set; }
        public  string  title { get; set; }

        public string description  { get; set; }
        public DateTime  startDate { get; set; }

        
        public DateTime? endDate { get; set; }

        public int numOfattendees { get; set; }


        public int organizerId { get; set; }
        public Organizer organizer { get; set; }
    }
}
