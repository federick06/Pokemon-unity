namespace PokemonGame
{
    public abstract class BattleAction
    {
        private readonly TriggerTiming triggerTiming;

        protected BattleAction(TriggerTiming triggerTiming = default)
        {
            this.triggerTiming = triggerTiming;
        }

        public abstract int GetOrderGroup();
        public virtual int GetPriority() { return 0; }
        public virtual TriggerTiming GetTriggerTiming() { return triggerTiming; }

        public abstract void Execute(Trainer trainer, Pokemon user,
                                     Pokemon target, Field field);

        public void Execute(ActionUser actionUser, Field field)
        {
            field.SetCurrentAction(actionUser);
            Execute(actionUser.trainer, actionUser.userPokemon,
                    actionUser.targetPokemon, field);
        }
    }
}

