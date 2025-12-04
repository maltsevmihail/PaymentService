namespace PaymentService.DataAccess
{
    public class Payment
    {
        public int Id { get; set; }
        public bool status { get; set; }
        public DateTime dateCreate { get; set; }
        public decimal price { get; set; }
    }
}
