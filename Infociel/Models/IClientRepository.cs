using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
// data access layer
namespace Infociel.Models
{
    public interface IClientRepository
    {
       
        void Add(ClientModel clientModel);
        void Edit(ClientModel clientModel);
        void Remove(int id);
        ClientModel GetById(int id);
        IEnumerable<ClientModel> GetByAll();
        void RemoveMultiple(IEnumerable<int> enumerable);
    }
}
