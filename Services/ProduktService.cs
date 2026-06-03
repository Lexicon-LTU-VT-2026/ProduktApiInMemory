using ProduktApiInMemory.Models;

namespace ProduktApiInMemory.Services
{
    public class ProduktService
    {
        private readonly List<Produkt> _produkter;
        private int _nästaId = 1;

        public ProduktService()
        {
            // Starta med några testprodukter
            _produkter = new List<Produkt>
        {
            new Produkt { Id = _nästaId++, Namn = "Tangentbord", Pris = 499.99m, ILager = true },
            new Produkt { Id = _nästaId++, Namn = "Mus", Pris = 199.99m, ILager = true },
            new Produkt { Id = _nästaId++, Namn = "Skärm", Pris = 1499.99m, ILager = false }
        };
        }

        public List<Produkt> GetAll()
        {
            return _produkter;
        }

        public Produkt? GetById(int id)
        {
            return _produkter.FirstOrDefault(p => p.Id == id);
        }

        public Produkt Create(Produkt produkt)
        {
            produkt.Id = _nästaId++;
            _produkter.Add(produkt);
            return produkt;
        }

        public bool Update(int id, Produkt produkt)
        {
            var befintlig = _produkter.FirstOrDefault(p => p.Id == id);
            if (befintlig == null)
                return false;

            befintlig.Namn = produkt.Namn;
            befintlig.Pris = produkt.Pris;
            befintlig.ILager = produkt.ILager;

            return true;
        }

        public bool Delete(int id)
        {
            var produkt = _produkter.FirstOrDefault(p => p.Id == id);
            if (produkt == null)
                return false;

            _produkter.Remove(produkt);
            return true;
        }
    }
}
