import copy,json,unittest
from pathlib import Path
from conformance import errors,pair_shape_errors,structural_level
HERE=Path(__file__).parent
class ContractTests(unittest.TestCase):
    def setUp(self):
        self.plan=json.loads((HERE/"fixtures/constructed-plan.json").read_text())
        self.tick=json.loads((HERE/"fixtures/constructed-tick.json").read_text())
        self.command=json.loads((HERE/"fixtures/constructed-command.json").read_text())
        self.profile=json.loads((HERE/"fixtures/constructed-profile.json").read_text())
    def test_constructed_phase_shapes_only(self):
        self.assertEqual([],pair_shape_errors([self.plan,self.tick,self.command]));self.assertEqual([],errors(self.profile,True))
    def test_plan_only_is_not_full_sample(self):self.assertTrue(pair_shape_errors([self.plan]))
    def test_clock_never_derived_from_tick(self):
        for field in ("nativeTickCount","curTime","frameTime"):
            p=copy.deepcopy(self.tick);del p["inputs"]["clocks"][field];self.assertTrue(errors(p),field)
    def test_native_watermark_not_omitted(self):
        for field in ("NativeAdmissionTick","NativeChosen","NativeInputCalls"):
            p=copy.deepcopy(self.tick);del p["inputs"]["preState"][field];self.assertTrue(errors(p),field)
    def test_profile_ref_required_not_inline(self):
        del self.plan["inputs"]["profileRef"];self.plan["inputs"]["profile"]={};self.assertTrue(errors(self.plan))
    def test_once_life_profile_shape(self):
        for field in ("profileId","profileSHA256","profileRawUtf8"):
            p=copy.deepcopy(self.profile);del p[field];self.assertTrue(errors(p,True),field)
    def test_second_native_admission_required(self):
        del self.tick["inputs"]["nativeTargetRefresh"];self.assertTrue(errors(self.tick))
    def test_skipped_refresh_is_explicit(self):
        p=self.tick["inputs"]["nativeTargetRefresh"];del p["reason"];self.assertTrue(errors(self.tick))
    def test_captured_refresh_needs_frame(self):
        self.tick["inputs"]["nativeTargetRefresh"]={"status":"Captured"};self.assertTrue(errors(self.tick))
    def test_missing_hot_or_hold_state_not_complete(self):
        for field in ("hot","hold","parameters","runner","CommittedGoal"):
            p=copy.deepcopy(self.plan);del p["inputs"]["preState"][field];self.assertTrue(errors(p),field)
    def test_missing_position_path_not_complete(self):
        for i in range(3):
            p=copy.deepcopy(self.plan);del p["inputs"][f"position:{i}:plan"];self.assertTrue(errors(p),i)
    def test_graph_wrappers_supported_without_assembly_identity_policy(self):
        for k in ("profileRef","clocks","preState","ownPrepared","output"):
            self.tick["inputs"][k]={"type":"opaque managed capture type","fields":self.tick["inputs"][k]}
        self.assertEqual([],errors(self.tick))
    def test_producer_incomplete_never_full_pass(self):
        self.tick["complete"]=False;self.tick["missingInputs"]=["bound exceeded"]
        self.assertEqual([],errors(self.tick));self.assertTrue(pair_shape_errors([self.plan,self.tick,self.command]))
    def test_complete_and_missing_contradiction_rejected(self):
        self.plan["missingInputs"]=["missing native answer"];self.assertTrue(errors(self.plan))
    def test_null_checkpoint_cannot_be_complete(self):
        self.tick["inputs"]["preState"]["hot"]=None;self.assertTrue(errors(self.tick))
    def test_missing_command_phase_not_full_sample(self):
        self.assertTrue(pair_shape_errors([self.plan,self.tick]))
    def test_levels_never_claim_full_coverage(self):
        self.assertEqual("PLAN_SLICE_ONLY",structural_level({"Plan.End"},True))
        self.assertEqual("FULL_PHASE_SHAPES_ONLY",structural_level({"Plan.End","Apply.End","ApplyNativeInput.End"},True))
    def test_command_argument_required(self):
        del self.command["inputs"]["scalarCommandIntent"];self.assertTrue(errors(self.command))
    def test_tick_not_faked_as_plan(self):
        self.tick["phase"]="Plan.End";self.assertTrue(errors(self.tick))
if __name__=="__main__":unittest.main()
