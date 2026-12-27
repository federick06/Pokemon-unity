using System;

namespace PokemonGame
{
    public class Item : ItemInterface
    {
        public delegate bool EffectCallback(Pokemon owner, Field field, bool isAssigned);
        public delegate bool ValidationCallback(Pokemon owner, Field field, bool isAssigned);

        private readonly EffectCallback effectCallback;
        private readonly ValidationCallback validationCallback;

        public Item(int id, string name, string description,
             EffectCallback effectCallback, ValidationCallback validationCallback = null,
             bool isAssignable = false, TriggerTiming triggerTiming = default,
             AfterUsePolicy afterUsePolicy = AfterUsePolicy.CONSUME) : base(id, name, description, isAssignable)
        {
            this.effectCallback = effectCallback;
            this.validationCallback = validationCallback;
            if (this.effectCallback == null)
            {
                throw new ArgumentNullException("An item requires an effect callback");
            }
        }

        public override bool Effect(Pokemon target, Field field, bool isAssigned)
        {
            return effectCallback(target, field, isAssigned);
        }

        public override bool ValidateExcecuteConditions(Pokemon target, Field field, bool isAssigned)
        {
            return validationCallback != null || validationCallback(target, field, isAssigned);
        }

    }
}
