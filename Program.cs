using Lesson_9_10___OOP__Keywords;
using System;
using System.Collections.Generic;

namespace PetShopSade
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            PetShop myShop = new PetShop();


            myShop.AddAnimal(new Cat("Tom", 2, "Erkək", 150));
            myShop.AddAnimal(new Dog("Baron", 3, "Erkək", 300));
            myShop.AddAnimal(new Bird("Limon", 1, "Dişi", 40));
            myShop.AddAnimal(new Fish("Nemo", 1, "Dişi", 15));

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==== PET SHOP İDARƏETMƏ SİSTEMİ ====");
                Console.WriteLine("1. Bütün heyvanları göstər");
                Console.WriteLine("2. Heyvan seç və əməliyyat et (Oyna, Yemək ver, Yatırt)");
                Console.WriteLine("3. Mağazadan heyvan sil (Ada görə)");
                Console.WriteLine("4. Mağaza ümumi statistikasını gör");
                Console.WriteLine("5. Çıxış");
                Console.Write("Seçiminiz edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        myShop.ShowAllAnimals();
                        break;

                    case "2":
                        myShop.ShowAllAnimals();
                        if (myShop.Animals.Count == 0) break;

                        Console.Write("\nƏməliyyat etmək istədiyiniz heyvanın nömrəsini daxil edin: ");
                        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= myShop.Animals.Count)
                        {
                            Animal selectedAnimal = myShop.Animals[index - 1];

                            Console.WriteLine($"\nSeçildi: {selectedAnimal.Nickname}");
                            Console.WriteLine("1. Yemək ver (Enerji +, Qiymət +, Yemək sayısı +)");
                            Console.WriteLine("2. Oyna (Enerji -, Əgər 0 olsa avtomatik yatar)");
                            Console.WriteLine("3. Yatırt (Enerji 100% olar)");
                            Console.Write("Etmək istədiyiniz əməliyyat: ");

                            string op = Console.ReadLine();
                            if (op == "1") selectedAnimal.Eat();
                            else if (op == "2") selectedAnimal.Play();
                            else if (op == "3") selectedAnimal.Sleep();
                            else Console.WriteLine("Yanlış əməliyyat!");
                        }
                        else
                        {
                            Console.WriteLine("Yanlış nömrə daxil etdiniz!");
                        }
                        break;

                    case "3":
                        Console.Write("Silmək istədiyiniz heyvanın adını (Nickname) yazın: ");
                        string nameToRemove = Console.ReadLine();
                        myShop.RemoveByNickname(nameToRemove);
                        break;

                    case "4":
                        myShop.ShowShopStatistics();
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Proqramdan çıxılır... Uğurlar!");
                        break;

                    default:
                        Console.WriteLine("Yanlış seçim! Yenidən yoxlayın.");
                        break;
                }
            }
        }
    }
}