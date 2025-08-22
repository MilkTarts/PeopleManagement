using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace PeopleManagement.Models
{
    [Table("Persons")] // Maps this class to the "Persons" table
    public class Person
    {
        [Key] // Specifies this is the primary key
        [Column("code")] // Maps this property to the "code" column
        public int Code { get; set; }

        [Column("name")] // Maps to the "name" column
        [StringLength(50)]
        public string Name { get; set; }

        [Column("surname")] // Maps to the "surname" column
        [StringLength(50)]
        public string Surname { get; set; }

        [Required]
        [Column("id_number")] // Maps to the "id_number" column
        [StringLength(50)]
        public string IdNumber { get; set; }

        // Navigation property: A person can have many accounts
        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}