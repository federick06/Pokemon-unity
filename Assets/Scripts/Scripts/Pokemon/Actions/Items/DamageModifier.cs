namespace PokemonGame
{
    // interfaccia per gli item che modificano i danni
    public interface DamageModifier
    {
        bool ModifyIncomingDamage(ref int damage, Pokemon target, Field field);
    }
}
