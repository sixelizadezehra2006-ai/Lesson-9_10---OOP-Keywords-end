using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class PetShop
        {
            public List<Animal> Animals { get; set; }

            public PetShop()
            {
                Animals = new List<Animal>();
            }

            public void AddAnimal(Animal animal)
            {
                Animals.Add(animal);
            }

            public void RemoveByNickname(string nickname)
            {
                Animal found = null;
                foreach (var animal in Animals)
                {
                    if (animal.Nickname.ToLower() == nickname.ToLower())
                    {
                        found = animal;
                        break;
                    }
                }

                if (found != null)
                {
                    Animals.Remove(found);
                    Console.WriteLine($"{nickname} adlı heyvan mağazadan silindi.");
                }
                else
                {
                    Console.WriteLine($"{nickname} adlı heyvan tapılmadı!");
                }
            }

            public void ShowAllAnimals()
            {
                if (Animals.Count == 0)
                {
                    Console.WriteLine("Mağazada heç bir heyvan yoxdur.");
                    return;
                }

                Console.WriteLine("\n--- Mağazadakı Heyvanlar ---");
                for (int i = 0; i < Animals.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    Animals[i].ShowInfo();
                }
            }

            public void ShowShopStatistics()
            {
                double totalPrice = 0;
                int totalMeals = 0;

                foreach (var animal in Animals)
                {
                    totalPrice += animal.Price;
                    totalMeals += animal.MealQuantity;
                }

                Console.WriteLine("\n=====================================");
                Console.WriteLine($"   MAĞAZA ÜMUMİ STATİSTİKASI");
                Console.WriteLine($" Toplam Heyvan Sayı: {Animals.Count}");
                Console.WriteLine($" Yedizdirilən Ümumi Yemək Sayı: {totalMeals}");
                Console.WriteLine($" Mağazadakı Heyvanların Ümumi Dəyəri: {totalPrice} AZN");
                Console.WriteLine("=====================================");
            }
        }
    
}
