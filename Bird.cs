using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class Bird : Animal
        {
            public Bird(string nickname, int age, string gender, double price)
                : base(nickname, age, gender, price, "Bird") { }

            public override void Play()
            {
                Console.WriteLine("Cik-cik! Quş qəfəsdə yellənir...");
                base.Play();
            }
        }
    
}
