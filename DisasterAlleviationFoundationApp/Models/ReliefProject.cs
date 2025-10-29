using System.ComponentModel.DataAnnotations;

namespace DisasterAlleviationFoundationApp.Models
{
    public class ReliefProject
    {
        [Key]
        public int ProjectID { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        [DataType("Start Date")]
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
    }
}
