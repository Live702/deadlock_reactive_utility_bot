namespace MetaBot.Model;
public sealed record HeroConserveFixture(uint HeroId,string Label,IReadOnlySet<int> CampConserveSlots,IReadOnlySet<int> ProbeCastSlots);
public static class AbilityConservation
{
    // Slot 3 is excluded: no claim that a passive can be activated. Expand per hero only after SME input.
    public static readonly HeroConserveFixture Infernus=new(1,"developer Infernus fixture; pending SME",new HashSet<int>{4},new HashSet<int>{1,4});
    public static HeroConserveFixture? ForHero(uint heroId)=>heroId==Infernus.HeroId?Infernus:null;
    public static bool Allows(HeroConserveFixture? fixture,int signatureSlot,string targetClass)
        =>fixture!=null && fixture.ProbeCastSlots.Contains(signatureSlot) &&
            (targetClass=="EnemyHero" || targetClass=="NeutralUnit" && !fixture.CampConserveSlots.Contains(signatureSlot));
}
