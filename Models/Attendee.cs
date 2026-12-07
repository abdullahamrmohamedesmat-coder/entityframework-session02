using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using System.Text;

namespace EFF_Core_session_2.Models
{
    public class Attendee
    {


        [Column(name: "fullName", TypeName = "varchar(150)")]
        [Required]
        [MaxLength(150)]
        public string fullName { get; set; }

        [Required]
        [MaxLength(200)]
        public string email { get; set; }

        [Required]
        [MaxLength(150)]
        public string street { get; set; }

        [Required]
        [MaxLength(100)]
        public string city { get; set; }

        [Required]
        [MaxLength(100)]
        public string country { get; set; }

        [Column(name: "ZipCode", TypeName = "varchar(120)")]
        [Required]
        [MaxLength(120)]
        public string postalCode { get; set; }

        [NotMapped]
        public string FullName => $"{street},{city},{country},{postalCode}";


        public Badge? Badge { get; set; }
       

    }
}
