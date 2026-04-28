using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_3_25.Data
{
    public class PeopleDB
    {
        private readonly string _connectionString;

        public PeopleDB(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddPeople(List<Person> people)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO People (FirstName, LastName, Age)
                                VALUES(@firstName, @lastName, @age)
                                SELECT SCOPE_IDENTITY()";
            connection.Open();
            foreach (var person in people)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@firstName", person.FirstName);
                cmd.Parameters.AddWithValue("@lastName", person.LastName);
                cmd.Parameters.AddWithValue("@age", person.Age);
                person.Id = (int)(decimal)cmd.ExecuteScalar();
            }
            connection.Close();
        }

        public List<Person> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM People";
            connection.Open();
            var reader = cmd.ExecuteReader();
            var people = new List<Person>();
            while (reader.Read())
            {
                people.Add(new Person
                {
                    Id = (int)reader["Id"],
                    FirstName = (string)reader["FirstName"],
                    LastName = (string)reader["LastName"],
                    Age = (int)reader["Age"]
                });
            }
            connection.Close();
            return people;
        }

        public void DeletePeople(List<int> ids)
        {
            using var connection = new SqlConnection(_connectionString);
            List<string> parameters = new List<string>();
            for(int i = 0; i < ids.Count; i++)
            {
                parameters.Add($"@id{i}");
            }            
            string sql = $"DELETE FROM People WHERE Id IN ({string.Join(",", parameters)})";
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            for (int i = 0; i < ids.Count; i++)
            {
                cmd.Parameters.AddWithValue($"@id{i}", ids[i]);
            }
            connection.Open();
            cmd.ExecuteNonQuery();
            connection.Close();
        }
    }
}
