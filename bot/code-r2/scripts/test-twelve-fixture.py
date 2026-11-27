import importlib.util,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
s=importlib.util.spec_from_file_location('runtime',ROOT/'scripts/runtime-run.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Tests(unittest.TestCase):
 def test_no_inherited_optin(self):
  env=dict(N5_LEASH_TWELVE='1',N5_TWELVE_BIRTHS_APPROVED='1',N5_TWELVE_VALIDATE_ONLY='1');m.configure_twelve(env,False)
  self.assertTrue(all(env[k]=='0' for k in ['N5_LEASH_TWELVE','N5_TWELVE_BIRTHS_APPROVED','N5_TWELVE_VALIDATE_ONLY']))
 def test_validation_and_approved_separate(self):
  request=dict(N5_LEASH_TEAM2_EXECUTOR='delegation',N5_LEASH_TEAM3_EXECUTOR='valve');env={}
  m.configure_twelve(env,True,validation=True,run_id='fixture-test',requested=request);self.assertEqual(env['N5_TWELVE_BIRTHS_APPROVED'],'0');self.assertEqual(env['N5_NATIVE_MOVEMENT_CAPTURE'],'0')
  m.configure_twelve(env,True,approved=True,requested=request);self.assertEqual(env['N5_TWELVE_VALIDATE_ONLY'],'0')
 def test_bad_modes(self):
  for enabled,approved,validation in [(False,True,False),(True,False,False),(True,True,True)]:
   with self.assertRaises(RuntimeError):m.configure_twelve({},enabled,approved,validation)
  with self.assertRaises(RuntimeError):m.configure_twelve({},True,validation=True)
 def test_no_hold(self):
  with self.assertRaises(RuntimeError):m.configure_twelve(dict(N5_DELEGATION_HOLD_EXPERIMENT='1'),True,validation=True)
 def test_source_boundaries(self):
  fixture=(ROOT/'FirstBot/FirstBot.TwelveFixture.cs').read_text();geometry=(ROOT/'FirstBot/TwelveBirthGeometry.cs').read_text();controller=(ROOT/'FirstBot/LeashingNativeController.cs').read_text()
  for forbidden in ['SetHealth','SetCurrency','Teleport(','DisableCollision','Entities.ByClass','NativeInterop','Marshal.','unsafe ']:self.assertNotIn(forbidden,fixture+geometry)
  self.assertIn('Array.IndexOf(LeashingFixture.TwelveSeats',controller);self.assertIn('WorkScheduler Scheduler=new(TwelveFixtureRuntime.Expected,trackWallTime:TwelveFixtureRuntime.Enabled)',controller)
  self.assertIn('SuspendTwelvePawn',fixture);self.assertIn('EmitTwelveCommonPose',fixture);self.assertIn('RecordTwelveInitialization',fixture)
  self.assertNotIn('For(NativeCandidateInventory.Hero).OfType<CCitadelPlayerPawn>()',fixture)
  self.assertIn('CBaseEntity.FromHandle<CCitadelPlayerPawn>(candidate.EntityHandle)',fixture)
  self.assertIn('ScanPerTick=256',geometry);self.assertIn('m_flAbsScale',geometry);self.assertIn('m_hTouchingEntities',geometry)
  self.assertIn('Controller',fixture);self.assertNotIn('controller.AssignedLane!=',fixture)
  self.assertIn('ready12=false',fixture);self.assertIn('TwelveFixtureRuntime.Ready=true',fixture)
 def test_context_layout_unchanged(self):
  s=(ROOT/'FirstBot/LeashingNativeController.cs').read_text();context=s.split('private static void EmitContext',1)[1].split('internal static void EndFrame',1)[0]
  self.assertNotIn('TwelveFixtureRuntime.Enabled',context);self.assertIn('values[16]=position.X',context)
 def test_validate_all_exits_before_creation(self):
  fixture=(ROOT/'FirstBot/FirstBot.TwelveFixture.cs').read_text()
  summary=fixture.index('"N5_TWELVE_SNAP_VALIDATION_COMPLETE"')
  self.assertLess(summary,fixture.index('var pawn=Bots.Add('))
  completion=fixture[summary:fixture.index('// Reconcile initialization',summary)]
  self.assertIn('created=0',completion);self.assertIn('ready12=false',completion)
  self.assertIn('Server.ExecuteCommand("quit");return false;',completion)
  self.assertIn('if(!validateAll)throw rejection;',fixture)
  self.assertIn('twelveSnapFailures++;twelveSnapIndex++;return false;',fixture)
 def test_birth_team_is_explicit_and_unknown_not_exempt(self):
  fixture=(ROOT/'FirstBot/FirstBot.TwelveFixture.cs').read_text();geometry=(ROOT/'FirstBot/TwelveBirthGeometry.cs').read_text()
  self.assertIn('uint pawn,int birthTeam)',geometry)
  self.assertIn('ReadTeam(current),birthTeam',geometry)
  self.assertIn('team=teams[b.Handle]',geometry)
  self.assertIn('pawn.EntityHandle,b.Seat.Team)',fixture);self.assertIn('pawn.EntityHandle,binding.Seat.Team)',fixture)
  self.assertIn('excludedDistricts=',geometry);self.assertIn('IsMapDistrict(identity.NativeClass,identity.DesignerName)',geometry)
  self.assertIn('touching.RawHandle(i)==pawn',geometry)
 def test_rendering_identity_authority_and_disclosure(self):
  geometry=(ROOT/'FirstBot/TwelveBirthGeometry.cs').read_text()
  resolve=geometry.index('var e=CBaseEntity.FromHandle(handles[copied]);')
  read=geometry.index('var identity=ReadIdentity(e);')
  classify=geometry.index('BirthGeometry.IsRenderingVolume(identity.NativeClass,identity.DesignerName)')
  touch_inventory=geometry.index('triggers.Add(e.EntityHandle)')
  self.assertTrue(resolve<read<classify<touch_inventory)
  self.assertIn('e.EntityHandle!=handles[copied]',geometry)
  self.assertIn('nativeClass=e.Classname;',geometry);self.assertIn('designerName=e.DesignerName;',geometry)
  self.assertIn('excludedRendering=excludedRendering.Select',geometry)
  self.assertGreaterEqual(geometry.count('nativeClass=identities['),3);self.assertGreaterEqual(geometry.count('designerName=identities['),3)
if __name__=='__main__':unittest.main()
