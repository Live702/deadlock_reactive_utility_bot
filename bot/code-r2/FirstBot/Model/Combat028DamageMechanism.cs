namespace MetaBot.Model;

// n2 19.14.32: categorical Citadel enum and Source bit flags are independent.
// Payload +24 is archived separately; it is deliberately not an input here.
public static class Combat028DamageMechanism
{
    public static bool HeavyMelee(ulong? flags)=>flags is{} value && (value&0x600000000UL)==0x200000000UL;
    public static string Classify(int? citadelType,int? sourceBits,bool identifiedAfterburn=false)
    {
        if(identifiedAfterburn || (sourceBits is {} bits && (bits & 0x00400000)!=0))return "periodic";
        return citadelType switch {1=>"bullet",2=>"ability",3=>"melee",6=>"weakpoint-bonus",_=>"unknown"};
    }
}
