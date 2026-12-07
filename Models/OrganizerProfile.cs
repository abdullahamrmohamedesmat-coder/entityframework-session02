using System;
using System.Collections.Generic;
using System.Text;

namespace EFF_Core_session_2.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string? Bio { get; set; }

        public string? WebsiteUrl { get; set; }

        public string? LogoUrl { get; set; }


        public int organizerId { get; set; }
        public Organizer Organizer { get; set; }


    }
}
