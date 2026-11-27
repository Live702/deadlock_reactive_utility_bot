using System.Reflection;
using System.Reflection.Emit;

namespace MetaBot.Model.BoundaryRaw;

// Cold-only IL inventory: resolves closed call-site generic arguments and builds
// typed ldfld copiers before capture starts. It never invokes a host/game method.
internal static class ColdMetadata
{
    private static readonly Dictionary<Type,string> typeNames=new();
    internal static string? TypeName(Type t)=>typeNames.GetValueOrDefault(t);
    internal static void Prepare(Assembly assembly)
    {
        if(TypedSnapshotCodec.Sealed)return;
        var opcodes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(o=>(ushort)o.Value);
        var pending=new Queue<MethodBase>();var visited=new HashSet<MethodBase>();
        foreach(var source in new[]{assembly}.Concat(assembly.GetReferencedAssemblies().Where(a=>a.Name?.StartsWith("DeadworksManaged",StringComparison.Ordinal)==true).Select(Assembly.Load)))
            foreach(var type in source.GetTypes())typeNames[type]=type.FullName??type.Name;
        foreach(var type in assembly.GetTypes())
        {
            if(type.ContainsGenericParameters||type.Namespace==typeof(ColdMetadata).Namespace)continue;
            foreach(var m in type.GetMethods(BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly).Cast<MethodBase>().Concat(type.GetConstructors(BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)))
                if(!m.ContainsGenericParameters)pending.Enqueue(m);
        }
        foreach(var type in new[]{typeof(int),typeof(int[]),typeof(string),typeof(float),typeof(float?),typeof(System.Numerics.Vector3?),typeof(bool),typeof(bool[]),typeof(uint),typeof(ulong)})TypedSnapshotCodec.Prepare(type);
        while(pending.TryDequeue(out var method))
        {
            if(!visited.Add(method)||method.GetMethodBody()?.GetILAsByteArray() is not{} il)continue;
            Type[]? ta=method.DeclaringType?.GetGenericArguments();Type[]? ma=method.IsGenericMethod?method.GetGenericArguments():null;
            for(int at=0;at<il.Length;)
            {
                ushort code=il[at++];if(code==0xfe)code=(ushort)(0xfe00|il[at++]);var op=opcodes[code];int size=op.OperandType switch
                {OperandType.InlineNone=>0,OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,OperandType.InlineVar=>2,OperandType.InlineI8 or OperandType.InlineR=>8,OperandType.InlineSwitch=>checked(4+4*BitConverter.ToInt32(il,at)),_=>4};
                if(op.OperandType==OperandType.InlineString)TypedSnapshotCodec.RegisterName(method.Module.ResolveString(BitConverter.ToInt32(il,at)));
                if(op.OperandType==OperandType.InlineMethod)
                {
                    MethodBase? callee;
                    try{callee=method.Module.ResolveMethod(BitConverter.ToInt32(il,at),ta,ma);}catch(ArgumentException){callee=null;}
                    if(callee is MethodInfo call&&!call.ContainsGenericParameters)
                    {
                        if(call.DeclaringType==typeof(UtilityBoundaryCapture.Session)&&call.IsGenericMethod)
                        {
                            Type t=call.GetGenericArguments()[0];
                            if(call.Name is "Add" or "AddTap" or "AddEntityTap" or "Field")TypedSnapshotCodec.Prepare(t);
                            if(call.Name=="SpanField")TypedSnapshotCodec.Prepare(t.MakeArrayType());
                        }
                        if(call.Module.Assembly==assembly&&(call.IsGenericMethod||call.DeclaringType?.IsGenericType==true)&&call.DeclaringType?.Namespace!=typeof(ColdMetadata).Namespace)pending.Enqueue(call);
                    }
                }
                at+=size;
            }
        }
        foreach(string name in new[]{"position:0:plan","position:1:plan","position:2:plan","position:0:tick","position:1:tick","position:2:tick","admission:plan","admission:tick","runner:before","runner:after","usercmd:before","usercmd:after","navSnaps","references","category","producerOnly","policyInput","route","waypoints","Index","IsFinished","ArriveRadius","Length","End","Position","Traverse"})TypedSnapshotCodec.RegisterName(name);
        TypedSnapshotCodec.Seal();
    }
}
