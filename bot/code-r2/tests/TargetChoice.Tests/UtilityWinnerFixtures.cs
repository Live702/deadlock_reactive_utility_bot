using Bot.Contracts;
using MetaBot.Model;
using MetaBot.Decision.Selection;
// Only the host's scalar record-emission boundary is under test. No SDK/native call.
namespace DeadworksManaged.Api {internal static class GlobalVars {internal static int TickCount;}}
internal static class EvidenceJournalWorker
{
 internal static readonly List<(string Marker,object Payload)> Rows=[];
 internal static bool EnqueueDiagnostic(string marker,object payload){Rows.Add((marker,payload));return true;}
}
internal static partial class LeashingNativeController
{
 internal static bool PhaseGateEnabled=true;
 internal sealed class Actor
 {
  internal uint Handle=901,Life=3;internal int Team=2,Lane=4;internal ulong Decision=8;
  internal ScoredOption[] Options=[];internal UtilityWinnerSlot[] WinnerLabels=[];
  internal int PhaseOptionCount=>Options.Length;
  internal PhaseGateDecision? PhaseDecision;
 }
 internal static void EmitForTest(Actor a,in SelectionResult selected)=>EmitUtilityWinner(a,selected);
}
