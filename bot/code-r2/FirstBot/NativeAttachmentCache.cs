using System.Numerics;
using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using DeadworksManaged.Game;

// n8 20:22 (n1 resume; n2 ruling pending, n9 hold-out pending): read Valve's OWN cached attachment transform, read-only.
// Node: the entity's CSkeletonInstance, located through the SCHEMA path CBodyComponentSkeletonInstance.m_skeletonInstance (n8:
// the same object as entity +0x270 -> vfunc +0x60; no native call). Guard: the node's own m_vecAbsOrigin must equal the entity
// position. Then raw node-relative reads (no schema names at these offsets): transforms pointer +0x1a0 (32-byte entries,
// position = the first 12 bytes), attachment-section start int +0x1b4, recompute count +0x1b8, model handle +0x1c0, dirty bytes
// +0xf5 (attachments / bones) and +0xf4 (node transform). Attachment i (1-based) -> entry [start + i - 1].
// FRESH only if BOTH dirty bytes are 0 (Valve's GetAttachment would then return this entry without recomputing); else Unknown.
// Flag N7_ATTACHMENT_CACHE=1 (default OFF): nothing goes live until n2's ruling and n9's pre-registered hold-out.
internal static class NativeAttachmentCache
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N7_ATTACHMENT_CACHE")=="1";
    internal const int Transforms=0x1a0,AttachStart=0x1b4,RecomputeCount=0x1b8,Model=0x1c0,DirtyAttach=0xf5,DirtyNode=0xf4,Stride=32,MaxEntries=4096;
    internal const float MaxOffsetFromOrigin=2048;   // plausibility: an attachment lies on the model (structures are large)
    internal readonly record struct Read(Vector3? Position,string Why);
    internal static Read Attachment(CBaseEntity e,int index1Based)
    {
        if(!Enabled)return new(null,"AttachmentCacheFlagOff");
        if(NativeFieldReader.Refusal is not null)return new(null,"Version");
        if(index1Based<1||index1Based>255)return new(null,$"Index({index1Based})");
        try
        {
            var body=e.BodyComponent;if(body is null||body.Handle==0)return new(null,"NoBody");
            var skel=SchemaObject.At<Schema.CBodyComponentSkeletonInstance>(body.Handle).m_skeletonInstance;
            nint s=skel.Handle;if(s==0)return new(null,"NoSkeleton");
            var abs=skel.m_vecAbsOrigin;if(Vector3.Distance(abs,e.Position)>0.01f)return new(null,"NodeMismatch");
            if(Marshal.ReadIntPtr(s,Model)==0)return new(null,"NoModel");
            byte da=Marshal.ReadByte(s,DirtyAttach),dn=Marshal.ReadByte(s,DirtyNode);
            if(da!=0||dn!=0)return new(null,$"Dirty({da},{dn})");
            nint arr=Marshal.ReadIntPtr(s,Transforms);if(arr==0||(arr&0xf)!=0)return new(null,"BadArray");
            int start=Marshal.ReadInt32(s,AttachStart),count=Marshal.ReadInt32(s,RecomputeCount);
            if(start<0||count<=0||start>MaxEntries||count>MaxEntries)return new(null,$"Bounds({start},{count})");
            int idx=start+index1Based-1;
            // +0x1b8's meaning (total entries, or the attachment count after the bone section) is not decoded. If it exceeds the
            // section start it can only be a total; otherwise the total is start + count. The index must lie below that total.
            int total=count>start?count:start+count;string reading=count>start?"count=total":"count=attachments";
            if(idx>=total||idx>=MaxEntries)return new(null,$"IndexOut({idx},{start},{count})");
            var at=arr+idx*Stride;
            var p=new Vector3(BitConverter.Int32BitsToSingle(Marshal.ReadInt32(at,0)),BitConverter.Int32BitsToSingle(Marshal.ReadInt32(at,4)),BitConverter.Int32BitsToSingle(Marshal.ReadInt32(at,8)));
            if(!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z))return new(null,"NonFinite");
            if(Vector3.Distance(p,e.Position)>MaxOffsetFromOrigin)return new(null,"Implausible");
            return new(p,"FreshCache:"+reading);
        }
        catch(Exception x){return new(null,"Error:"+x.GetType().Name);}
    }
}
