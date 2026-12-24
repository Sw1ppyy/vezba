using Entities;
using Microsoft.Data.SqlClient;

namespace DataLayer
{
    public class RentalRepository
    {
        public List<Rental> GetAll()
        {
            List<Rental> lista = new List<Rental>();
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Rentals ORDER BY StartDate";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Rental r = new Rental();
                    r.IdRental = sqlDataReader.GetInt32(0);
                    r.Customer = sqlDataReader.GetString(1);
                    r.CarModel = sqlDataReader.GetString(2);
                    r.StartDate = sqlDataReader.GetDateTime(3);
                    r.Days = sqlDataReader.GetInt32(4);
                    r.PricePerDay = sqlDataReader.GetDecimal(5);
                    lista.Add(r);
                }
            }
            return lista;
        }

        public bool Insert(Rental r)
        {
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText =
                    "INSERT INTO Rentals(Customer, CarModel, StartDate, Days, PricePerDay) " +
                    "VALUES(@Customer, @CarModel, @StartDate, @Days, @PricePerDay)";
                sqlCommand.Parameters.AddWithValue("@Customer", r.Customer ?? "");
                sqlCommand.Parameters.AddWithValue("@CarModel", r.CarModel ?? "");
                sqlCommand.Parameters.AddWithValue("@StartDate", r.StartDate);
                sqlCommand.Parameters.AddWithValue("@Days", r.Days);
                sqlCommand.Parameters.AddWithValue("@PricePerDay", r.PricePerDay);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

        public bool Delete(int idRental)
        {
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Rentals WHERE IdRental = @IdRental";
                sqlCommand.Parameters.AddWithValue("@IdRental", idRental);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }
    }
}
