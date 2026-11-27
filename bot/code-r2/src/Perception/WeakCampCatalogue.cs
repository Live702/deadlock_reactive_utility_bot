using Bot.Contracts;
using System.Globalization;
using System.Text.Json;
namespace Bot.Perception;
public static class WeakCampCatalogue
{
 public static WorldPoint ReadCoordinate(string text)
 {
  var n=text.Trim().Trim('[',']').Split([',',' ','\t','\r','\n'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
  if(n.Length!=3)throw new InvalidDataException("Camp coordinate requires three components");
  float F(string s){float f=float.Parse(s,CultureInfo.InvariantCulture);if(!float.IsFinite(f))throw new InvalidDataException("Nonfinite camp coordinate");return f;}
  return new(F(n[0]),F(n[1]),F(n[2]));
 }
 public static WeakCampDefinition[] Load(Stream input)
 {
  using var doc=JsonDocument.Parse(input);var result=new List<WeakCampDefinition>();var names=new HashSet<string>(StringComparer.Ordinal);
  foreach(var e in doc.RootElement.GetProperty("weakCamps").EnumerateArray())
  {
   var c=e.GetProperty("camp");string name=c.GetProperty("targetname").GetString()!;
   if(!names.Add(name)||c.GetProperty("subclass_name").GetString()!="neutral_camp_weak")throw new InvalidDataException("Unreviewed camp identity");
   var slots=e.GetProperty("authoredSpawnSlots").EnumerateArray().ToArray();if(slots.Length!=3)throw new InvalidDataException("Weak camp requires three slots");
   var classes=slots.Select(s=>s.GetProperty("neutralsubclass").GetString()!).ToArray();
   if(classes.Any(s=>s is not("neutral_specimen_weak" or "neutral_drain_creature_weak"))||slots.Any(s=>s.GetProperty("campname").GetString()!=name))throw new InvalidDataException("Unreviewed camp roster");
   result.Add(new(name,ReadCoordinate(c.GetProperty("origin").GetString()!),new(slots.Select(s=>ReadCoordinate(s.GetProperty("origin").GetString()!)).ToArray()),new(classes)));
  }
  if(result.Count!=4)throw new InvalidDataException("Expected four reviewed weak camps");return result.ToArray();
 }
}
public static class RoamingLaneAssessment
{
 public const float UnitsPerMetre=39.37f;
 public static bool? NearTowerOrConcern(float? front,float? nextTower,PhaseSafetyState safety)
 {
  if(safety==PhaseSafetyState.Dangerous)return true; // Concern does not depend on observing a wave this frame.
  bool? near=front is{} f&&nextTower is{} t&&float.IsFinite(f)&&float.IsFinite(t)?MathF.Abs(t-f)<=30*UnitsPerMetre:null;
  return near==true?true:safety==PhaseSafetyState.Unknown?null:near;
 }
}
