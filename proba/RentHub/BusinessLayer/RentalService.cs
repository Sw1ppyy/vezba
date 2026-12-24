using DataLayer;
using Entities;

namespace BusinessLayer
{
    public class RentalService
    {
        private const int DiscountFrom = 7;          // popust važi od ove vrednosti naviše
        private const decimal DiscountRate = 0.10m;  // 10% popusta

        private readonly RentalRepository _repository;

        public RentalService(RentalRepository repository)
        {
            _repository = repository;
        }

        public List<Rental> GetAll()
        {
            return _repository.GetAll();
        }

        // ukupno za jedan red: Days x PricePerDay, uz popust 10% kada je Days najmanje 7
        public decimal CalculateTotal(Rental r)
        {
            decimal total = (decimal)r.Days * (decimal)r.PricePerDay;
            if (r.Days >= DiscountFrom)
                total = total - total * DiscountRate;
            return total;
        }

        // zbir za sve redove, koristi istu formulu
        public decimal CalculateRevenue(List<Rental> lista)
        {
            decimal sum = 0;
            foreach (Rental r in lista)
                sum += CalculateTotal(r);
            return sum;
        }

        // pre upisa proverava podatke; neispravan zapis ne stiže do baze
        public bool Add(Rental r)
        {
            Validate(r);
            return _repository.Insert(r);
        }

        public bool Delete(int idRental)
        {
            return _repository.Delete(idRental);
        }

        private void Validate(Rental r)
        {
            if (string.IsNullOrWhiteSpace(r.Customer))
                throw new ArgumentException("Kupac je obavezan");
            if (string.IsNullOrWhiteSpace(r.CarModel))
                throw new ArgumentException("Automobil je obavezan");
            if (r.Days < 1)
                throw new ArgumentException("Broj dana mora biti najmanje 1");
            if (r.PricePerDay <= 0)
                throw new ArgumentException("Cena po danu mora biti veća od nule");
        }
    }
}
