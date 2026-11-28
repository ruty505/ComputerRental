using System.Collections.Generic;
using DAL;
using Entities;

namespace BL
{
    public class RentalBL
    {
        private readonly RentalDAL rentalDAL = new RentalDAL();

        public List<Rental> GetAll()
        {
            return rentalDAL.GetAll();
        }

        public Rental GetById(int id)
        {
            return rentalDAL.GetById(id);
        }

        public Rental Add(Rental newRental)
        {
            if (newRental == null || newRental.EndDate < newRental.StartDate)
            {
                return null;
            }
            return rentalDAL.Add(newRental);
        }

        public bool Update(int id, Rental updatedRental)
        {
            return rentalDAL.Update(id, updatedRental);
        }

        public bool Delete(int id)
        {
            return rentalDAL.Delete(id);
        }
    }
}