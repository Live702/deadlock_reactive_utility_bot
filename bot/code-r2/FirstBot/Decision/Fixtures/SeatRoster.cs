using System.Numerics;
namespace MetaBot.Decision.Fixtures;
public enum SeatRejection : byte { None, UnexpectedSeat, InvalidHandle, InvalidSlot, DuplicatePawn, DuplicateController, DuplicateSlot, OccupiedSeat, ControllerLost, NativeIdentity }
public sealed record SeatBinding(LeashingSeat Seat,uint Pawn,uint Controller,int Slot,uint Generation,bool Initialized,bool Ready,bool Dead=false);
// Stable seats are independent of slot and pawn generation. No native objects/admission may be stored here.
public sealed class SeatRoster(IEnumerable<LeashingSeat> expected)
{
    private readonly HashSet<LeashingSeat> seats=new(expected);
    private readonly Dictionary<LeashingSeat,SeatBinding> bindings=new();private readonly HashSet<uint> initialized=new();
    public int Expected=>seats.Count;public IReadOnlyCollection<SeatBinding> Bindings=>bindings.Values;
    public SeatRejection LastRejection {get;private set;}
    public bool TrySeat(LeashingSeat seat,out SeatBinding binding)=>bindings.TryGetValue(seat,out binding!);
    public bool TryPawn(uint pawn,out SeatBinding binding){binding=bindings.Values.FirstOrDefault(b=>b.Pawn==pawn&&pawn!=0)!;return binding!=null;}
    public bool TryController(uint controller,out SeatBinding binding){binding=bindings.Values.FirstOrDefault(b=>b.Controller==controller&&controller!=0)!;return binding!=null;}
    public void Initialized(uint pawn){if(pawn!=0)initialized.Add(pawn);if(TryPawn(pawn,out var b))bindings[b.Seat]=b with{Initialized=true};}
    public bool Bind(LeashingSeat seat,uint pawn,uint controller,int slot)
    {
        LastRejection=SeatRejection.None;
        bool Fail(SeatRejection reason){LastRejection=reason;return false;}
        if(!seats.Contains(seat))return Fail(SeatRejection.UnexpectedSeat);
        if(pawn==0||controller==0)return Fail(SeatRejection.InvalidHandle);
        if(slot is <0 or >=64)return Fail(SeatRejection.InvalidSlot);
        if(bindings.Values.Any(b=>b.Seat!=seat&&b.Pawn==pawn))return Fail(SeatRejection.DuplicatePawn);
        if(bindings.Values.Any(b=>b.Seat!=seat&&b.Controller==controller))return Fail(SeatRejection.DuplicateController);
        if(bindings.Values.Any(b=>b.Seat!=seat&&b.Controller!=0&&b.Slot==slot))return Fail(SeatRejection.DuplicateSlot);
        bindings.TryGetValue(seat,out var old);
        if(old?.Pawn==pawn&&old.Controller==controller&&old.Slot==slot)return true;
        if(old is{Pawn:not 0})return Fail(SeatRejection.OccupiedSeat);
        if(old!=null&&(old.Controller==0||old.Controller!=controller))return Fail(SeatRejection.ControllerLost);
        bindings[seat]=new(seat,pawn,controller,slot,(old?.Generation??0)+1,initialized.Contains(pawn),false);return true;
    }
    public bool Ready(uint pawn,int team,int lane)
    {
        LastRejection=SeatRejection.None;
        if(!TryPawn(pawn,out var b)){LastRejection=SeatRejection.InvalidHandle;return false;}
        if(team!=b.Seat.Team||lane!=b.Seat.Lane){LastRejection=SeatRejection.NativeIdentity;return false;}
        if(!b.Initialized||b.Dead)return false;bindings[b.Seat]=b with{Ready=true};return true;
    }
    public bool Alive(uint pawn,bool alive)
    {
        if(!TryPawn(pawn,out var b))return false;
        if(!alive){bindings[b.Seat]=b with{Dead=true,Ready=false};return false;}
        if(!b.Dead)return false;
        bindings[b.Seat]=b with{Dead=false,Ready=false,Generation=b.Generation+1};return true;
    }
    public bool RetirePawn(uint pawn)
    {initialized.Remove(pawn);if(!TryPawn(pawn,out var b))return false;bindings[b.Seat]=b with{Pawn=0,Ready=false,Initialized=false,Dead=false};return true;}
    public bool DeleteController(uint controller)
    {if(!TryController(controller,out var b))return false;initialized.Remove(b.Pawn);bindings[b.Seat]=b with{Pawn=0,Controller=0,Slot=-1,Ready=false,Initialized=false};return true;}
    public bool Complete=>bindings.Count==Expected&&bindings.Values.All(b=>b.Ready&&b.Pawn!=0&&b.Controller!=0&&b.Slot is >=0 and <64)&&bindings.Values.Select(b=>b.Pawn).Distinct().Count()==Expected&&bindings.Values.Select(b=>b.Controller).Distinct().Count()==Expected&&bindings.Values.Select(b=>b.Slot).Distinct().Count()==Expected;
}
public static class BirthSeparation
{
    // Full local-bounds enclosing radius: no upright/rotation assumption is needed.
    public static bool TryRadius(Vector3 min,Vector3 max,out float radius)
    {
        radius=0;if(!Finite(min)||!Finite(max)||min.X>max.X||min.Y>max.Y||min.Z>max.Z)return false;
        var extents=Vector3.Max(Vector3.Abs(min),Vector3.Abs(max));radius=extents.Length();return float.IsFinite(radius)&&radius>0;
    }
    public static bool TryOrientedRadius(Vector3 min,Vector3 max,Vector3 rotation,out float radius)
    {
        if(!Finite(rotation)||!TryRadius(min,max,out radius)){radius=0;return false;}
        if(rotation.X==0&&rotation.Z==0){var e=Vector3.Max(Vector3.Abs(min),Vector3.Abs(max));radius=new Vector2(e.X,e.Y).Length();}
        return float.IsFinite(radius)&&radius>0;
    }
    public static bool Clear(Vector3 a,float ar,Vector3 b,float br,float margin=16)
        =>Finite(a)&&Finite(b)&&float.IsFinite(ar)&&float.IsFinite(br)&&ar>0&&br>0&&margin>=0&&new Vector2(a.X-b.X,a.Y-b.Y).Length()>ar+br+margin;
    private static bool Finite(Vector3 p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
