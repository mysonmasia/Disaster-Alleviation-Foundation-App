using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DisasterAlleviationFoundationApp.Models
{
    public class Donation
    {
        [Key]   
        public int DonationID { get; set; }
        [ForeignKey("User")]
        public int UserID { get; set; }
        [ForeignKey("ReliefProject")]
        public int ProjectID { get; set; }
        public decimal? Amount { get; set; }
        [DataType("Donation Date")]
        public DateTime DonationDate { get; set; }
    }
}
