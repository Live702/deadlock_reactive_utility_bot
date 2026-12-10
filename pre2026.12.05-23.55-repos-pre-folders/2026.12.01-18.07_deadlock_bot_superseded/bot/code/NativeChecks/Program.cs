if(args.Length>=2 && args[0]=="--build")
{
    var build=NativeBuildReader.Read(args[1],args.Length>2?args[2]:"hero_inferno");
    if(build.Hero=="hero_inferno" && (build.HeroId!=1 || build.Steps.First().AbilityId!=668299740u || build.Steps.First().ItemName!="upgrade_rapid_rounds"))
        throw new InvalidOperationException("Native default Infernus token mapping changed; inspect source, do not guess.");
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(build));
    return;
}

foreach(var descriptor in new[]{CMsgHeroBuild.Descriptor,CMsgHeroBuild.Types.BuildModCategory.Descriptor,CMsgHeroBuild.Types.BuildModEntry.Descriptor,CMsgHeroBuild.Types.CurrencyChange.Descriptor})
{
    Console.WriteLine(descriptor.FullName);
    foreach(var field in descriptor.Fields.InFieldNumberOrder()) Console.WriteLine($"  {field.FieldNumber}: {field.Name} {field.FieldType} repeated={field.IsRepeated}");
}

var details=CMsgHeroBuild.Descriptor.FindFieldByName("details").MessageType;
Console.WriteLine(details.FullName);
foreach(var field in details.Fields.InFieldNumberOrder()) Console.WriteLine($"  {field.FieldNumber}: {field.Name} {field.FieldType} repeated={field.IsRepeated}");
