using UnityEngine;

namespace PokemonGame
{
    public class HealingBerry : Berry, HealingItem
    {
        private readonly int healingAmount;
        private readonly float activationThresholdPercentage;

        /*
            Crea una bacca che ripristina salute al raggiungimento della soglia specificata.
        */
        public HealingBerry(int id, string name, string description, TriggerTiming triggerTiming,
                            int healingAmount, float activationThresholdPercentage)
            : base(id, name, description, triggerTiming)
        {
            this.healingAmount = healingAmount;
            this.activationThresholdPercentage = activationThresholdPercentage;
        }

        public int GetHealingAmount() { return healingAmount; }

        /*
            Comunica che la bacca ha ripristinato salute al bersaglio.
        */
        private void ActivationNotification(Pokemon target)
        {
            Debug.Log($"{GetName()} restored some of {target.GetName()}'s HP");
        }

        /*
            Da assegnata si attiva solo sotto la soglia; dall'inventario basta che manchi salute.
        */
        public override bool ValidateExcecuteConditions(Pokemon target, Field field, bool isAssigned = false)
        {
            float threshold = isAssigned ? activationThresholdPercentage / 100f : 1f;
            return target.GetHealth() > 0 && target.GetHealth() < target.GetMaxHealth() * threshold;
        }

        /*
            Ripristina salute al bersaglio se le condizioni della bacca sono soddisfatte.
        */
        public override bool Effect(Pokemon target, Field field, bool isAssigned = false)
        {
            if (!ValidateExcecuteConditions(target, field, isAssigned)) return false;

            ActivationNotification(target);
            target.SetHealth(target.GetHealth() + healingAmount);
            return true;
        }
    }
}
