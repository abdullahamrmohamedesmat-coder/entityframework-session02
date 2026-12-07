using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFF_Core_session_2.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public string BadgeNumber { get; set; } = string.Empty;
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; } = BadgeTier.Standard;

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = null!;

    }
}
