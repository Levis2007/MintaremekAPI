namespace MintaremekAPI.Models
{
    public class KikuldetesDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Celja { get; set; } = null!;
        public DateTime Kezdes { get; set; }
        public DateTime Befejezes { get; set; }
    }
}
