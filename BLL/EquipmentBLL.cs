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
    public class EquipmentBL
    {
        public bool AddEquipment(EquipmentDTO equipmentDTO)
        {
            if (string.IsNullOrWhiteSpace(equipmentDTO.Name) || equipmentDTO.PricePerDay < 0)
            {
                return false;
            }
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EquipmentMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Equipment entity = mapper.Map<Equipment>(equipmentDTO);

            return new DAL.EquipmentDAL().Add(entity) != null;
        }

        public IEnumerable<EquipmentDTO> GetAllEquipments()
        {
            List<Equipment> entitiesList = new DAL.EquipmentDAL().GetAll() ?? new List<Equipment>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EquipmentMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            var DTOs = entitiesList.Select(a => mapper.Map<EquipmentDTO>(a));
            return DTOs;
        }

        public EquipmentDTO? GetEquipmentById(int id)
        {
            Equipment? entity = new DAL.EquipmentDAL().GetById(id);
            if (entity == null)
            {
                return null;
            }

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EquipmentMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            return mapper.Map<EquipmentDTO>(entity);
        }

        public bool UpdateEquipment(int id, EquipmentDTO equipmentDTO)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<EquipmentMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Equipment entity = mapper.Map<Equipment>(equipmentDTO);

            return new DAL.EquipmentDAL().Update(id, entity);
        }

        public bool DeleteEquipment(int id)
        {
            return new DAL.EquipmentDAL().Delete(id);
        }
    }
}