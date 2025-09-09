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
    public class ClientRepository : RepositoryBase, IClientRepository
    {
        public void Add(ClientModel clientModel)
        {
            throw new NotImplementedException();
        }

       

        public void Edit(ClientModel clientModel)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ClientModel> GetByAll()
        {
            var users = new List<ClientModel>();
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
                        var user = new ClientModel()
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

        public ClientModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
