using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Transactions;

namespace PeopleManagement.Models
{
    [Table("Accounts")] // Maps this class to the "Accounts" table
    public class Account
    {
        [Key]
        [Column("code")] // Maps to the "code" column
        public int Code { get; set; }

        [Required]
        [Column("person_code")] // Maps to the "person_code" foreign key column
        public int PersonCode { get; set; }

        [Required]
        [Column("account_number")]
        [StringLength(50)]
        public string AccountNumber { get; set; }

        [Required]
        [Column("outstanding_balance", TypeName = "money")] // Maps to the "outstanding_balance" column with type "money"
        public decimal OutstandingBalance { get; set; }

        //add the AccountStatus property per the requirements, even though it's not in the initial database schema
        [Required]
        [StringLength(10)]
        public string AccountStatus { get; set; }

        // Navigation property: Links back to the Person who owns this account
        [ForeignKey("PersonCode")]
        public virtual Person Person { get; set; }

        // Navigation property: An account can have many transactions
        public virtual ICollection<Transaction> Transactions { get; set; }
    }
}