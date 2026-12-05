using System;
using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class RentalDAL
    {
        public List<Rental>? GetAll()
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Rentals.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Rental? GetById(int id)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Rentals.Find(id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Rental? Add(Rental newRental)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    context.Rentals.Add(newRental);
                    context.SaveChanges();
                    return newRental;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool Update(int id, Rental updatedRental)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    Rental? existingRental = context.Rentals.Find(id);
                    if (existingRental == null)
                    {
                        return false;
                    }

                    existingRental.ClientId = updatedRental.ClientId;
                    existingRental.EquipmentId = updatedRental.EquipmentId;
                    existingRental.StartDate = updatedRental.StartDate;
                    existingRental.EndDate = updatedRental.EndDate;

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
                    Rental? rental = context.Rentals.Find(id);
                    if (rental == null)
                    {
                        return false;
                    }

                    context.Rentals.Remove(rental);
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