namespace Bot.Contracts;
public sealed record WeakCampDefinition(string Name,WorldPoint Centre,OwnedValues<WorldPoint> Slots,OwnedValues<string> Subclasses);
