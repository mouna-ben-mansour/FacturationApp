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
            SELECT c.client_id, c.client_code, c.libelle, c.adresse_1, c.adresse_codepostal,
                   c.adresse_ville, c.siret, c.telephone,c.portable,
                   CONCAT(rep.nom, ' ', rep.prenom) AS representant_fullname, 
                   CONCAT(modif.nom, ' ', modif.prenom) AS modification_par_fullname
            FROM janna_dg_clients AS c
            LEFT JOIN janna_dg_users AS rep ON rep.id = c.representant_id
            LEFT JOIN janna_dg_users AS modif ON modif.id = c.modification_par";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var client = new ClientModel()
                        {
                            ClientId = reader["client_id"]?.ToString(),
                            ClientCode = reader["client_code"]?.ToString(),
                            Libelle = reader["libelle"]?.ToString(),
                            Address = reader["adresse_1"]?.ToString(),
                            ZipCode = reader["adresse_codepostal"]?.ToString(),
                            City = reader["adresse_ville"]?.ToString(),
                            Siret = reader["siret"]?.ToString(),
                            Telephone = reader["telephone"]?.ToString(),
                            Phone = reader["portable"]?.ToString(),
                            Representative = reader["representant_fullname"]?.ToString(),
                            Modifiedby = reader["modification_par_fullname"]?.ToString()

                        };

                        users.Add(client);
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
