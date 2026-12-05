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
    public class ClientBL
    {
        public bool AddClient(ClientDTO clientDTO)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ClientMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Client entity = mapper.Map<Client>(clientDTO);

            return new DAL.ClientDAL().Add(entity) != null;
        }

        public IEnumerable<ClientDTO> GetAllClients()
        {
            List<Client> entitiesList = new DAL.ClientDAL().GetAll() ?? new List<Client>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ClientMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            var DTOs = entitiesList.Select(a => mapper.Map<ClientDTO>(a));
            return DTOs;
        }

        public ClientDTO? GetClientById(int id)
        {
            Client? entity = new DAL.ClientDAL().GetById(id);
            if (entity == null)
            {
                return null;
            }

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ClientMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            return mapper.Map<ClientDTO>(entity);
        }

        public bool UpdateClient(int id, ClientDTO clientDTO)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ClientMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Client entity = mapper.Map<Client>(clientDTO);

            return new DAL.ClientDAL().Update(id, entity);
        }

        public bool DeleteClient(int id)
        {
            return new DAL.ClientDAL().Delete(id);
        }
    }
}