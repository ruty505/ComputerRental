using System;
using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class ClientDAL
    {
        public List<Client>? GetAll()
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Clients.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Client? GetById(int id)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Clients.Find(id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Client? Add(Client newClient)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    context.Clients.Add(newClient);
                    context.SaveChanges();
                    return newClient;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool Update(int id, Client updatedClient)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    Client? existingClient = context.Clients.Find(id);
                    if (existingClient == null)
                    {
                        return false;
                    }

                    existingClient.FirstName = updatedClient.FirstName;
                    existingClient.LastName = updatedClient.LastName;
                    existingClient.PhoneNumber = updatedClient.PhoneNumber;

                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    Client? client = context.Clients.Find(id);
                    if (client == null)
                    {
                        return false;
                    }

                    context.Clients.Remove(client);
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}