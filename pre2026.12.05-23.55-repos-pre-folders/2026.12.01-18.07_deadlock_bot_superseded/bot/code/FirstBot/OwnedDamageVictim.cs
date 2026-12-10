using DeadworksManaged.Api;
// ModifierEvent.Damage.Victim is a plain CBaseEntity wrapper. CLR subclass identity
// is not native pawn identity. The owned registry supplies the full packed handle.
internal static class OwnedDamageVictim
{
    internal static bool Matches(uint owned,CBaseEntity? victim)
        =>owned is not (0 or uint.MaxValue)&&victim is not null&&victim.EntityHandle==owned;
}
