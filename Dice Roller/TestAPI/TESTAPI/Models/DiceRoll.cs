namespace TESTAPI.Models
{
    public class DiceRoll
    {
        public int Id { get; set; } // Required for EF to map to your table
        public int Roll1 { get; set; }
        public int Roll2 { get; set; }
        public int Sum { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
