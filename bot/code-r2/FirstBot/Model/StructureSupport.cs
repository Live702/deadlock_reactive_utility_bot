using System.Numerics;
namespace MetaBot.Model;
public sealed record StructureSupportTerm(uint? Structure,string? Role,float? Distance,Interval Bonus,string ForceCase,int AlliedMinimum,int AlliedMaximum,int EnemyMinimum,int EnemyMaximum,
    string Authority="USER illustrative guardian30/5, walker50-70/15, laneT3 40/40 percent; developer midpoint walker60, surplus1, radius1200 with linear falloff; not engine multipliers");
public static class StructureSupport
{
    public const float Radius=1200;
    public const int UnmatchedSurplus=1;
    public static StructureSupportTerm Evaluate(PolicyFrame frame,uint target,IReadOnlyDictionary<uint,ArrivalEstimate> arrivals,float horizon)
    {
        var enemy=frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==target);
        if(enemy==null) return new(null,null,null,Interval.Known(0),"unknown target",0,0,0,0);
        var nearest=frame.AdmittedEntities.Where(e=>e.Kind=="Structure" && e.Team==frame.Self.Team && e.Alive==true && e.StructureRole is "guardian" or "walker" or "barrack")
            .Select(e=>(Entity:e,Distance:Vector3.Distance(e.Position,enemy.Position))).Where(e=>e.Distance<=Radius).OrderBy(e=>e.Distance).FirstOrDefault();
        int amin=0,amax=0,emin=0,emax=0;
        var ownArrival=arrivals.GetValueOrDefault(frame.Self.Handle)?.Seconds;
        foreach(var hero in frame.AdmittedEntities.Prepend(frame.Self).Where(e=>(e.Handle==frame.Self.Handle || e.Kind is "EnemyHero" or "AlliedHero") && e.Alive==true))
        {
            var time=arrivals.GetValueOrDefault(hero.Handle)?.Seconds;
            bool certain=hero.Handle==frame.Self.Handle || hero.Handle==target || time!=null && ownArrival!=null && time.Maximum<=ownArrival.Minimum+horizon;
            bool possible=certain || time==null || ownArrival==null || time.Minimum<=ownArrival.Maximum+horizon;
            if(hero.Team==frame.Self.Team){if(certain) amin++;if(possible) amax++;}
            else {if(certain) emin++;if(possible) emax++;}
        }
        if(nearest.Entity==null) return new(null,null,null,Interval.Known(0),"no allied guardian/walker/lane T3 at engagement location",amin,amax,emin,emax);
        float normal=nearest.Entity.StructureRole switch{"guardian"=>.3f,"walker"=>.6f,_=>.4f};
        float reduced=nearest.Entity.StructureRole switch{"guardian"=>.05f,"walker"=>.15f,_=>.4f};
        bool unmatched=emin>=amax+UnmatchedSurplus && emin>=2;
        bool mayDive=emax>=amin+UnmatchedSurplus && emax>=2;
        bool matched=amin==amax && emin==emax && amin==emin;
        float distanceScale=Math.Clamp(1-nearest.Distance/Radius,0,1);
        var bonus=new Interval((unmatched||mayDive?reduced:normal)*distanceScale,(unmatched?reduced:normal)*distanceScale);
        return new(nearest.Entity.Handle,nearest.Entity.StructureRole,nearest.Distance,bonus,
            matched?"matched force; ordinary support retained":unmatched?"unmatched enemy dive":mayDive?"uncertain force; interval spans dive and ordinary":"ordinary support",amin,amax,emin,emax);
    }
}
