using System.Numerics;
namespace MetaBot.Decision.Camps;
// Producer scheduling ONLY: packed candidate identities, never occupancy, HP or admission leases.
public sealed class CampSensingCohort
{
    private readonly uint[] handles=new uint[3];
    public int CampId {get;private set;}
    public ReadOnlySpan<uint> Handles=>handles;
    public void Focus(int campId){campId=Math.Max(0,campId);if(CampId==campId)return;CampId=campId;Array.Clear(handles);}
    public void Forget(int slot)=>handles[slot]=0;
    public void Offer(int slot,uint handle)
    {if(CampId<=0||slot is <0 or >2||handle==0)return;for(int i=0;i<3;i++)if(i!=slot&&handles[i]==handle)return;handles[slot]=handle;}
    public static int MatchSlot(Vector3 point,CampDefinition camp,float tolerance)
    {
        if(!PositionEstimate.Finite(point)||!float.IsFinite(tolerance)||tolerance<0)return -1;
        int slot=-1;for(int i=0;i<camp.Slots.Length;i++)if(Vector3.DistanceSquared(point,camp.Slots[i])<=tolerance*tolerance){if(slot>=0)return -1;slot=i;}
        return slot;
    }
    public int Compare(uint left,uint right,ReadOnlySpan<CampMember> admitted)
    {
        int a=Array.IndexOf(handles,left),b=Array.IndexOf(handles,right);
        if(left==0)a=-1;if(right==0)b=-1;
        if(a<0||b<0)return a<0?b<0?0:1:-1;
        int order=Recency(a,admitted).CompareTo(Recency(b,admitted));return order!=0?order:a.CompareTo(b);
    }
    private float Recency(int slot,ReadOnlySpan<CampMember> admitted)=>slot<admitted.Length&&admitted[slot].Handle==handles[slot]?admitted[slot].Dead?float.PositiveInfinity:
        float.IsFinite(admitted[slot].SeenAt)?admitted[slot].SeenAt:float.NegativeInfinity:float.NegativeInfinity;
}
