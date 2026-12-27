using System;
using UnityEngine;

namespace PokemonGame
{
    public class DamageReductionBerry : Berry, DamageModifier
    {
        private readonly float reductionPercentage;
        private readonly PokemonType protectedType;

        /*
            Crea una bacca che riduce i danni del tipo indicato secondo la percentuale specificata.
        */
        public DamageReductionBerry(int id, string name, string description, TriggerTiming triggerTiming,
                                    float reductionPercentage, PokemonType protectedType)
            : base(id, name, description, triggerTiming)
        {
            // scritto così scarta anche NaN
            if (!(reductionPercentage >= 0f && reductionPercentage <= 100f))
            {
                throw new ArgumentException("Damage reduction percentage must be between 0 and 100.");
            }

            this.reductionPercentage = reductionPercentage;
            this.protectedType = protectedType;
        }

        /*
            Comunica che la bacca ha ridotto il danno del tipo protetto.
        */
        private void ActivationNotification(Pokemon target)
        {
            Debug.Log($"{GetName()} reduced the power of {protectedType.GetName()} type moves on {target.GetName()}");
        }

        /*
            La bacca funziona solo da assegnata e contro una mossa del tipo protetto.
        */
        public override bool ValidateExcecuteConditions(Pokemon target, Field field, bool isAssigned = false)
        {
            ActionUser currentAction = field.GetCurrentAction();
            return isAssigned && currentAction != null
                && currentAction.targetPokemon == target
                && currentAction.action is Move move
                && move.GetType().GetCode() == protectedType.GetCode();
        }

        /*
            Il danno è già stato ridotto da ModifyIncomingDamage: qui conferma solo l'attivazione.
        */
        public override bool Effect(Pokemon target, Field field, bool isAssigned = false)
        {
            return ValidateExcecuteConditions(target, field, isAssigned);
        }

        /*
            Riduce il danno in ingresso e segnala se la riduzione è stata applicata.
        */
        public bool ModifyIncomingDamage(ref int damage, Pokemon target, Field field)
        {
            if (!ValidateExcecuteConditions(target, field, true)) return false;

            ActivationNotification(target);
            double multiplier = (100.0 - reductionPercentage) / 100.0;
            damage = (int)Math.Round(damage * multiplier, MidpointRounding.AwayFromZero);
            return true;
        }
    }
}
