using System.Collections.Generic;
using DAL;
using Entities;

namespace BL
{
    public class EquipmentBL
    {
        private readonly EquipmentDAL equipmentDAL = new EquipmentDAL();

        public List<Equipment> GetAll()
        {
            return equipmentDAL.GetAll();
        }

        public Equipment GetById(int id)
        {
            return equipmentDAL.GetById(id);
        }

        public Equipment Add(Equipment newEquipment)
        {
            {            if (newEquipment == null || string.IsNullOrWhiteSpace(newEquipment.Name) || newEquipment.DailyPrice < 0)

                return null;
            }
            return equipmentDAL.Add(newEquipment);
        }

        public bool Update(int id, Equipment updatedEquipment)
        {
            return equipmentDAL.Update(id, updatedEquipment);
        }

        public bool Delete(int id)
        {
            return equipmentDAL.Delete(id);
        }
    }
}