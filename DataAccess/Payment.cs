using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentService.DataAccess
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long orderId { get; set; }
        public bool status { get; set; }
        public DateTime dateCreate { get; set; }
        public decimal price { get; set; }
    }
}
