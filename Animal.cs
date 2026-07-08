using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class Animal
        {
            public string Nickname { get; set; }
            public int Age { get; set; }
            public string Gender { get; set; }
            public int Energy { get; set; }
            public double Price { get; set; }
            public int MealQuantity { get; set; }
            public string Type { get; set; }

            public Animal(string nickname, int age, string gender, double price, string type)
            {
                Nickname = nickname;
                Age = age;
                Gender = gender;
                Price = price;
                Energy = 50;
                MealQuantity = 0;
                Type = type;
            }

            public virtual void Eat()
            {
                Energy += 15;
                if (Energy > 100) Energy = 100;

                MealQuantity++;
                Price += 10;

                Console.WriteLine($"{Nickname} yemək yedi! Enerji: {Energy}, Qiymət: {Price} AZN, Ümumi yeyilən: {MealQuantity}");
            }

            public virtual void Sleep()
            {
                Energy = 100;
                Console.WriteLine($"{Nickname} şirin-şirin yatdı və dincəldi. Enerji: 100%");
            }

            public virtual void Play()
            {
                if (Energy <= 0)
                {
                    Console.WriteLine($"{Nickname}-ın enerjisi yoxdur! Oynaya bilməz, yatmağa gedir...");
                    Sleep();
                    return;
                }

                Energy -= 20;
                Console.WriteLine($"{Nickname} qaçdı, oynadı. Enerji düşdü: {Energy}");

                if (Energy <= 0)
                {
                    Energy = 0;
                    Console.WriteLine($"Diqqət! {Nickname}-ın enerjisi tam bitdi (0)! Avtomatik yatmağa göndərilir...");
                    Sleep();
                }
            }

            public void ShowInfo()
            {
                Console.WriteLine($"[{Type}] Adı: {Nickname} | Yaş: {Age} | Cins: {Gender} | Enerji: {Energy}% | Qiymət: {Price} AZN | Yediyi yemək: {MealQuantity}");
            }
        }
    
}
