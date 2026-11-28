using System.Collections.Generic;
using DAL;
using Entities;

namespace BL
{
    public class ClientBL
    {
        private readonly ClientDAL clientDAL = new ClientDAL();

        public List<Client> GetAll()
        {
            return clientDAL.GetAll();
        }

        public Client GetById(int id)
        {
            return clientDAL.GetById(id);
        }

        public Client Add(Client newClient)
        {
            if (newClient == null || string.IsNullOrWhiteSpace(newClient.FirstName))
            {
                return null;
            }
            return clientDAL.Add(newClient);
        }

        public bool Update(int id, Client updatedClient)
        {
            return clientDAL.Update(id, updatedClient);
        }

        public bool Delete(int id)
        {
            return clientDAL.Delete(id);
        }
    }
}