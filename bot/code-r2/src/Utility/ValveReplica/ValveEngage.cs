using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Spec 5 (n8 13:03; 6882 UnderFire 0x807b30, AttackPosition 0x827aa0) and spec 4 rules 10 / 15 (n8 13:02; DEFEND_BASE
// 0x81c350, ATTACK_ENEMY gate 0x81bad0). Re-implemented from the descriptions only; no code copied.
// Valve has NO fight scoring: the HP retreat (spec 2), the under-fire / tower fallback to the lane stand, and an engage
// at weapon range with a random lateral offset. StandPoint and SafeSpot are spec 3 (host delegates here).
// Every input carries a fair-information tag (n1's ruling): ValveFairInfo.Tags.
public enum ValveInfo { Own, Public, OwnTeam, TeamSight, Omniscient, Unknown }
public readonly record struct ValveInfoTag(string Input,ValveInfo Valve,ValveInfo Replica,string Note);
public static class ValveFairInfo
{
    public static readonly IReadOnlyList<ValveInfoTag> Tags=new ValveInfoTag[]
    {
        new("UnderFire.recentDamage",ValveInfo.Own,ValveInfo.Own,"damage the bot itself took"),
        new("UnderFire.damageMemory(attackerClass)",ValveInfo.Own,ValveInfo.Own,"who hit me: the victim always sees its damage source class"),
        new("AttackPosition.towerDangerRange",ValveInfo.Public,ValveInfo.Public,"structure positions and ranges are map knowledge"),
        new("AttackPosition.threatDirection d",ValveInfo.Unknown,ValveInfo.TeamSight,"sampler 0x80b9e0 undecoded; replica forms d from team-visible threats only"),
        new("AttackPosition.enemy E",ValveInfo.TeamSight,ValveInfo.TeamSight,"the current enemy comes from targeting, which is sight-gated"),
        new("AttackPosition.weaponRange",ValveInfo.Own,ValveInfo.Own,"own weapon"),
        new("DefendBase.enemyUnitsNear(base,2000)",ValveInfo.Omniscient,ValveInfo.TeamSight,"Valve walks the whole entity list (OMNISCIENT); the replica counts only units our team (heroes, troopers, STRUCTURES) can see"),
        new("DefendBaseFair.admittedEnemies",ValveInfo.Omniscient,ValveInfo.TeamSight,"n4 ValveObjectives.DefendBaseFair: only admitted (team-seen) units"),
        new("DefendBaseFair.ownStructureHpLoss",ValveInfo.Unknown,ValveInfo.OwnTeam,"our own structures' HP loss (HUD fact, BASE_UNDER_ATTACK); Valve's use of it is not decoded"),
        new("Attack.laneFront F",ValveInfo.OwnTeam,ValveInfo.OwnTeam,"our own wave's front"),
        new("Attack.basePoint B",ValveInfo.Public,ValveInfo.Public,"map knowledge"),
        new("Attack.npcValidity/phase/hostile",ValveInfo.Unknown,ValveInfo.Unknown,"undecoded tests; null fails closed"),
    };
}
public readonly record struct ValveDamageMemory(int AttackerClass,float Damage);
public static class ValveUnderFire
{
    public static readonly int[] HeavyClasses={5,29,31}; // Classify ids (names unresolved; read as structure / boss)
    // True when recent damage > 10% of CURRENT health, or remembered heavy-class damage > 5% of current health.
    public static bool Test(float recentDamage,IReadOnlyList<ValveDamageMemory> memory,float health)
    {
        if(recentDamage>.1f*health)return true;
        float sum=0;foreach(var m in memory)if(Array.IndexOf(HeavyClasses,m.AttackerClass)>=0)sum+=m.Damage;
        return health>0?sum*100f/health>5f:sum>0;
    }
}
public readonly record struct ValveTower(Vector3 Position,float DangerRange);
public readonly record struct ValveEngageInput(Vector3 Bot,Vector3 Enemy,int EnemyClass,bool? EnemyPassesNpcTest,Vector3? ThreatDirection,
    bool UnderFire,IReadOnlyList<ValveTower> Towers,float? WeaponRange);
public readonly record struct ValveEngageResult(Vector3 Point,string Branch);
public static class ValveAttackPosition
{
    static float D2(Vector3 a,Vector3 b){float x=a.X-b.X,y=a.Y-b.Y;return MathF.Sqrt(x*x+y*y);}
    static Vector3 Jitter(Vector3 e,float r,IValveRandom rng)=>new(e.X+rng.Float(-r,r),e.Y+rng.Float(-r,r),e.Z);
    public static ValveEngageResult Decide(ValveDifficulty d,in ValveEngageInput x,IValveRandom rng,Func<Vector3> standPoint,Func<Vector3,Vector3> safeSpot)
    {
        // 1. Special targets by Classify id (no SafeSpot pass in the description).
        if(x.EnemyClass==8&&d.FightMidboss==true)return new(Jitter(x.Enemy,256,rng),"Class8Midboss");
        if(x.EnemyClass==28)return new(Jitter(x.Enemy,128,rng),"Class28");
        if(x.EnemyClass==31)return new(Jitter(x.Enemy,512,rng),"Class31");
        // 2. General case. Drop back to the lane stand when under fire, inside a scaled tower danger range, or E fails the NPC test.
        if(x.UnderFire)return new(standPoint(),"DropUnderFire");
        foreach(var t in x.Towers)if(D2(x.Bot,t.Position)<t.DangerRange*d.SafetyDistanceAwayFromTowerRange)return new(standPoint(),"DropTowerRange");
        if(x.EnemyPassesNpcTest is null)return new(standPoint(),"DropNpcTestUnknown"); // fail closed
        if(x.EnemyPassesNpcTest==false)return new(standPoint(),"DropNpcTest");
        if(x.ThreatDirection is not{} dir||dir.LengthSquared()<1e-6f)return new(standPoint(),"DropThreatDirectionUnknown"); // fail closed
        dir=Vector3.Normalize(dir);
        // Engage: weapon range from E along d; no weapon -> a small step (own position + 0.9 d).
        bool weapon=x.WeaponRange is{} r0&&float.IsFinite(r0)&&r0>0;
        var b=weapon?x.Enemy-dir*x.WeaponRange!.Value:x.Bot+dir*.9f;
        var side=new Vector3(dir.Y,-dir.X,0);
        if(side.LengthSquared()>1e-6f)b+=Vector3.Normalize(side)*rng.Float(-d.EngagePlayerSideDist,d.EngagePlayerSideDist);
        return new(safeSpot(b),weapon?"Engage":"EngageNoWeapon");
    }
}
// Spec 4 rule 10 (DEFEND_BASE). Valve: any alive enemy unit within 2000 u (2-D) of our base point; pick the nearest
// (Valve's ranking key is not fully decoded). FAIR replica (default): only units our team can see count.
public readonly record struct ValveEnemyUnit(Vector3 Position,bool Alive,bool? SeenByTeam);
public readonly record struct ValveDefendBaseResult(bool Fires,ValveEnemyUnit? Target,int UnseenIgnored);
public static class ValveDefendBase
{
    public const float Radius=2000; // brain +0xcbc (constructor)
    public static ValveDefendBaseResult Test(Vector3 basePoint,IReadOnlyList<ValveEnemyUnit> units,bool valveOmniscient=false)
    {
        ValveEnemyUnit? best=null;float bd=float.MaxValue;int unseen=0;
        foreach(var u in units)
        {
            if(!u.Alive)continue;
            float dx=u.Position.X-basePoint.X,dy=u.Position.Y-basePoint.Y,dist=MathF.Sqrt(dx*dx+dy*dy);
            if(!(dist<Radius))continue;
            if(!valveOmniscient&&u.SeenByTeam!=true){unseen++;continue;}
            if(dist<bd){bd=dist;best=u;}
        }
        return new(best is not null,best,unseen);
    }
}
// Spec 4 rule 15 (ATTACK_ENEMY gate). Attack the current enemy unless it is more than 1200 u past our wave front on
// the enemy's side. Undecoded tests (NPC validity, game phase, hostility) are nullable: null -> Unknown (fail closed).
// PhaseBlocks = 0xa378d0, CORRECTED by n8 13:30 to the TRAINING / tutorial-mode test: false in every match (n2 13:31).
public readonly record struct ValveAttackGateInput(bool HasEnemy,bool EnemyAlive,bool EnemyIsPlayer,bool? EnemyPassesNpcTest,bool? PhaseBlocks,
    bool? Hostile,Vector3 Enemy,Vector3 BasePoint,Vector3? LaneFront);
public static class ValveAttackGate
{
    public const float FrontLeash=1200; // brain +0xcb8 (constructor)
    static float D2(Vector3 a,Vector3 b){float x=a.X-b.X,y=a.Y-b.Y;return MathF.Sqrt(x*x+y*y);}
    public static bool? Test(in ValveAttackGateInput x)
    {
        if(!x.HasEnemy||!x.EnemyAlive)return false;
        if(!x.EnemyIsPlayer){if(x.EnemyPassesNpcTest is null)return null;if(x.EnemyPassesNpcTest==false)return false;}
        if(x.PhaseBlocks is null)return null;if(x.PhaseBlocks==true)return false;
        if(x.Hostile is null)return null;if(x.Hostile==false)return false;
        if(x.LaneFront is{} f&&D2(f,x.Enemy)>FrontLeash&&D2(x.Enemy,x.BasePoint)>D2(f,x.BasePoint))return false; // beyond our front: no chase
        return true;
    }
}
