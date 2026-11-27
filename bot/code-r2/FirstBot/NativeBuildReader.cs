using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

public static class NativeBuildReader
{
    // Reads the actual Valve guide blob; no author-account identity is exported.
    public static StaticBuild Read(string extractedKv3,string hero,bool includeSourceHash=true)
    {
        if(!Regex.IsMatch(hero,"^hero_[a-z0-9_]+$")) throw new ArgumentException("Invalid hero key.");
        var bytes=File.ReadAllBytes(extractedKv3);
        if(bytes.Length>16*1024*1024) throw new ArgumentException("Unexpected build source size.");
        string text=Encoding.UTF8.GetString(bytes);
        var entry=Regex.Match(text,@"(?ms)^\s*"+Regex.Escape(hero)+"\\s*=\\s*\\[\\s*\\[\\s*\"(?<label>[^\"]+)\"\\s*,\\s*(?<id>\\d+)\\s*,\\s*#\\[\\s*(?<hex>[0-9A-Fa-f\\s]+)\\]");
        if(!entry.Success) throw new InvalidOperationException("No native build blob for hero; a labelled fixture requires a separate explicit source.");
        var blob=Convert.FromHexString(Regex.Replace(entry.Groups["hex"].Value,@"\s+",""));
        var native=CMsgHeroBuild.Parser.ParseFrom(blob);
        if(native.HeroBuildId!=uint.Parse(entry.Groups["id"].Value) || native.Details==null)
            throw new InvalidOperationException("Build table/blob mismatch or missing details.");
        var names=typeof(ItemNames).GetFields(BindingFlags.Public|BindingFlags.Static)
            .Where(f=>f.IsLiteral && f.FieldType==typeof(string)).Select(f=>(string)f.GetRawConstantValue()!)
            .GroupBy(name=>MurmurHash2.HashLowerCase(name,0x31415926u)).ToDictionary(g=>g.Key,g=>g.Distinct().ToArray());
        var steps=new List<BuildStep>();
        foreach(var category in native.Details.ModCategories.Where(c=>!c.Optional))
        foreach(var mod in category.Mods)
        {
            names.TryGetValue(mod.AbilityId,out var candidates);
            steps.Add(new(mod.AbilityId,candidates?.Length==1?candidates[0]:null,category.Name,
                mod.RequiredFlexSlots,mod.HasImbueTargetAbilityId?mod.ImbueTargetAbilityId:null));
        }
        return new(hero,native.HeroId,native.HeroBuildId,entry.Groups["label"].Value,
            "isolated game VPK cfg/valve_builds.kv3; CMsgHeroBuild parser; item CUtlStringToken mapping: MurmurHash2 lower-case seed 0x31415926, sourcesdk c92e6957 public/tier0/utlstringtoken.h:22",
            includeSourceHash?Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant():"not computed",
            "developer static order: native nonoptional displayed categories/mods in stored order; not USER-prescribed purchase order",
            steps);
    }
}
