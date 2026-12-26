using UnityEngine;

namespace PokemonGame
{
    public enum AfterUsePolicy
    {
        CONSUME,
        KEEP
    };
    public abstract class ItemInterface : BattleAction
    {
        private string name;
        private string description;
        private bool isAssignable;
        private AfterUsePolicy afterUsePolicy;

        protected int id;

        public ItemInterface(int id, string name, string description, bool isAssignable = false, TriggerTiming triggerTiming = default, AfterUsePolicy afterUsePolicy = AfterUsePolicy.CONSUME) : base(triggerTiming)
        {
            this.id = id;
            this.name = name;
            this.description = description;
            this.isAssignable = isAssignable;
            this.afterUsePolicy = afterUsePolicy;
        }

        public override int GetOrderGroup() { return 1; }
        public int GetId() { return this.id; }
        public string GetName() { return this.name; }
        public string GetDescription() { return this.description; }
        public bool GetIsAssignable() { return this.isAssignable; }
        public bool OnEvent(Pokemon owner, Pokemon other, BattleEvent battleEvent, Field field)
        {
            return Core.ApplyTrigger(
            GetTriggerTiming(), battleEvent.timing, () => {
                bool shouldExecute = true;
                if (battleEvent.damage.HasValue && this is DamageModifier damageModifier)
                {
                    int damage = battleEvent.damage.Value;
                    shouldExecute = damageModifier.ModifyIncomingDamage(ref damage, owner, field);
                    battleEvent.damage = damage; // riscrive nell'evento il danno modificato
                }

                if (shouldExecute)
                {
                    Trainer ownerTrainer = owner.GetTrainer();
                    if (ownerTrainer == null)
                    {
                        throw new System.InvalidOperationException("An assigned item owner must have a trainer");
                    }
                    Execute(ownerTrainer, owner, other, field);
                }
            });
        }

        /*
           Applica l'effetto specifico dell'oggetto al bersaglio.
       */
        public abstract bool Effect(Pokemon target, Field field, bool isAssigned = false);

        public abstract bool ValidateExcecuteConditions(Pokemon target, Field field, bool isAssigned = false);

        public override void Execute(Trainer trainer, Pokemon userPokemon, Pokemon _p,
                                Field field)
        {
            bool result = Effect(userPokemon, field, false);
            if (result)
            {
                AfterUse(() => { trainer.ConsumeItem(id); });
            }
            Debug.Log($"{trainer.GetName()} used {name} on {userPokemon.GetName()} {(result ? " successfully!" : " but it failed!")} ");
        }

        /*
            Applica la politica di consumo dopo l'uso dell'oggetto.
        */
        public void AfterUse(System.Action consume)
        {
            if (afterUsePolicy == AfterUsePolicy.CONSUME)
            {
                consume();
            }
        }
    }
}
