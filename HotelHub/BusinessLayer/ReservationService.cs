using DataLayer;
using Entities;

namespace BusinessLayer
{
    public class ReservationService
    {
        private const int DiscountFrom = 5;          // popust važi od ove vrednosti naviše
        private const decimal DiscountRate = 0.15m;  // 15% popusta

        private readonly ReservationRepository _repository;

        public ReservationService(ReservationRepository repository)
        {
            _repository = repository;
        }

        public List<Reservation> GetAll()
        {
            return _repository.GetAll();
        }

        // ukupno za jedan red: Nights x PricePerNight, uz popust 15% kada je Nights najmanje 5
        public decimal CalculateTotal(Reservation r)
        {
            decimal total = (decimal)r.Nights * (decimal)r.PricePerNight;
            if (r.Nights >= DiscountFrom)
                total = total - total * DiscountRate;
            return total;
        }

        // zbir za sve redove, koristi istu formulu
        public decimal CalculateRevenue(List<Reservation> lista)
        {
            decimal sum = 0;
            foreach (Reservation r in lista)
                sum += CalculateTotal(r);
            return sum;
        }

        // pre upisa proverava podatke; neispravan zapis ne stiže do baze
        public bool Add(Reservation r)
        {
            Validate(r);
            return _repository.Insert(r);
        }

        public bool Delete(int idReservation)
        {
            return _repository.Delete(idReservation);
        }

        private void Validate(Reservation r)
        {
            if (string.IsNullOrWhiteSpace(r.Guest))
                throw new ArgumentException("Gost je obavezan");
            if (string.IsNullOrWhiteSpace(r.RoomType))
                throw new ArgumentException("Tip sobe je obavezan");
            if (r.Nights < 1)
                throw new ArgumentException("Broj noćenja mora biti najmanje 1");
            if (r.PricePerNight <= 0)
                throw new ArgumentException("Cena po noćenju mora biti veća od nule");
        }
    }
}
