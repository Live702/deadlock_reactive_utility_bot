using DeadworksManaged.Api;
using MetaBot.Model;

public sealed partial class FirstBot
{
    protected override void OnEntityCreatedCore(EntityCreatedEvent e)=>OpponentFixtureController.Created(e.Entity);
    [Command("meta_028_opponent",Description="Opt in an existing initialized team3 owned fixture; ordinary inputs only")]
    public void ConfigureOpponent(Caller caller,uint actor)
    {
        using var cost=PluginFrameCosts.Measure(Name,"ConfigureOpponent");
        if(caller.Player!=null)throw new CommandException("Dedicated console only");
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        if(pawn is not {IsValid:true} || pawn.TeamNum!=3 || !BotOwnership.IsInitialized(actor))throw new CommandException("Existing initialized team3 owned actor required");
        var warm=Combat028Warmup.Run();
        if(!warm.FirstFrameEqual)throw new InvalidOperationException("028 prewarm leaked state");
        OpponentFixtureController.Register(pawn);
        Combat028Producer.Register(actor,"opponent");
        _owned[actor]=new Motion{Start=pawn.Position,Goal=pawn.Position,Mode="028-opponent",Ready=true};
        Console.WriteLine("N5_028_PREWARM "+System.Text.Json.JsonSerializer.Serialize(new{role="opponent",warm.Branches,warm.FirstFrameEqual,runtimeProof=false}));
    }
}
