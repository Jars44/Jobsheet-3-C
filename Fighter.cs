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
            if (this.Level <= 0)
            {
                Console.WriteLine($"{this.Nama} sudah mati dan tidak bisa menyerang.");
                return;
            }

            int damage = 10 * this.Level;
            Console.WriteLine($"{this.Nama} Menyerang {musuh.Nama} dengan damage {damage}");
            musuh.Health -= damage;
            if (musuh.Health <= 0)
            {
                musuh.Health = 0;
            }

            if (musuh.Health == 0)
            {
                musuh.Level -= 1;
                Console.WriteLine($"{musuh.Nama} kehilangan 1 level! Level sekarang: {musuh.Level}");
                if (musuh.Level <= 0)
                {
                    musuh.Level = 0;
                    Console.WriteLine($"{musuh.Nama} telah mati.");
                }
            }
        }

        public void Heal()
        {
            if (this.Level <= 0)
            {
                Console.WriteLine($"{this.Nama} sudah mati dan tidak bisa menyembuhkan diri.");
                return;
            }

            if (this.Health >= 100)
            {
                Console.WriteLine($"{this.Nama} sudah mencapai health maksimal dan tidak bisa heal.");
                return;
            }

            int healAmount = 5 * this.Level;
            this.Health += healAmount;
            if (this.Health > 100)
            {
                this.Health = 100;
            }
            Console.WriteLine($"{this.Nama} menyembuhkan diri sebanyak {healAmount}.");
        }
    }
}