using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class Cat : Animal
        {
            public Cat(string nickname, int age, string gender, double price)
                : base(nickname, age, gender, price, "Cat") { }

            public override void Play()
            {
                Console.WriteLine("Miyauu! Pişik ip yumağı ilə oynayır...");
                base.Play();
            }
        }
    
}
