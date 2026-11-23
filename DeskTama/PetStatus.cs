using System;
using System.Collections.Generic;
using System.Text;

namespace DeskTama
{
    internal class PetStatus
    {
        public int Hunger { get; private set; } = 50;
        public int MaxHunger { get; private set; } = 100;
        public int Fun { get; private set; } = 50;
        public int MaxFun { get; private set; } = 100;
        public int Clean { get; private set; } = 50;
        public int MaxClean { get; private set; } = 100;
        public int Happy { get; private set; } = 50;
        public int MaxHappy { get; private set; } = 100;
        public int Age;
        public int EveStep;

        private void ClampStats()
        {
            Hunger = Math.Clamp(Hunger, 0, MaxHunger);
            Fun = Math.Clamp(Fun, 0, MaxFun);
            Clean = Math.Clamp(Clean, 0, MaxClean);
            Happy = Math.Clamp(Happy, 0, MaxHappy);
        }
        public void feed()
        {
            if (Hunger < 20)
            {
                Hunger += 20;
                Happy += 15;
            }
            else if (Hunger < 60)
            {
                Hunger += 20;
                Happy += 5;
            }
            else if (Hunger < 80)
            {
                Hunger += 20;
            }
            else
            {
                Happy -= 10;
            }
            ClampStats();
        }
        public void play()
        {
            if (Fun < 20)
            {
                Fun += 20;
                Happy += 15;
            }
            else if (Fun < 60)
            {
                Fun += 20;
                Happy += 5;
            }
            else if (Fun < 80)
            {
                Fun += 20;
            }
            ClampStats();
        }
        public void wash()
        {
            if (Clean < 20)
            {
                Clean += 20;
                Happy += 15;
            }
            else if (Clean < 60)
            {
                Clean += 20;
                Happy += 5;
            }
            else if (Clean < 100)
            {
                Clean += 20;
            }
            ClampStats();
        }
    }
}