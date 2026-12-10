import copy,json,unittest,subprocess,sys,tempfile
from pathlib import Path
from conformance import errors,pair_shape_errors,structural_level,replay_obligations
HERE=Path(__file__).parent
class ContractTests(unittest.TestCase):
    def setUp(self):
        self.plan=json.loads((HERE/"fixtures/constructed-plan.json").read_text())
        self.tick=json.loads((HERE/"fixtures/constructed-tick.json").read_text())
        self.command=json.loads((HERE/"fixtures/constructed-command.json").read_text())
        self.profile=json.loads((HERE/"fixtures/constructed-profile.json").read_text())
    def active_route(self):return json.loads((HERE/"fixtures/constructed-command-active-route.json").read_text())
    def test_active_route_actual_wrapped_shape(self):self.assertEqual([],errors(self.active_route()))
    def test_route_required_fields_and_waypoint_shape(self):
        for key in ("ArriveRadius","End","Index","IsFinished","Length","waypoints"):
            p=self.active_route();del p["inputs"]["route"]["fields"][key];self.assertTrue(errors(p),key)
        p=self.active_route();p["inputs"]["route"]["fields"]["waypoints"][0]["fields"]={};self.assertTrue(errors(p))
        p=self.active_route();p["inputs"]["route"]["fields"]["waypoints"][0]["fields"]["Traverse"]="UnknownKind";self.assertTrue(errors(p))
    def test_route_index_bounds_and_empty_finished(self):
        p=self.active_route();r=p["inputs"]["route"]["fields"];r["Index"]=3;self.assertTrue(errors(p))
        r["Index"]=2;self.assertTrue(errors(p));r["IsFinished"]=True;self.assertEqual([],errors(p))
        r.update(Index=0,waypoints=[],Length=0);self.assertEqual([],errors(p));r["IsFinished"]=False;self.assertTrue(errors(p))
    def test_route_float_lossless_typed_nonfinite_and_numeric_bounds(self):
        for key in ("Length","ArriveRadius"):
            p=self.active_route();r=p["inputs"]["route"]["fields"];r[key]=-1;self.assertTrue(errors(p))
            r[key]=float("nan");self.assertTrue(errors(p));r[key]={"nonFiniteFloat32Bits":"7fc00000"};self.assertEqual([],errors(p))
            r[key]={"nonFiniteFloat32Bits":"3f800000"};self.assertTrue(errors(p))
        p=self.active_route();p["inputs"]["route"]["fields"]["End"]["X"]={"nonFiniteFloat32Bits":"7f800000"};self.assertEqual([],errors(p))
    def test_direct_waypoints_preserved_and_absence_distinct(self):
        p=self.active_route();r=p["inputs"]["route"]["fields"];r["waypoints"]=[w["fields"] for w in r["waypoints"]];p["inputs"]["route"]=r;self.assertEqual([],errors(p))
        p["inputs"]["route"]=None;self.assertEqual([],errors(p));p["inputs"]["route"]={};self.assertTrue(errors(p))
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
    def test_every_plan_root_rejects_hollowing(self):
        for key,value in self.plan["inputs"].items():
            with self.subTest(key=key):
                p=copy.deepcopy(self.plan);p["inputs"][key]=[] if isinstance(value,list) else {}
                self.assertTrue(errors(p),key)
    def test_all_position_record_items_reject_hollowing(self):
        for name in ("positions","shots","DangerTerms","net","hold"):
            with self.subTest(name=name):
                p=copy.deepcopy(self.plan);p["inputs"]["position:0:plan"][name][0]={}
                self.assertTrue(errors(p),name)
    def test_empty_taps_rejected_even_with_matching_zero_status(self):
        self.plan["taps"]=[];self.plan["tapCapture"]["count"]=0
        self.assertTrue(errors(self.plan))
    def test_missing_explicit_capture_status_rejected(self):
        for key in self.plan["inputCapture"]:
            p=copy.deepcopy(self.plan);del p["inputCapture"][key]
            self.assertTrue(errors(p),key)
    def test_status_count_disagreement_rejected(self):
        self.plan["inputCapture"]["navSnaps"]["count"]+=1
        self.assertTrue(errors(self.plan))
    def test_observed_empty_targets_are_distinct_from_missing_capture(self):
        self.plan["inputs"]["targets"]=[];self.plan["inputCapture"]["targets"]["count"]=0
        self.assertEqual([],errors(self.plan))
        del self.plan["inputCapture"]["targets"]
        self.assertTrue(errors(self.plan))
    def test_nav_queries_not_just_post_snap_points(self):
        for key in ("ordinal","query","maxDistance","hull","result"):
            p=copy.deepcopy(self.plan);del p["inputs"]["navSnaps"][0][key]
            self.assertTrue(errors(p),key)
    def test_missing_structure_timers_and_home_rejected(self):
        for key in ("LastStructureDamage","SeenStompUntil","Home"):
            p=copy.deepcopy(self.plan);del p["inputs"]["preState"][key]
            self.assertTrue(errors(p),key)
    def test_hollow_admission_entity_rejected(self):
        frame=self.plan["inputs"]["policyFrame"]
        frame["AdmittedEntities"]=[{}]
        self.assertTrue(errors(self.plan))
    def test_first_bind_availability_is_not_inferred(self):
        del self.plan["inputs"]["ownWeaponBind"]
        self.assertTrue(errors(self.plan))
    def test_weapon_bind_stage_must_match_before_after(self):
        self.plan["inputs"]["ownWeaponBind"]={"weaponBoundBefore":False,"weaponBoundAfter":True,"status":"AlreadyBound","executedSteps":[{"key":"Primary","value":True}]}
        self.assertTrue(errors(self.plan))
    def test_seven_snap_answers_fail_even_if_count_is_changed_to_seven(self):
        self.plan["inputs"]["navSnaps"].pop();self.plan["inputCapture"]["navSnaps"]["count"]=7
        self.assertTrue(errors(self.plan))
    def test_retained_snap_fixture_is_tied_to_committed_goal(self):
        p=json.loads((HERE/"fixtures/constructed-plan-retained.json").read_text())
        self.assertEqual([],errors(p))
        p["inputs"]["navSnaps"][8]["query"]["X"]+=1
        self.assertTrue(errors(p))
    def test_missing_ninth_snap_fails_even_if_count_matches_eight(self):
        p=json.loads((HERE/"fixtures/constructed-plan-retained.json").read_text())
        p["inputs"]["navSnaps"].pop();p["inputCapture"]["navSnaps"]["count"]=8
        self.assertTrue(errors(p))
    def test_phantom_ninth_snap_without_retained_branch_fails(self):
        p=self.plan;p["inputs"]["navSnaps"].append(copy.deepcopy(p["inputs"]["navSnaps"][-1]));p["inputs"]["navSnaps"][-1]["ordinal"]=8;p["inputCapture"]["navSnaps"]["count"]=9
        self.assertTrue(errors(p))
    def test_retained_snap_requires_max_distance40(self):
        p=json.loads((HERE/"fixtures/constructed-plan-retained.json").read_text());p["inputs"]["navSnaps"][-1]["maxDistance"]=250
        self.assertTrue(errors(p))
    def test_admitted_list_cannot_be_dropped_with_old_capture_count(self):
        self.plan["inputs"]["policyFrame"]["AdmittedEntities"]=[]
        self.assertTrue(errors(self.plan))
    def test_belief_list_cannot_be_dropped_even_with_internal_counts_changed(self):
        b=self.plan["inputs"]["belief"];b["entities"]["activePrefix"]=[];b["entities"]["activeCount"]=b["count"]=0
        self.assertTrue(errors(self.plan))
    def test_target_handle_must_be_admitted(self):
        self.plan["inputs"]["targets"][0]["Handle"]=999
        self.assertTrue(errors(self.plan))
    def test_retained_bit_tampering_is_explicitly_unproven_until_real_replay(self):
        p=json.loads((HERE/"fixtures/constructed-plan-retained-bit-mutant.json").read_text())
        # Structural success MUST NOT mean that a supplied branch bit is faithful.
        self.assertEqual([],errors(p))
        self.assertIn("legacy-retained-snap-branch-and-exact-query-consumption",replay_obligations(p))
        self.assertEqual([],replay_obligations(self.command))
    def test_cli_structural_pass_keeps_retained_branch_unproven(self):
        p=json.loads((HERE/"fixtures/constructed-plan-retained-bit-mutant.json").read_text())
        with tempfile.TemporaryDirectory() as folder:
            packets=Path(folder)/"packets.jsonl";profiles=Path(folder)/"profiles.jsonl"
            packets.write_text("".join(json.dumps(row)+"\n" for row in [p,self.tick,self.command]))
            profiles.write_text(json.dumps(self.profile)+"\n")
            result=subprocess.run([sys.executable,str(HERE/"conformance.py"),str(packets),"--profiles",str(profiles)],capture_output=True,text=True)
            self.assertEqual(0,result.returncode,result.stdout+result.stderr)
            report=json.loads(result.stdout)
            self.assertEqual("PASS",report["schemaConformance"])
            self.assertEqual("UNPROVEN_requires_n5_real_PreparePoints_replay",report["retainedBranchCheck"])
            self.assertIn("legacy-retained-snap-branch-and-exact-query-consumption",report["requiredReplayChecks"])
    def test_tick_not_faked_as_plan(self):
        self.tick["phase"]="Plan.End";self.assertTrue(errors(self.tick))
if __name__=="__main__":unittest.main()
