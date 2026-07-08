using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class Dog : Animal
        {
            public Dog(string nickname, int age, string gender, double price)
                : base(nickname, age, gender, price, "Dog") { }

            public override void Play()
            {
                Console.WriteLine("Haf-haf! İt topun arxasınca qaçır...");
                base.Play();
            }
        }
    
}
