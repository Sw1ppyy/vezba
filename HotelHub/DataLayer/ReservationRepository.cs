using Entities;
using Microsoft.Data.SqlClient;

namespace DataLayer
{
    public class ReservationRepository
    {
        public List<Reservation> GetAll()
        {
            List<Reservation> lista = new List<Reservation>();
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Reservations ORDER BY CheckIn";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Reservation r = new Reservation();
                    r.IdReservation = sqlDataReader.GetInt32(0);
                    r.Guest = sqlDataReader.GetString(1);
                    r.RoomType = sqlDataReader.GetString(2);
                    r.CheckIn = sqlDataReader.GetDateTime(3);
                    r.Nights = sqlDataReader.GetInt32(4);
                    r.PricePerNight = sqlDataReader.GetDecimal(5);
                    lista.Add(r);
                }
            }
            return lista;
        }

        public bool Insert(Reservation r)
        {
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText =
                    "INSERT INTO Reservations(Guest, RoomType, CheckIn, Nights, PricePerNight) " +
                    "VALUES(@Guest, @RoomType, @CheckIn, @Nights, @PricePerNight)";
                sqlCommand.Parameters.AddWithValue("@Guest", r.Guest ?? "");
                sqlCommand.Parameters.AddWithValue("@RoomType", r.RoomType ?? "");
                sqlCommand.Parameters.AddWithValue("@CheckIn", r.CheckIn);
                sqlCommand.Parameters.AddWithValue("@Nights", r.Nights);
                sqlCommand.Parameters.AddWithValue("@PricePerNight", r.PricePerNight);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

        public bool Delete(int idReservation)
        {
            string cs = ConnectionBase.ConnectionString;
            using (SqlConnection sqlConnection = new SqlConnection(cs))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Reservations WHERE IdReservation = @IdReservation";
                sqlCommand.Parameters.AddWithValue("@IdReservation", idReservation);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }
    }
}
