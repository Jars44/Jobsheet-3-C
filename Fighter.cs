using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PBO
{
    public class Fighter
    {
        public string Nama;
        public int Health;
        public int Level;

        public void Attack(Fighter musuh)
        {
            Console.WriteLine($"{this.Nama} Menyerang {musuh.Nama}");
            musuh.Health -= 10;
        }

        public void Heal()
        {
            Console.WriteLine($"{this.Nama} Menyembuhkan diri");
            this.Health += 5;
        }
    }
}