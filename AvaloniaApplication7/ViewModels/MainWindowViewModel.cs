using Avalonia.Remote.Protocol;
using Npgsql;
using Npgsql.Internal.Postgres;
using System;
using System.Diagnostics;

namespace AvaloniaApplication7.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=lesson";
        public MainWindowViewModel() 
        {
            using var connection = new NpgsqlConnection(connectionString);

            try 
            {
                connection.Open();
                Debug.WriteLine("Connection удалось");
            }
            catch (NpgsqlException ex)  
            {
                Debug.WriteLine(ex.Message);
            }

            using (connection)
            {

                // SQL-запрос с параметрами
                string sqlInsert = "INSERT INTO users (name, surname, age, email) VALUES (@name, @surname, @age, @email)";

                using (var cmd = new NpgsqlCommand(sqlInsert, connection))
                {
                    // Добавление параметров для защиты от инъекций
                    cmd.Parameters.AddWithValue("name", "Mr");
                    cmd.Parameters.AddWithValue("surname", "Robot");
                    cmd.Parameters.AddWithValue("age", 56);
                    cmd.Parameters.AddWithValue("email", "fsociety@mail.ru");

                    cmd.ExecuteNonQuery(); // Выполнение
                }
            }
            connection.Close();

            using var connectionTwo = new NpgsqlConnection(connectionString);

            try
            {
                connectionTwo.Open();
                Debug.WriteLine("Connection удалось");
            }
            catch (NpgsqlException ex)
            {
                Debug.WriteLine(ex.Message);
            }

            string sql = "SELECT id, name, surname, age, email FROM users";

            using var  command = new NpgsqlCommand(sql, connectionTwo);
            using var reader = command.ExecuteReader();

            while(reader.Read())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                string surname = reader.GetString(2);
                int age = reader.GetInt32(3);
                string email = reader.GetString(4);

                Debug.WriteLine($"{id}. {name} {surname} - {age}; {email}$");
            }

            
        }
    }
}
