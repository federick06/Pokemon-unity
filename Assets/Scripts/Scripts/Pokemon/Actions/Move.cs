using System.Linq;
using UnityEngine;
namespace PokemonGame
{
    public enum MoveTipology
    {
        SPECIAL,
        PHISCAL
    };

    public class Move : BattleAction
    {
        public delegate void AfterAttackCallback(Pokemon user, Pokemon target, Field field);


        private readonly PokemonType type;
        private readonly MoveTipology tipology;
        private readonly int power;
        private readonly string name;
        private readonly int accuracy;
        private readonly int priority;
        private readonly AfterAttackCallback afterAttack = null;

        /*
            Comunica al giocatore il risultato dell'efficacia della mossa.
        */
        public void ActivationNotification(Pokemon target, double effectiveness)
        {
            if (effectiveness == 0.0)
            {
                Debug.Log($"It doesn't affect {target.GetName()}...");
            }
            else if (effectiveness > 1.0)
            {
                Debug.Log("It's super effective!");
            }
            else if (effectiveness < 1.0)
            {
                Debug.Log("It was not very effective.");
            }
        }

        public Move(string name, PokemonType type, MoveTipology tipology,
               int power, int accuracy, AfterAttackCallback afterAttack = null, int priority = 0) : base()
        {
            this.name = name;
            this.type = type;
            this.tipology = tipology;
            this.power = power;
            this.accuracy = accuracy;
            this.afterAttack = afterAttack;
            this.priority = priority;
        }

        public string GetName() { return name; }

        public new PokemonType GetType() { return type; }

        public int GetPower() { return power; }

        public int GetAccuracy() { return accuracy; }
        public override int GetOrderGroup() { return 0; }

        public override int GetPriority() { return priority; }

        public bool GetIsStab(PokemonType[] userTypes)
        {
            return userTypes.Any((PokemonType type) => type.GetCode() == this.type.GetCode());
        }

        public double EvaluateTypeEffectiveness(PokemonType[] userTypes, PokemonType[] targetTypes, Field context)
        {
            double effectiveness = 1.0;

            foreach (PokemonType targetType in targetTypes)
            {
                if (targetType.GetWeaknesses().Contains(type.GetCode())) effectiveness *= 2;
                if (targetType.GetImmunities().Contains(type.GetCode())) effectiveness *= 0;
                if (targetType.GetStrengths().Contains(type.GetCode())) effectiveness /= 2.0;
            }

            return effectiveness;
        }

        public int CalculateDamage(Pokemon user, Pokemon target, Field context)
        {

            PokemonType[] userTypes = user.GetTypes();
            PokemonType[] targetTypes = target.GetTypes();
            int attackerPower = 0;
            int defenderPower = 0;
            double attackerPowerMultiplier = 1.0;
            double defenderPowerMultiplier = 1.0;
            switch (tipology)
            {
                case MoveTipology.SPECIAL:
                    attackerPower = user.GetSpecialAttack();
                    defenderPower = target.GetSpecialDefense();
                    attackerPowerMultiplier = user.GetStatStagesMultiplier(BattleStat.SpecialAttack);
                    defenderPowerMultiplier = target.GetStatStagesMultiplier(BattleStat.SpecialDefense);
                    break;
                case MoveTipology.PHISCAL:
                    attackerPower = user.GetAttack();
                    defenderPower = target.GetDefense();
                    attackerPowerMultiplier = user.GetStatStagesMultiplier(BattleStat.Attack);
                    defenderPowerMultiplier = target.GetStatStagesMultiplier(BattleStat.Defense);

                    break;
                default:
                    attackerPower = 0;
                    attackerPowerMultiplier = 0;
                    defenderPowerMultiplier = 0;
                    break;
            }

            double effectiveness = EvaluateTypeEffectiveness(userTypes, targetTypes, context);
            bool sameType = GetIsStab(userTypes);
            ActivationNotification(context.GetCurrentAction().targetPokemon, effectiveness);
            if (effectiveness == 0.0)
            {
                return 0;
            }
            double damage = (power / 10.0 + attackerPower * attackerPowerMultiplier) *
                            (sameType ? 2 : 1) * effectiveness;
            double defenseReduction =
                Mathf.Clamp((float)(defenderPower * defenderPowerMultiplier / 100.0), (float)0.0, (float)1.0);
            damage *= 1.0 - defenseReduction;
            return (int)damage;
        }



        /*
           Esegue la mossa e gestisce gli effetti degli oggetti attivati durante l'attacco.
        */
        public override void Execute(Trainer trainer, Pokemon userPokemon, Pokemon targetPokemon, Field field)
        {
            var beforePlayer = new BattleEvent(TriggerTiming.BEFORE_PLAYER_MOVE, userPokemon, targetPokemon, false, this);
            var beforeOpponent = new BattleEvent(TriggerTiming.BEFORE_OPPONENT_MOVE, userPokemon, targetPokemon, false, this);
            field.DispatchEvent(beforePlayer);
            field.DispatchEvent(beforeOpponent);

            // gli effetti scrivono canceled nell'evento, quindi va riletto da lì
            if (beforePlayer.canceled == true || beforeOpponent.canceled == true)
                return;

            bool hit = userPokemon.Attack(targetPokemon, this, field);
            if (hit)
                afterAttack?.Invoke(userPokemon, targetPokemon, field);

            field.DispatchEvent(new BattleEvent(TriggerTiming.AFTER_PLAYER_MOVE, userPokemon, targetPokemon, null, this));
            field.DispatchEvent(new BattleEvent(TriggerTiming.AFTER_OPPONENT_MOVE, userPokemon, targetPokemon, null, this));
        }

    }
}
