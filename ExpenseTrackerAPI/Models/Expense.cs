using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.Models
{
  
    public class Expense
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        /// <summary>
        /// Id of the expense
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Code of the invoice. It is created using the id, type of expense and date of emission
        /// </summary>
        public required string Code { get; set; }
        /// <summary>
        /// Tax Identification Number - NIF
        /// </summary>
        public int? Tin { get; set; }
        /// <summary>
        /// "Name of the expense" like vodafone net or Componente GLOBALDATA
        /// </summary>
        [Required]
        public required string Title { get; set; }
        /// <summary>
        /// Amount charged or renumerated
        /// </summary>
        [Required]
        public required decimal Amount { get; set; }
        /// <summary>
        /// Type of transaction (Income or Expense)
        /// </summary>
        public TransactionType TransactionType { get; set; }
        /// <summary>
        /// Date when the invoice was emitted
        /// </summary>
        public DateTime? DateOfEmission { get; set; }
        /// <summary>
        /// date of when the expense was created on the database
        /// </summary>
        public DateTime DateOfCreation { get; set; } = DateTime.UtcNow;


        /// <summary>
        /// Id of the wallet where the expense is stored. It is a foreign key with Wallets
        /// </summary>
        public int WalletId { get; set; }
        
        /// <summary>
        /// Type of expense (foreign Key with ExpenseType)
        /// </summary>
        [ForeignKey("ExpenseType")]
        public int? ExpenseTypeId { get; set; }
        public ExpenseType? ExpenseType { get; set; }


        /// <summary>
        /// Wallet this transaction affects
        /// </summary>
        [ForeignKey("Wallet")]
        public int WalletId { get; set; }
        public required Wallet Wallet { get; set; }

    }

    public enum TransactionType
    {
        Income = 0,
        Expense = 1
    }
}
