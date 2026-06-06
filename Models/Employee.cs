using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeDataManagement.Models
{
    public class Employee
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column(TypeName = "varchar(255)")]
        public required string EncryptedNIK { get; set; }

        [Column(TypeName = "varchar(64)")]
        public required string HashedNIK { get; set; }

        public required string FullName { get; set; }

        [Column(TypeName = "varchar(100)")]
        public required string Gender { get; set; }

        public DateOnly BirthDate { get; set; }

        [Column(TypeName = "varchar(500)")]
        public required string Address { get; set; }

        [Column(TypeName = "varchar(255)")]
        public required string Nationality { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime UpdateAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }
    }
}