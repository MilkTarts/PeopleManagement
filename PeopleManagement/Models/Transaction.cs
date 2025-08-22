using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PeopleManagement.Models
{
    [Table("Transactions")] // Maps this class to the "Transactions" table
    public class Transaction
    {
        [Key]
        [Column("code")]
        public int Code { get; set; }

        [Required]
        [Column("account_code")]
        public int AccountCode { get; set; }

        [Required]
        [Column("transaction_date")]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Column("capture_date")]
        public DateTime CaptureDate { get; set; }

        [Required]
        [Column("amount", TypeName = "money")]
        public decimal Amount { get; set; }

        [Required]
        [Column("description")]
        [StringLength(100)]
        public string Description { get; set; }

        // Navigation property: Links back to the Account for this transaction
        [ForeignKey("AccountCode")]
        public virtual Account Account { get; set; }
    }
}