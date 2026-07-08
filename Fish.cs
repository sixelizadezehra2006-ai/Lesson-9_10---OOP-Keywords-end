using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_9_10___OOP__Keywords
{
    
        public class Fish : Animal
        {
            public Fish(string nickname, int age, string gender, double price)
                : base(nickname, age, gender, price, "Fish") { }

            public override void Sleep()
            {
                Energy = 100;
                Console.WriteLine($"{Nickname} gözləri açıq şəkildə suyun dibində yatdı...");
            }
        }
    
}
