using System.Numerics;
namespace Bot.Utility;

// Flip root (run 117 N5_FLIP_TERMS, 901 LanePresence<->RetreatHeal flips): LanePresence loses because its POSITION
// utility collapses (median 11.4 when it wins, 1.9 when it loses) while its stand sits inside an UNTANKED enemy
// tower's range; Escape then wins at its flat -1.5. USER's rule: never enter a tower's range unless our wave tanks it.
// Flag N5_LANE_TOWER_EDGE: the lane reference (behind the front) is moved back along our lane to the edge of every
// untanked enemy tower's player range plus a margin, so the lane option keeps a sound stand there. Candidate set only.
public static class LaneTowerEdge
{
    // n8 6882 VData: Guardian m_flSightRangePlayers 1338.58; Walker initial player sight 1200 (m_flSightRangePlayers 944).
    public const float GuardianPlayerRange=1338.58f,WalkerPlayerRange=1200f,Margin=100f,Step=50f;
    public static float PlayerRange(bool walker)=>walker?WalkerPlayerRange:GuardianPlayerRange;
    // B (n2 08:32): while our wave is within 1,300 u of an untanked tower, hold the edge ON THE WAVE'S LINE: the point on
    // the ray from the tower through our wave's centre at the tower's player range + margin (directly behind the wave).
    public const float WaveNearTower=1300f;
    public static Vector3? OnWaveLine(Vector3 tower,Vector3 waveCentre,bool walker)
    {
        var d=new Vector2(waveCentre.X-tower.X,waveCentre.Y-tower.Y);
        if(!float.IsFinite(d.X)||!float.IsFinite(d.Y)||d.Length()<1||d.Length()>WaveNearTower)return null;
        var u=Vector2.Normalize(d)*(PlayerRange(walker)+Margin);
        return new(tower.X+u.X,tower.Y+u.Y,waveCentre.Z);
    }
    // Walk the progress back (toward our side) until the lane point is outside every untanked tower's range + margin.
    public static float Clamp(float progress,Func<float,Vector3> at,ReadOnlySpan<(Vector3 Position,bool Walker,bool Tanked)> towers,float minimumProgress=0)
    {
        if(!float.IsFinite(progress))return progress;
        float p=progress;
        for(int guard=0;guard<400&&p>minimumProgress;guard++)
        {
            var point=at(p);bool inside=false;
            foreach(var t in towers)
                if(!t.Tanked&&Vector2.Distance(new(point.X,point.Y),new(t.Position.X,t.Position.Y))<PlayerRange(t.Walker)+Margin){inside=true;break;}
            if(!inside)return p;
            p-=Step;
        }
        return MathF.Max(p,minimumProgress);
    }
}
