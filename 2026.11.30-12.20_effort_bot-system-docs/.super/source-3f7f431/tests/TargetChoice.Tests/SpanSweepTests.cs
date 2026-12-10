using System.Reflection;
using Bot.Contracts;
using Xunit;
public class SpanSweepTests
{
 static bool HasSpan(Type t,HashSet<Type> seen)
 {
  if(!seen.Add(t))return false;
  if(t.IsGenericType&&t.GetGenericTypeDefinition()==typeof(ReadOnlySpan<>))return true;
  if(t.IsGenericType&&t.GetGenericTypeDefinition()==typeof(OwnedValues<>))return true;
  if(t.IsPrimitive||t==typeof(string)||t.IsEnum)return false;
  foreach(var p in t.GetProperties(BindingFlags.Public|BindingFlags.Instance))
   if(p.GetIndexParameters().Length==0&&HasSpan(Nullable.GetUnderlyingType(p.PropertyType)??p.PropertyType,seen))return true;
  if(t.IsGenericType)foreach(var a in t.GetGenericArguments())if(HasSpan(a,seen))return true;
  return false;
 }
 [Theory]
 [InlineData(typeof(SustainedPressureDecision),false)]
 [InlineData(typeof(TowerTradeDecision),false)]
 [InlineData(typeof(AbilityUseIntentReceipt),false)]
 [InlineData(typeof(AbilityUseIntent),true)]
 public void EmittedDiagnosticTypesCarryNoSpan(Type t,bool expected)=>Assert.Equal(expected,HasSpan(t,new()));
}
