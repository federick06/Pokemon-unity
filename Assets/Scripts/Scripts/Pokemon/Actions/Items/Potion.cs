using UnityEngine;

namespace PokemonGame
{
    public class Potion : ItemInterface, HealingItem
    {
        private readonly int healingAmount;

        /*
            Crea una pozione che ripristina la quantità di salute specificata.
        */
        public Potion(int id, string name, string description, int healAmount)
            : base(id, name, description)
        {
            this.healingAmount = healAmount;
        }

        public int GetHealingAmount() { return healingAmount; }

        /*
            Comunica che la pozione ha ripristinato salute al bersaglio.
        */
        private void ActivationNotification(Pokemon target, int healed)
        {
            Debug.Log($"{target.GetName()} recovered {healed} HP");
        }

        /*
            Ripristina salute al bersaglio se le condizioni d'uso sono soddisfatte.
        */
        public override bool Effect(Pokemon target, Field field, bool isAssigned = false)
        {
            if (!ValidateExcecuteConditions(target, field, isAssigned)) return false;

            int before = target.GetHealth();
            target.SetHealth(before + healingAmount);
            ActivationNotification(target, target.GetHealth() - before);
            return true;
        }

        /*
            Verifica che il bersaglio sia vivo e abbia salute da recuperare.
        */
        public override bool ValidateExcecuteConditions(Pokemon target, Field field, bool isAssigned = false)
        {
            return target.GetHealth() > 0 && target.GetHealth() < target.GetMaxHealth();
        }
    }
}
