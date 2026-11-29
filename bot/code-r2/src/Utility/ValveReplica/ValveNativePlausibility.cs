namespace Bot.Utility.ValveReplica;
// PLAUSIBILITY of native field reads (n2 17:29: make a WRONG-OBJECT read fail loudly, as run 150's controller+0x49xx reads
// should have). Each value read at a raw offset must fall in its sane range; otherwise it is DROPPED (null), the reason
// "implausible:<field>=<value>" goes to Errors, and every consumer then treats it as not read (the row contract writes it
// as substitute / unknown, never as native-read).
//   times (GameTime): finite and within [0, now] (+ a small tick tolerance);
//   positions: finite and inside the map extent (an exact zero vector = unset, allowed);
//   pending ability: 0xffff (none) or a slot index 0..63;
//   lane objective: a ValveLaneObjective value 0..8; lanes: 0 (none), 1, 4 or 6; attach state: 0..15;
//   amounts (recent damage): finite, >= 0, < 1e6.
public static class ValveNativePlausibility
{
    public const float TimeTolerance=0.1f,MapHalfExtent=16384,MapHeight=8192;
    public static bool Time(float t,float now)=>float.IsFinite(t)&&float.IsFinite(now)&&t>=0&&t<=now+TimeTolerance;
    public static bool Position(System.Numerics.Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z)
        &&MathF.Abs(v.X)<=MapHalfExtent&&MathF.Abs(v.Y)<=MapHalfExtent&&MathF.Abs(v.Z)<=MapHeight;
    public static bool PendingAbility(int p)=>p==0xffff||p is >=0 and <=63;
    public static bool LaneObjective(int o)=>o is >=0 and <=8;
    public static bool Lane(int l)=>l is 0 or 1 or 4 or 6;
    public static bool AttachState(int s)=>s is >=0 and <=15;
    // A scheduled time (next roll) may be ahead of now: finite, >= 0 and within an hour of now.
    public static bool FutureTime(float t,float now)=>float.IsFinite(t)&&float.IsFinite(now)&&t>=0&&t<=now+3600;
    public static bool Amount(float a)=>float.IsFinite(a)&&a>=0&&a<1e6f;
    // Applies every rule to the fields present; implausible values are nulled and named in Errors.
    public static ValveNativeFields Check(ValveNativeFields f,float now)
    {
        var e=new List<string>(f.Errors);
        T? Keep<T>(T? v,bool ok,string name) where T:struct{if(v is null||ok)return v;e.Add($"implausible:{name}={v}");return null;}
        var r=f with
        {
            TargetSlot=Keep(f.TargetSlot,f.TargetSlot is not{} ts||Position(ts),"targetSlot"),
            PendingAbility=Keep(f.PendingAbility,f.PendingAbility is not{} p||PendingAbility(p),"pendingAbility"),
            LastAbilityTime=Keep(f.LastAbilityTime,f.LastAbilityTime is not{} la||Time(la,now),"lastAbilityTime"),
            ZiplineDamagedTime=Keep(f.ZiplineDamagedTime,f.ZiplineDamagedTime is not{} zd||Time(zd,now),"ziplineDamagedTime"),
            ZiplineAttachState=Keep(f.ZiplineAttachState,f.ZiplineAttachState is not{} za||AttachState(za),"ziplineAttachState"),
            LaneObjective=Keep(f.LaneObjective,f.LaneObjective is not{} lo||LaneObjective(lo),"laneObjective"),
            LastLaneChangeTime=Keep(f.LastLaneChangeTime,f.LastLaneChangeTime is not{} lc||Time(lc,now),"lastLaneChangeTime"),
            WorkingLane=Keep(f.WorkingLane,f.WorkingLane is not{} wl||Lane(wl),"workingLane"),
            AssignedLane=Keep(f.AssignedLane,f.AssignedLane is not{} al||Lane(al),"assignedLane"),
            RecentDamage=Keep(f.RecentDamage,f.RecentDamage is not{} rd||Amount(rd),"recentDamage"),
            NextRollTime=Keep(f.NextRollTime,f.NextRollTime is not{} nr||FutureTime(nr,now),"nextRollTime"),
            TakeoverByte=Keep(f.TakeoverByte,f.TakeoverByte is not{} tb||tb is 0 or 1,"takeover"),
            // gate fields: sane int / counter ranges (a pointer and a handle carry any bits)
            Gate4ac0=Keep(f.Gate4ac0,f.Gate4ac0 is not{} g0||g0>=-1&&g0<1_000_000,"gate4ac0"),Gate4aa8=Keep(f.Gate4aa8,f.Gate4aa8 is not{} g1||g1>=-1&&g1<1_000_000,"gate4aa8"),
            Gate4948=Keep(f.Gate4948,f.Gate4948 is not{} g2||g2>=0&&g2<1_000_000,"gate4948"),
            // the takeover time is only meaningful while taken over; when set it must be a GameTime in [0, now]
            TakeoverTime=Keep(f.TakeoverTime,f.TakeoverTime is not{} tt||f.TakeoverByte!=1||Time(tt,now),"takeoverTime"),
        };
        return r with{Errors=e};
    }
}
