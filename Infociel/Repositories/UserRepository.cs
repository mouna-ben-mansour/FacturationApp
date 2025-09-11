using Infociel.Models;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Infociel.Repositories
{
    public class UserRepository : RepositoryBase, IUserRepository
    {
        public void Add(UserModel userModel)
        {
            throw new NotImplementedException();
        }

        public bool AuthenticateUser(NetworkCredential credential)
        {
            bool validUser = false;
            Console.WriteLine("🔍 Authenticating user...");
            Console.WriteLine($"👤 Username: {credential.UserName}");

            using (var connection = GetConnection())
            using (var command = new MySqlCommand())
            {
                connection.Open();
                command.Connection = connection;

                // First, get the hashed password from the database
                command.CommandText = "SELECT Password FROM `c_users` WHERE Username=@username";
                command.Parameters.Add("@username", MySqlDbType.VarChar).Value = credential.UserName;

                var result = command.ExecuteScalar();

                if (result != null)
                {
                    string hashedPassword = result?.ToString() ?? "default";

                    // Verify the plain text password against the hash
                    try
                    {
                        validUser = BCrypt.Net.BCrypt.Verify(credential.Password, hashedPassword);

                        if (validUser)
                        {
                            Console.WriteLine("✅ Authentication successful");
                        }
                        else
                        {
                            Console.WriteLine("❌ Invalid password");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error verifying password: {ex.Message}");
                        validUser = false;
                    }
                }
                else
                {
                    Console.WriteLine("❌ User not found");
                }
            }

            return validUser;
        }

        public void Edit(UserModel userModel)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<UserModel> GetByAll()
        {
            var users = new List<UserModel>();
            using (var connection = GetConnection())
            using (var command = new MySqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = @"
            SELECT u.id, u.first_name, u.last_name, u.email, u.username,
                   u.status, u.connected, u.created,
                   r.id AS role_id, r.name AS role_name
            FROM c_users AS u
            JOIN c_roles AS r ON u.role_id = r.id
            WHERE u.role_id > 0
            ORDER BY u.last_name ASC";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var user = new UserModel()
                        {
                            Id = reader["id"].ToString(),
                            Username = reader["username"].ToString(),
                            Password = string.Empty, // On ne renvoie jamais le password !
                            FirstName = reader["first_name"].ToString(),
                            LastName = reader["last_name"].ToString(),
                            Email = reader["email"].ToString(),
                            Status = reader["status"] != DBNull.Value ? Convert.ToInt32(reader["status"]) : 0,
                            Connected = reader["connected"] != DBNull.Value ? Convert.ToDateTime(reader["connected"]) : (DateTime?)null,
                            Created = reader["created"] != DBNull.Value ? Convert.ToDateTime(reader["created"]) : (DateTime?)null

                        };

                        users.Add(user);
                    }
                }
            }

            return users;
        }

        public UserModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public UserModel GetByUsername(string username)
        {
            UserModel? user = null;
            using (var connection = GetConnection())
            using (var command = new MySqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "select * from  `c_users` where Username=@username";
                command.Parameters.Add("@username", MySqlDbType.VarChar).Value = username;
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new UserModel()
                        {
                            Id = reader["id"].ToString(),
                            Username = reader["username"].ToString(),
                            Password = string.Empty,
                            FirstName = reader["first_name"].ToString(),
                            LastName = reader["last_name"].ToString(),
                            Email = reader["email"].ToString(),
                        };
                    }
                }
            }
            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }

            return user;
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
