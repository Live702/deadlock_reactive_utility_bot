from pathlib import Path
import importlib.util,json,unittest
ROOT=Path(__file__).resolve().parents[1]
spec=importlib.util.spec_from_file_location('camp_report',Path(__file__).with_name('camp-report.py'));reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
class Checks(unittest.TestCase):
 def line(self,marker,**fields):return marker+' '+json.dumps(dict(actor=1,life=2,**fields))
 def test_no_exposure_never_passes(self):
  r=reader.report([]);self.assertEqual(r['verdict'],'NOT_EVALUATED');self.assertEqual(r['startsObservedLowerBound'],0)
 def test_selection_is_not_a_start(self):
  r=reader.report([self.line('N5_SIDE_CAMP',complete=True,surplus=10,activeCamp=False)]);self.assertEqual(r['startsObservedLowerBound'],0)
 def test_unknown_does_not_count_safe(self):
  r=reader.report([self.line('N5_CAMP_EVENT',kind='B9-start-applied-damage',estimateSupported=False,safetySnapshotFresh=False),self.line('N5_CAMP_EVENT',kind='B9-start-unknown-roster')]);self.assertEqual(len(r['unsupportedStartCandidates']),2)
 def test_start_deficit_separate_from_projection(self):
  r=reader.report([self.line('N5_CAMP_EVENT',kind='B9-start-applied-damage',estimateSupported=True,safetySnapshotFresh=True,finishSurplus=-5),self.line('N5_SIDE_CAMP',complete=True,surplus=-5,activeCamp=True)]);self.assertEqual(len(r['unsafeStartCandidates']),1);self.assertEqual(len(r['activeBreachSnapshots']),1)
 def test_lethal_event_not_death_proof(self):
  r=reader.report([self.line('N5_CAMP_EVENT',kind='B8-fatal-damage-candidate',seenNeutral=True),self.line('N5_CAMP_EVENT',kind='B8-fatal-damage-candidate',seenNeutral=False)]);self.assertEqual(len(r['fatalNeutralCandidates']),1);self.assertEqual(len(r['unresolvedFatalCandidates']),1);self.assertEqual(r['verdict'],'NOT_EVALUATED')
 def test_malformed_is_not_silent(self):self.assertEqual(len(reader.report(['N5_SIDE_CAMP {bad'])['issues']),1)
 def test_source_boundary(self):
  source=(ROOT/'FirstBot/LeashingNativeController.SideCamps.cs').read_text();producer=(ROOT/'FirstBot/NativeSideCampObservation.cs').read_text()
  for forbidden in ['NativeCampFacts','GameEntities.','Entities.By','m_vecSpawnOrigin','SetEnemy(','ApplyMovement(','NativeInterop','SetAiEnabled','Console.WriteLine','JsonSerializer.Serialize','Surplus<0']:
   self.assertNotIn(forbidden,source+producer)
  self.assertIn('fact.VisibleHealth is not{} hp',producer);self.assertIn('fact.Observer!=observer',producer);self.assertIn('fact.EvidenceAt!=frame.Time',producer)
  self.assertIn('SideCampsEnabled?4:3',(ROOT/'FirstBot/LeashingNativeController.cs').read_text())
  self.assertLess(source.index('Emit(a,TraceRowType.Parameter,values,1500)'),source.index('out long coalescedSnapshots'))
  self.assertIn('admittedMemberCount=',source);self.assertIn('nearestSlotResidual=',source)
  self.assertIn('a.CampDeadlineAt-GlobalVars.CurTime',source);self.assertIn('a.CampReturnPoint.Value)<=GoalDelegationProfile.Default.Arrival',source)
  self.assertIn('UnknownRiskCost',(ROOT/'FirstBot/Decision/Camps/CampModel.cs').read_text())
 def test_cancel_follows_selection(self):
  s=(ROOT/'FirstBot/LeashingNativeController.cs').read_text();selection=s.split('private static void SelectLeashOption',1)[1].split('private static void PreparePoints',1)[0]
  self.assertLess(selection.index('a.Selector.Select('),selection.index('a.CampExitPending=true'))
  self.assertNotIn('Yield(',selection)
  native=(ROOT/'FirstBot/LeashingNativeController.NativeAim.cs').read_text()
  self.assertIn('if(hotCancellation)Emit(',native);self.assertIn('if(a.CampExitPending){Emit(',native)
 def test_sensing_priority_is_not_policy_evidence(self):
  s=(ROOT/'FirstBot/LeashingNativeController.SideCamps.cs').read_text();controller=(ROOT/'FirstBot/LeashingNativeController.cs').read_text();team=(ROOT/'FirstBot/TeamKnowledge.cs').read_text()
  self.assertIn('visited<64',s);self.assertIn('queued>=12',s)
  self.assertIn('CBaseEntity.FromHandle(handle)',s);self.assertIn('cached.EntityHandle!=handle',s)
  self.assertIn('if(SideCampsEnabled)PrioritizeCampCandidates(a);',controller)
  plan=controller.split('private static void Plan(',1)[1]
  self.assertLess(plan.index('a.Candidates.Sort('),plan.index('PrioritizeCampCandidates(a);'));self.assertLess(plan.index('PrioritizeCampCandidates(a);'),plan.index('PolicyPerception.Capture('))
  self.assertIn('a.CampSensing.Focus(0)',s)
  self.assertIn('FindLastIndex(e=>e.TeamNum!=a.Team&&e.Schema is DeadworksManaged.Game.Schema.CCitadelPlayerPawn)+1',s)
  branch=team.split('if(consumer=="leash-plan"&&LeashingNativeController.SideCampsEnabled&&facts.Kind=="NeutralUnit")',1)[1]
  self.assertTrue(branch.lstrip().startswith('return Check(pawn.EntityHandle,consumer,pawn,entity,"self-LOS");'))
  self.assertIn('rosterObservationWindowSeconds=p.MaxEvidenceAge',s);self.assertIn('sensingScope=',s)
  for name in ['leash-cautious.json','leash-aggressive.json']:
   self.assertEqual(json.loads((ROOT/'config/personas'/name).read_text())['sideCamp']['maxEvidenceAge'],.25)
 def test_spare_frame_refresh_boundary(self):
  s=(ROOT/'FirstBot/LeashingNativeController.CampRefresh.cs').read_text()
  self.assertIn('if(fullPlan)return;',s);self.assertIn('PolicyPerception.TryPlanActor(actor.Handle)',s)
  self.assertIn('PolicyPerception.Capture(pawn,candidates,"leash-plan")',s);self.assertIn('NativeSideCampObservation.TryRead(',s)
  for forbidden in ['NativeCandidateInventory.For','GameEntities.','SeenAt=','ApplyMovement(','SetEnemy(','a.Admitted.Clear','Console.WriteLine']:
   self.assertNotIn(forbidden,s)
  self.assertIn('CampRefreshBudget.TryStart(tick,now,false)',s);self.assertIn('N5_CAMP_PRODUCER_REFRESH',s)
 def test_memory_does_not_extend_fire_or_death_witness(self):
  s=(ROOT/'FirstBot/LeashingNativeController.SideCamps.cs').read_text();roster=(ROOT/'FirstBot/Decision/Camps/CampRoster.cs').read_text();controller=(ROOT/'FirstBot/LeashingNativeController.cs').read_text()
  self.assertIn('age>p.MaxEvidenceAge',s);self.assertIn('now-members[slot].SeenAt>p.MaxEvidenceAge',roster)
  self.assertIn('elapsed>p.RosterMaxEvidenceAge',roster);self.assertIn('RosterObservedSpanSeconds=0',controller)
  self.assertIn('widenedWindowOnly=camp.WidenedWindowOnly',s)
  for name in ['leash-cautious.json','leash-aggressive.json']:
   p=json.loads((ROOT/'config/personas'/name).read_text())['sideCamp'];self.assertEqual(p['maxEvidenceAge'],.25)
   self.assertEqual(p['rosterObservedSpanSeconds']*p['rosterMemoryMultiplier'],1.5234375);self.assertEqual(p['rosterMemoryCapSeconds'],2)
if __name__=='__main__':unittest.main()
