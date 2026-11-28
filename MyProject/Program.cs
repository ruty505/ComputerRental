using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MyProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //חיבור למסד הנתונים
            using (var context = new MyDbContext())
            {
                // יצירת פריט ציוד חדש
                var newComputer = new Equipment
                {
                    Name = "מחשב נייד לנובו",
                    Category = "מחשבים",
                    DailyPrice = 150.0,
                    IsAvailable = true
                };

                // הוספת הפריט לטבלה ושמירה סופית במסד הנתונים
                context.Equipments.Add(newComputer);
                context.SaveChanges();

                MyDbContext context1 = new MyDbContext();

                context1.Database.EnsureCreated();

                Console.WriteLine("Created !");



               
        }
            //CRUD - create read update delete

            bool deleteEquipment(int num)
            {
                try
                {
                    using (MyDbContext context = new MyDbContext())
                    {
                        Equipment equipmentToDelete = context.Equipments.Find(num);
                        if (equipmentToDelete != null)
                        {
                            context.Equipments.Remove(equipmentToDelete);
                            context.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return false;
                }

            }
            bool createEquipment(Equipment equipment)
            {
                try
                {
                    using (MyDbContext context = new MyDbContext())
                    {
                        context.Equipments.Add(equipment);
                        context.SaveChanges();

                    }
                    return true;

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return false;
                }

            }
            bool updateEquipment(Equipment equipment)
            {
                try
                {
                    using (MyDbContext context = new MyDbContext())
                    {
                        //update:
                        context.Equipments.Attach(equipment);
                        context.Entry(equipment).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                    return true;

                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return false;
                }

            }
            List<Equipment> GetAllEquipment()
            {
                try
                {
                    using MyDbContext context = new MyDbContext();
                    //read:
                    List<Equipment> listOfEquipmen = context.Equipments.ToList();
                    Console.WriteLine($"There are {listOfEquipmen.Count} in the database");
                    Console.WriteLine(listOfEquipmen);
                    return listOfEquipmen;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                    return null;
                }

            }
        }
    }
}
