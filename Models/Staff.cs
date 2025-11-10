using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinalLabWeb.Attributes; // <-- matches your project namespace

namespace FinalLabWeb.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Column("StaffId")]
        [Required]
        public string StaffId { get; set; }

        [Column("StaffName")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Column("Email")]
        [Required]
        [EmailCheck(@"^\S+@\S+\.\S+$")]    
        public string Email { get; set; }

        [Column("PhoneNumber")]
        [Required]
        [PhoneCheck(@"^\+[0-9]{2}[0-9]{6,}$")]
        public string Phone { get; set; }

        [Column("StartingDate")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Column("PhotoPath")]
        public string? PhotoPath { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
