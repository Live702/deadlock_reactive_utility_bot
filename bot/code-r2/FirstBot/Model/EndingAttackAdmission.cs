namespace MetaBot.Model;

// Current field-level perception check, shared by both aim bindings. Never reads
// an optional field without its capability, and never promises native cease-fire.
public static class EndingAttackAdmission
{
    public static bool AllowsFocus(ObservedEntity seen)
    {
        if(!seen.Fields.HasFlag(PolicyField.StructureIdentity))return true;
        if(seen.StructureRole is not("barrack" or "shrine" or "patron" or "mid-boss"))return true;
        if(!seen.Fields.HasFlag(PolicyField.EndingObjective)||!seen.Fields.HasFlag(PolicyField.SelfLineOfFire)||!seen.SelfLineOfFire)return false;
        return seen.EndingObjective is{Damageable:true,Transitioning:false} objective
            &&(objective.Phase!=1&&seen.StructureRole!="mid-boss"||objective.OwnPitEligible==true)
            &&(seen.StructureRole!="mid-boss"||objective.MidBossDamageWindow==true);
    }
}
