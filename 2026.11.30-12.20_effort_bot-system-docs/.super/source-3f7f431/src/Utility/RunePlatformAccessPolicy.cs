using Bot.Contracts;
namespace Bot.Utility;

public static class RunePlatformAccessPolicy
{
    public const float PublicDistanceLimit=3000,FinalSnapRadius=25,EntrySnapRadius=150;
    public static bool PublicVisitEligible(int site,WorldPoint self,WorldPoint west,WorldPoint east)
    {
        if(site is <0 or >1||!Finite(self)||!Finite(west)||!Finite(east))return false;
        float a=Distance(self,west),b=Distance(self,east);
        return site==(a<=b?0:1)&&Math.Min(a,b)<=PublicDistanceLimit;
    }
    // Convert only an observed upright trigger OBB. Faces are nav-search anchors,
    // not a declaration that the hero can attach here or reach the upper floor.
    public static bool Bounds(WorldPoint origin,WorldPoint mins,WorldPoint maxs,WorldPoint rotation,float scale,out RuneRopeBounds bounds)
    {
        bounds=default;
        if(!Finite(origin)||!Finite(mins)||!Finite(maxs)||!Finite(rotation)||!float.IsFinite(scale)||scale<=0
            ||MathF.Abs(MathF.IEEERemainder(rotation.X,360))>.0001f||MathF.Abs(MathF.IEEERemainder(rotation.Z,360))>.0001f
            ||mins.X>=maxs.X||mins.Y>=maxs.Y||mins.Z>=maxs.Z)return false;
        float height=(maxs.Z-mins.Z)*scale;
        if(height<100||height>2000)return false;
        // Native endpoint helper2451f0 uses trigger AbsOrigin XY, not OBB center.
        // Upright rotation leaves the world AABB Z extents unchanged.
        bounds=new(new(origin.X,origin.Y,origin.Z+mins.Z*scale),new(origin.X,origin.Y,origin.Z+maxs.Z*scale));return true;
    }
    public static bool QualifiedRoute(RuneRopeBounds bounds,WorldPoint entry,WorldPoint upper,WorldPoint pickup)
        =>Finite(entry)&&Finite(upper)&&Finite(pickup)&&Distance(entry,bounds.Lower)<=EntrySnapRadius
            &&MathF.Sqrt((entry.X-bounds.Lower.X)*(entry.X-bounds.Lower.X)+(entry.Y-bounds.Lower.Y)*(entry.Y-bounds.Lower.Y))<=80
            &&Distance(upper,pickup)<=FinalSnapRadius&&upper.Z-entry.Z>=100
            &&MathF.Abs(bounds.Upper.Z-upper.Z)<=200;
    public static RunePlatformStep Step(RunePlatformRoute route,WorldPoint self,bool? grounded,bool? nearRope,int? climbState)
    {
        if(route.Site is <0 or >1||!Finite(self)||!Finite(route.Entry)||!Finite(route.Upper)||!Finite(route.Pickup))return default;
        // Native attachment and current own upper-floor support are separate observations.
        if(climbState is 1 or 2)return new(true,RunePlatformStage.Climb,route.Upper,"OwnNativeClimbState;AwaitUpperGroundAndDetach");
        if(MathF.Abs(self.Z-route.Upper.Z)<=80&&Distance(self,route.Upper)<=1000)
            return new(true,grounded==true&&Distance(self,route.Pickup)<=85?RunePlatformStage.InMeleeRange:RunePlatformStage.ApproachPickup,
                route.Upper,grounded==true?"ObservedUpperGround;ApproachExactPickupStand":"NearUpperElevation;GroundSupportUnconfirmed");
        return nearRope==true&&Distance(self,route.Entry)<=150
            ?new(true,RunePlatformStage.Attach,route.Entry,"OwnNearClimbableRope;RequestOrdinaryAttach")
            :new(true,RunePlatformStage.ApproachAccess,route.Entry,"ApproachObservedBoundsNavAccess;AttachmentUnproved");
    }
    // Reuse the existing RunePolicy costs at the access point without erasing
    // original destination risk or rewarding a shorter intermediate waypoint.
    public static float? RouteScore(float candidate,float originalHazard,float accessHazard,float? originalCostScore,float? accessCostScore)
    {
        if(!float.IsFinite(candidate)||!float.IsFinite(originalHazard)||originalHazard<0||!float.IsFinite(accessHazard)||accessHazard<0
            ||originalCostScore is not{} before||accessCostScore is not{} after||!float.IsFinite(before)||!float.IsFinite(after))return null;
        return candidate-Math.Max(0,accessHazard-originalHazard)-Math.Max(0,before-after);
    }
    public static bool Fresh(BotSession owner,BotSession current,int frame,int tick,bool selected)
        =>selected&&owner==current&&tick>=frame&&tick-frame<=1;
    public static bool MayFacePickup(bool selected,bool ownSight,bool? active,bool? interactive,float distance)
        =>selected&&ownSight&&active==true&&interactive==true&&float.IsFinite(distance)&&distance<=85;
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
