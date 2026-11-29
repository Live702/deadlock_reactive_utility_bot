using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using Bot.Utility.ValveReplica;
// READ-ONLY reads of Valve's home / base points from CCitadelGameRules (GameRules.Pointer), under n4's native-field guard
// (NativeFieldReader.Refusal: the same steam.inf ServerVersion check). Only Marshal.Read*; no writes. Cached: both points are
// set at map load (re-read every 5 s in case GameRules is recreated).
internal static class GameRulesPointReader
{
    private static ValveGameRulesPoints? _cache;private static float _at=-1;
    internal static ValveGameRulesPoints Read()
    {
        if(_cache is not null&&GlobalVars.CurTime-_at<5f&&GlobalVars.CurTime>=_at)return _cache;
        _at=GlobalVars.CurTime;return _cache=ReadNow();
    }
    private static ValveGameRulesPoints ReadNow()
    {
        if(NativeFieldReader.Refusal is{} refusal)return new(){Skipped=refusal};
        var errors=new List<string>();
        IntPtr g;
        try{g=GameRules.IsValid?GameRules.Pointer:IntPtr.Zero;}catch(Exception e){return new(){Skipped="GameRulesPointer:"+e.GetType().Name};}
        if(g==IntPtr.Zero)return new(){Skipped="GameRulesPointerZero"};
        System.Numerics.Vector3? home2=V(g,ValveGameRulesOffsets.HomeTeam2,"home2",errors),home3=V(g,ValveGameRulesOffsets.HomeTeam3,"home3",errors);
        var (h2,b2,n2)=BaseOf(g,ValveGameRulesOffsets.BaseHandleTeam2,"base2",errors);
        var (h3,b3,n3)=BaseOf(g,ValveGameRulesOffsets.BaseHandleTeam3,"base3",errors);
        return new(){Home2=home2,Home3=home3,BaseHandle2=h2,BaseHandle3=h3,Base2=b2,Base3=b3,BaseEntity2=n2,BaseEntity3=n3,Errors=errors};
    }
    private static System.Numerics.Vector3? V(IntPtr g,int off,string name,List<string> errors)
    {
        try
        {
            var v=new System.Numerics.Vector3(F(g,off),F(g,off+4),F(g,off+8));
            if(ValveGameRulesPoints.Plausible(v))return v;
            errors.Add(name+":Implausible");return null;
        }catch(Exception e){errors.Add(name+":"+e.GetType().Name);return null;}
    }
    private static (uint?,System.Numerics.Vector3?,string?) BaseOf(IntPtr g,int off,string name,List<string> errors)
    {
        try
        {
            uint h=(uint)Marshal.ReadInt32(g,off);
            if(!ValveGameRulesPoints.PlausibleHandle(h)){errors.Add(name+":NoHandle");return (h,null,null);}
            var e=CBaseEntity.FromHandle(h);
            if(e is not{IsValid:true}){errors.Add(name+":HandleNotAnEntity");return (h,null,null);}
            var p=e.Position;
            if(!ValveGameRulesPoints.Plausible(p)){errors.Add(name+":Implausible");return (h,null,e.DesignerName);}
            return (h,p,e.DesignerName);
        }catch(Exception x){errors.Add(name+":"+x.GetType().Name);return (null,null,null);}
    }
    private static float F(IntPtr p,int off)=>BitConverter.Int32BitsToSingle(Marshal.ReadInt32(p,off));
}
