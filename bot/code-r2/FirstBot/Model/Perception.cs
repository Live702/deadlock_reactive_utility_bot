using System.Numerics;

namespace MetaBot.Model;

public enum Visibility { Unknown, Visible, Hidden }
public sealed record ObservedEntity(uint Handle, int Team, Vector3 Position,string Kind="unknown",AttackKind? NativeAttack=null,bool? Alive=null);
public sealed record VisibilityEvidence(Visibility State, float ObservedAt, string Source);
public sealed record DiagnosticFrame(float Time, IReadOnlyList<ObservedEntity> Entities);
public sealed record PolicyFrame(float Time, ObservedEntity Self, IReadOnlyList<ObservedEntity> VisibleEntities,
    int UnknownVisibilityCount, string Boundary);

// Raw server diagnostics cannot implicitly become decision inputs. No default LOS or omniscience rule.
public static class PerceptionBoundary
{
    public static PolicyFrame Project(DiagnosticFrame raw, uint ownedSelf,
        IReadOnlyDictionary<uint, VisibilityEvidence> evidence, float maxEvidenceAge)
    {
        if (!float.IsFinite(raw.Time) || !float.IsFinite(maxEvidenceAge) || maxEvidenceAge < 0)
            throw new ArgumentException("Invalid perception clock or evidence age.");
        var self = raw.Entities.SingleOrDefault(e => e.Handle == ownedSelf)
            ?? throw new ArgumentException("Owned self absent from diagnostic frame.");
        var visible = new List<ObservedEntity>();
        int unknown = 0;
        foreach (var entity in raw.Entities.Where(e => e.Handle != ownedSelf))
        {
            if (!evidence.TryGetValue(entity.Handle, out var fact) || !float.IsFinite(fact.ObservedAt) ||
                fact.ObservedAt > raw.Time || raw.Time - fact.ObservedAt > maxEvidenceAge ||
                string.IsNullOrWhiteSpace(fact.Source) || fact.State == Visibility.Unknown)
            { unknown++; continue; }
            if (fact.State == Visibility.Visible) visible.Add(entity);
        }
        return new(raw.Time, self, visible.AsReadOnly(), unknown,
            "explicit current visibility evidence; USER perception rule pending");
    }
}
