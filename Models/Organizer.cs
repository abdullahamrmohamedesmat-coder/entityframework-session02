using Azure.Core.Pipeline;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using System.Text;

namespace EFF_Core_session_2.Models
{
    [Table(name:"EventOrganizers")]
    public class Organizer
    {

        [Column(name:"organName")]
        [Required]
        [MaxLength(100)]
        public string  organName{ get; set; }

        [Column(name:"companyName")]
        [MaxLength(150)]
        public String?  companyName { get; set; }


        public bool IsVerified { get; set; }

        public OrganizerProfile? Profile { get; set; }

        public  ICollection<Event> events { get; set; } = new HashSet<Event>();


    }
}
