using UnityEngine;

namespace PokemonGame
{
    public abstract class Berry : ItemInterface
    {
        /*
            Crea una bacca assegnabile che si attiva nel momento specificato.
        */
        protected Berry(int id, string name, string description, TriggerTiming triggerTiming)
            : base(id, name, description, true, triggerTiming, AfterUsePolicy.CONSUME)
        {
        }

        /*
            Applica l'effetto della bacca. Se ha funzionato, la toglie al Pokémon
            oppure la consuma dall'inventario.
        */
        public override void Execute(Trainer trainer, Pokemon userPokemon, Pokemon targetPokemon, Field field)
        {
            bool isAssigned = userPokemon.GetAssignedItem() == this;
            bool result = Effect(userPokemon, field, isAssigned);

            if (isAssigned)
            {
                // se non si è attivata resta assegnata, così può servire più avanti
                if (result) AfterUse(() => userPokemon.SetAssignedItem(null));
                return;
            }

            if (result) AfterUse(() => trainer.ConsumeItem(id));
            string outcome = result ? "successfully!" : "but it failed!";
            Debug.Log($"{trainer.GetName()} used {GetName()} on {userPokemon.GetName()} {outcome}");
        }
    }
}
