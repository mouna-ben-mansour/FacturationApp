using BCrypt.Net;
using Infociel.Models;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Infociel.Repositories
{
    public class ClientRepository : RepositoryBase, IClientRepository
    {
        public void Add(ClientModel clientModel)
        {
            using (var connection = GetConnection())
            using (var command = new MySqlCommand())
            {
                connection.Open();
                command.Connection = connection;

                command.CommandText = @"
            INSERT INTO janna_dg_clients 
                (client_code, libelle, adresse_1, adresse_codepostal, adresse_ville, siret, telephone, portable, representant_id, modification_par)
            VALUES 
                (@client_code, @libelle, @adresse_1, @adresse_codepostal, @adresse_ville, @siret, @telephone, @portable, @representant_id, @modification_par);SELECT LAST_INSERT_ID();";

                command.Parameters.AddWithValue("@client_code", clientModel.ClientCode ?? "");
                command.Parameters.AddWithValue("@libelle", clientModel.Libelle ?? "");
                command.Parameters.AddWithValue("@adresse_1", clientModel.Address ?? "");
                command.Parameters.AddWithValue("@adresse_codepostal", clientModel.ZipCode ?? "");
                command.Parameters.AddWithValue("@adresse_ville", clientModel.City ?? "");
                command.Parameters.AddWithValue("@siret", clientModel.Siret ?? "");
                command.Parameters.AddWithValue("@telephone", clientModel.Telephone ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@portable", clientModel.Phone ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@representant_id", clientModel.Representative ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@modification_par", clientModel.Modifiedby ?? (object)DBNull.Value);

                var insertedId = Convert.ToInt32(command.ExecuteScalar());
                clientModel.ClientId = insertedId;
            }

            Console.WriteLine("✅ Client inserted successfully.");
        }



        public void Edit(ClientModel clientModel)
        {
            if (clientModel == null)
                throw new ArgumentNullException(nameof(clientModel));

            using (var connection = GetConnection())
            using (var command = new MySqlCommand())
            {
                connection.Open();
                command.Connection = connection;

                command.CommandText = @"
            UPDATE janna_dg_clients
            SET 
                client_code = @client_code,
                libelle = @libelle,
                adresse_1 = @adresse_1,
                adresse_codepostal = @adresse_codepostal,
                adresse_ville = @adresse_ville,
                siret = @siret,
                telephone = @telephone,
                portable = @portable
            WHERE client_id = @client_id";

                command.Parameters.AddWithValue("@client_id", clientModel.ClientId);
                command.Parameters.AddWithValue("@client_code", clientModel.ClientCode ?? "");
                command.Parameters.AddWithValue("@libelle", clientModel.Libelle ?? "");
                command.Parameters.AddWithValue("@adresse_1", clientModel.Address ?? "");
                command.Parameters.AddWithValue("@adresse_codepostal", clientModel.ZipCode ?? "");
                command.Parameters.AddWithValue("@adresse_ville", clientModel.City ?? "");
                command.Parameters.AddWithValue("@siret", clientModel.Siret ?? "");
                command.Parameters.AddWithValue("@telephone", clientModel.Telephone ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@portable", clientModel.Phone ?? (object)DBNull.Value);

                var rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected == 0)
                    throw new InvalidOperationException("No client was updated. Check if client_id exists.");
            }

            Console.WriteLine("✅ Client updated successfully.");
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
                            ClientId = reader["client_id"] != DBNull.Value ? Convert.ToInt32(reader["client_id"]) : 0,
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

        public void Remove(int clientId)
        {
            using var connection = GetConnection();
            using var command = new MySqlCommand();
            command.Connection = connection;

            try
            {
                connection.Open();

                // Optional: Check if client exists first
                command.CommandText = "SELECT COUNT(*) FROM janna_dg_clients WHERE client_id = @client_id";
                command.Parameters.AddWithValue("@client_id", clientId);
                var exists = Convert.ToInt32(command.ExecuteScalar()) > 0;

                if (!exists)
                    throw new ArgumentException($"Client with ID {clientId} does not exist.");

                // Now delete the client
                command.Parameters.Clear();
                command.CommandText = "DELETE FROM janna_dg_clients WHERE client_id = @client_id";
                command.Parameters.AddWithValue("@client_id", clientId);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected == 0)
                    throw new InvalidOperationException($"Failed to delete client with ID {clientId}.");
            }
            catch (MySqlException ex)
            {
                // Log and rethrow database-related errors
                Console.WriteLine($"MySQL error during delete: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during delete: {ex.Message}");
                throw;
            }
        }

        public void Remove(ClientModel client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            Remove(client.ClientId);
        }

        public void RemoveMultiple(IEnumerable<int> clientIds)
        {
            using var connection = GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            using var transaction = connection.BeginTransaction();

            try
            {
                command.Connection = connection;
                command.Transaction = transaction;

                var idsList = clientIds.ToList();
                if (!idsList.Any())
                    return;

                // Build parameterized query
                var parameters = idsList.Select((id, index) => $"@id{index}").ToList();
                command.CommandText = $"DELETE FROM janna_dg_clients WHERE client_id IN ({string.Join(",", parameters)})";

                for (int i = 0; i < idsList.Count; i++)
                {
                    command.Parameters.AddWithValue($"@id{i}", idsList[i]);
                }

                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }



    }
}
