using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DisasterAlleviationFoundationApp.Models
{
    public class Volunteer
    {
        [Key]
        [ForeignKey("User")]
        public int UserID { get; set; }
        [ForeignKey("ReliefProject")]
        public int ProjectID { get; set; }
        public string Role { get; set; }
        [DataType("Join Date")]
        public DateTime JoinDate { get; set; }
    }
}

