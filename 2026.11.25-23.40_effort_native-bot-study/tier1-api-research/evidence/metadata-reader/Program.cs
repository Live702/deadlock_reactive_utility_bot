using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
var rows=new List<object>();
var wanted=new HashSet<string>{"Bots","CAI_BaseNPC","CAI_CitadelNPC","CCitadelPlayerBotNPCBrain","CCitadelPlayerPawn","NpcSelectScheduleEvent","IDeadworksPlugin","CBotDifficultyDefinition","CCitadelPlayerBotNPCBrainVData","CBaseEntity","ConVar","Server","ProcessUsercmdsEvent"};
foreach(var path in args) {
 using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();var p=new Names();var types=new List<object>();
 foreach(var h in md.TypeDefinitions){var type=md.GetTypeDefinition(h);var name=md.GetString(type.Name);if(!wanted.Contains(name))continue;
 var methods=new List<object>();foreach(var mh in type.GetMethods()){var m=md.GetMethodDefinition(mh);if((m.Attributes&MethodAttributes.MemberAccessMask)!=MethodAttributes.Public)continue;var sig=m.DecodeSignature(p,(object?)null);methods.Add(new {name=md.GetString(m.Name),returns=sig.ReturnType,parameters=sig.ParameterTypes,attributes=m.Attributes.ToString(),rva=m.RelativeVirtualAddress});}
 types.Add(new {name,fullName=p.GetTypeFromDefinition(md,h,0),ns=md.GetString(type.Namespace),attributes=type.Attributes.ToString(),baseType=p.Entity(md,type.BaseType),methods});
 }
 var assembly=md.GetAssemblyDefinition();var module=md.GetModuleDefinition();rows.Add(new {file=Path.GetFileName(path),sha256=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path))),assembly=md.GetString(assembly.Name),version=assembly.Version.ToString(),mvid=md.GetGuid(module.Mvid),types});
}
Console.WriteLine(JsonSerializer.Serialize(new {scope="Read-only ECMA335 metadata. No assembly load, native library load, game process launch, method invocation or runtime effect test.",assemblies=rows},new JsonSerializerOptions{WriteIndented=true}));
class Names:ISignatureTypeProvider<string,object?> {
 public string Entity(MetadataReader r,EntityHandle h)=>h.IsNil?"none":h.Kind switch {HandleKind.TypeDefinition=>GetTypeFromDefinition(r,(TypeDefinitionHandle)h,0),HandleKind.TypeReference=>GetTypeFromReference(r,(TypeReferenceHandle)h,0),HandleKind.TypeSpecification=>GetTypeFromSpecification(r,null,(TypeSpecificationHandle)h,0),_=>h.Kind.ToString()};
 public string GetTypeFromDefinition(MetadataReader r,TypeDefinitionHandle h,byte k){var t=r.GetTypeDefinition(h);return t.GetDeclaringType().IsNil?r.GetString(t.Namespace)+"."+r.GetString(t.Name):GetTypeFromDefinition(r,t.GetDeclaringType(),0)+"+"+r.GetString(t.Name);}
 public string GetTypeFromReference(MetadataReader r,TypeReferenceHandle h,byte k){var t=r.GetTypeReference(h);return r.GetString(t.Namespace)+"."+r.GetString(t.Name);}
 public string GetTypeFromSpecification(MetadataReader r,object? c,TypeSpecificationHandle h,byte k)=>r.GetTypeSpecification(h).DecodeSignature(this,c);
 public string GetArrayType(string t,ArrayShape s)=>t+"[rank="+s.Rank+"]";
 public string GetByReferenceType(string t)=>t+"&";
 public string GetFunctionPointerType(MethodSignature<string>s)=>"fn("+string.Join(",",s.ParameterTypes)+")->"+s.ReturnType;
 public string GetGenericInstantiation(string t,ImmutableArray<string>a)=>t+"<"+string.Join(",",a)+">";
 public string GetGenericMethodParameter(object? c,int i)=>"!!"+i;
 public string GetGenericTypeParameter(object? c,int i)=>"!"+i;
 public string GetModifiedType(string m,string t,bool q)=>t;
 public string GetPinnedType(string t)=>t;
 public string GetPointerType(string t)=>t+"*";
 public string GetPrimitiveType(PrimitiveTypeCode t)=>t.ToString();
 public string GetSZArrayType(string t)=>t+"[]";
}
