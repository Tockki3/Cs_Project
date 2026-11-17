using System;
using System.Collections.Generic;
using System.Text;

namespace DeskTama
{
    internal class PetStatus
    {
        int hunger = 50;
        int maxHunger = 100;
        int fun = 50;
        int maxFun = 100;
        int durty = 50;
        int maxDurty = 100;
        int happy = 50;
        int maxHappy = 100;
        int age;
        int eveStep;
        PetStatus()
        {
            hunger = Math.Clamp(hunger, 0, maxHunger);
            fun = Math.Clamp(fun, 0, maxFun);
            durty = Math.Clamp(durty, 0, maxDurty);
            happy = Math.Clamp(happy, 0, maxHappy);
        }
        void feed()
        {
            if(hunger < 20)
            {
                hunger += 20;
                happy += 15;
            }else if(hunger >=20 && hunger < 60)
            {
                hunger += 20;
                happy += 5;
            }else if(hunger >= 60 && hunger < 80)
            {
                hunger += 20;
            }else if(hunger >= 80)
            {
                happy -= 10;
            }
        }
        void play()
        {

        }
        void wash()
        {

        }
    }
}
