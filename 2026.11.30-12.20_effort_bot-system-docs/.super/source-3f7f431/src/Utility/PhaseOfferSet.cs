using Bot.Contracts;
namespace Bot.Utility;
public sealed class PhaseOfferSet<T> : IReadOnlyCollection<T>
{
 private readonly List<T> items=[];
 public int Count=>items.Count;
 public void Clear()=>items.Clear();
 public bool TryAdd(PhaseGateDecision gate,PhaseOption option,float score,T payload)
 {
  if(!gate.Enabled||!gate.CanOffer(option)||!float.IsFinite(score)||items.Count>=24)return false;
  items.Add(payload);return true;
 }
 public IEnumerator<T> GetEnumerator()=>items.GetEnumerator();
 System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
}
