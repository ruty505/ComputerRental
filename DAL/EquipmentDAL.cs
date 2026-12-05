using System;
using System.Collections.Generic;
using System.Linq;
using Entities;

namespace DAL
{
    public class EquipmentDAL
    {
        public List<Equipment>? GetAll()
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Equipments.ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Equipment? GetById(int id)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    return context.Equipments.Find(id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Equipment? Add(Equipment newEquipment)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    context.Equipments.Add(newEquipment);
                    context.SaveChanges();
                    return newEquipment;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool Update(int id, Equipment updatedEquipment)
        {
            try
            {
                using (MyDbContext context = new MyDbContext())
                {
                    Equipment? existingEquipment = context.Equipments.Find(id);
                    if (existingEquipment == null)
                    {
                        return false;
                    }

                    existingEquipment.Name = updatedEquipment.Name;
                    existingEquipment.Category = updatedEquipment.Category;
                    existingEquipment.DailyPrice = updatedEquipment.DailyPrice;
                    existingEquipment.IsAvailable = updatedEquipment.IsAvailable;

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
                    Equipment? equipment = context.Equipments.Find(id);
                    if (equipment == null)
                    {
                        return false;
                    }

                    context.Equipments.Remove(equipment);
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