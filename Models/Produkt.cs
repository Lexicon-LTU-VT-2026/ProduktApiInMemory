namespace ProduktApiInMemory.Models
{
    public class Produkt
    {
        public int Id { get; set; }
        public string? Namn { get; set; }
        public decimal Pris { get; set; }
        public bool ILager { get; set; }
    }
}
