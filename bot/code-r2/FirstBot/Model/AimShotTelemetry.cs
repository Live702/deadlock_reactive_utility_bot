using System.Numerics;
namespace MetaBot.Model;

// Measurement only. Fixed scalar state; no entities, policy references or native calls.
public sealed class AimShotTelemetry
{
    public const int ShotsPer64Ticks=32,CorrectionsPer64Ticks=16;
    public readonly record struct Admission(uint Life,int Tick,long AuditId,uint Target,uint? Observer,Vector3 Point,Vector3? Eye,Vector3? Root,string Kind);
    public readonly record struct Command(uint Life,int Tick,long Counter,float? Yaw,float? Pitch);
    public readonly record struct Target(uint Life,int Tick,uint? Brain,uint? Chosen,uint? Before,uint? After,bool Issued,string Status);
    public sealed record Observation(long Sequence,string Event,int Tick,uint Life,uint Chosen,uint Recipient,
        bool AdmissionSameTick,Admission? Admission,bool CommandSameTick,Command? Command,
        bool ReadbackSameTick,Target? Readback,float? Bearing,float? Elevation,float? ErrorDegrees,
        string UnknownReason,string Scope);
    private Admission admission;private Command command;private Target target;
    private bool hasAdmission,hasCommand,hasTarget;private int window=int.MinValue,shots,corrections;
    private long attempted,enqueued,rejected,limited,faults,unknownAdmission,unknownCommand;
    public void Admit(in Admission value){admission=value with{Kind=value.Kind.Length<=32?value.Kind:value.Kind[..32]};hasAdmission=true;}
    public void NativeCommand(in Command value){command=value with{Yaw=Finite(value.Yaw),Pitch=Finite(value.Pitch)};hasCommand=true;}
    public void Readback(in Target value){target=value with{Status=value.Status.Length<=128?value.Status:value.Status[..128]};hasTarget=true;}
    public void Fault()=>faults++;
    public void Queued(bool accepted){if(accepted)enqueued++;else rejected++;}
    public Observation? Capture(bool shot,int tick,uint life,uint actor,uint chosen,uint recipient)
    {
        long sequence=++attempted;int current=tick/64;
        if(current!=window){window=current;shots=corrections=0;}
        if(shot?shots++>=ShotsPer64Ticks:corrections++>=CorrectionsPer64Ticks){limited++;return null;}
        bool admitted=hasAdmission&&admission.Life==life&&admission.Tick==tick&&admission.Target==chosen&&chosen!=0&&admission.Observer==actor&&admission.AuditId!=0&&Safe(admission.Point).HasValue;
        bool angles=hasCommand&&command.Life==life&&command.Tick==tick&&command.Yaw.HasValue&&command.Pitch.HasValue;
        bool readback=hasTarget&&target.Life==life&&target.Tick==tick&&target.Chosen==chosen&&chosen!=0;
        if(!admitted)unknownAdmission++;if(!angles)unknownCommand++;
        Admission? copied=admitted?admission with{Eye=Safe(admission.Eye),Root=Safe(admission.Root)}:null;
        float? bearing=null,elevation=null,error=null;
        if(copied is{Eye:{} eye} a)
        {
            var d=a.Point-eye;float xy=new Vector2(d.X,d.Y).Length();
            if(float.IsFinite(d.LengthSquared())&&d.LengthSquared()>0)
            {
                bearing=MathF.Atan2(d.Y,d.X)*180/MathF.PI;elevation=MathF.Atan2(d.Z,xy)*180/MathF.PI;
                if(angles){float yaw=(command.Yaw!.Value%360)*MathF.PI/180,pitch=(command.Pitch!.Value%360)*MathF.PI/180;var forward=new Vector3(MathF.Cos(pitch)*MathF.Cos(yaw),MathF.Cos(pitch)*MathF.Sin(yaw),-MathF.Sin(pitch));error=MathF.Acos(Math.Clamp(Vector3.Dot(forward,Vector3.Normalize(d)),-1,1))*180/MathF.PI;}
            }
        }
        string reason=!admitted?"no same-tick chosen admission":!angles?"no same-tick native command angles":error==null?"eye/target vector unavailable":"none";
        return new(sequence,shot?"GunFired":"SetEnemyCorrection",tick,life,chosen,recipient,admitted,copied,angles,angles?command:null,readback,readback?target:null,bearing,elevation,error,reason,
            "detached diagnostic; same simulation tick is not intra-tick event order or projectile identity; eye getter semantics not independently certified; free-native fire is not admitted-target proof");
    }
    public object Summary()=>new{attempted,enqueued,rejected,rateLimited=limited,faults,unknownAdmission,unknownCommand,shotsPer64Ticks=ShotsPer64Ticks,correctionsPer64Ticks=CorrectionsPer64Ticks,
        written="count N5_AIM_ADAPTER_OBSERVATION in durable diagnostics; enqueued is not written; use worker final loss counters",scope="fixed scalar state; no buffering or budget increase"};
    private static float? Finite(float? value)=>value is{} v&&float.IsFinite(v)?v:null;
    private static Vector3? Safe(Vector3? v)=>v is{} p&&float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z)?p:null;
}
