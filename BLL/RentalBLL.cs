using AutoMapper;
using BL.MappingProfiles;
using DTOs;
using Entities;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class RentalBL
    {
        public bool AddRental(RentalDTO rentalDTO)
        {
            if (rentalDTO.ReturnDate < rentalDTO.StartDate)
            {
                return false;
            }
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RentalMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Rental entity = mapper.Map<Rental>(rentalDTO);

            return new DAL.RentalDAL().Add(entity) != null;
        }

        public IEnumerable<RentalDTO> GetAllRentals()
        {
            List<Rental> entitiesList = new DAL.RentalDAL().GetAll() ?? new List<Rental>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RentalMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            var DTOs = entitiesList.Select(a => mapper.Map<RentalDTO>(a));
            return DTOs;
        }

        public RentalDTO? GetRentalById(int id)
        {
            Rental? entity = new DAL.RentalDAL().GetById(id);
            if (entity == null)
            {
                return null;
            }

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RentalMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            return mapper.Map<RentalDTO>(entity);
        }

        public bool UpdateRental(int id, RentalDTO rentalDTO)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RentalMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Rental entity = mapper.Map<Rental>(rentalDTO);

            return new DAL.RentalDAL().Update(id, entity);
        }

        public bool DeleteRental(int id)
        {
            return new DAL.RentalDAL().Delete(id);
        }
    }
}