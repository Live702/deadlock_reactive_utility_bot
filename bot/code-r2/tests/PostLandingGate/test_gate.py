import copy
import importlib.util
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('gate', ROOT / 'scripts/compare-postlanding-run.py')
g = importlib.util.module_from_spec(spec)
spec.loader.exec_module(g)


def run():
    seats = {}
    for team, lane in sorted(g.EXPECTED_SEATS):
        metrics = {name: 1.0 for name in g.METRICS}
        metrics.update(executor='Ours' if team == 2 else 'Valve', persona='aggressive' if team == 2 else 'cautious',
                       evidence={}, events={'farGoalStationary': []}, detectors={
                           'B1': dict(count=1, seconds=0, classification='BLATANT JANK', status='source-class witness')})
        seats[f'{team}:{lane}'] = metrics
    return dict(configuration={}, captureIssues=[], failures=[], seats=seats,
                frame=dict(ticks=2000, p95=2.0, p99=3.0, maximum=8.0, over15_6=0,
                           longestHitchRun=0, hitches=[], firstPlanTick=100, lowerTick=1024))


class GateTests(unittest.TestCase):
    def test_self_zero(self):
        before = run()
        report = g.compare(before, copy.deepcopy(before), 'post-landing')
        self.assertEqual(report['comparison'], 'NO_MEASURED_DIFFERENCE')
        self.assertEqual(report['status'], 'NO_AUTOMATIC_BLOCKER')
        for seat in report['seats'].values():
            self.assertTrue(all(delta == 0 for delta in seat['deltas'].values()))
            self.assertFalse(seat['blatantDifferenceFlags'])
            self.assertFalse(seat['differences'])

    def test_self_check_is_delta_only_with_bad_baseline_recorded(self):
        before = run()
        before['frame']['maximum'] = 55
        report = g.compare(before, copy.deepcopy(before), 'post-landing', self_check=True)
        self.assertEqual(report['comparison'], 'NO_MEASURED_DIFFERENCE')
        self.assertEqual(report['status'], 'SELF_CHECK_PASS')
        self.assertEqual(report['baselineFrame']['maximum'], 55)
        self.assertFalse(report['blockers'])

    def test_every_lane_rule(self):
        for name, rule in g.PRIMARY.items():
            with self.subTest(metric=name):
                before, after = run(), run()
                after['seats']['2:1'][name] += 1 if rule == 'no_increase' else -1
                report = g.compare(before, after, 'step5')
                self.assertIn(name, report['seats']['2:1']['laneAdvanceRegressions'])
                self.assertEqual(report['status'], 'BLOCKER')

    def test_front_regression_is_step5_not_automatic_post_landing_rule(self):
        before, after = run(), run()
        after['seats']['2:1']['frontP90Distance'] += 100
        report = g.compare(before, after, 'post-landing')
        self.assertFalse(report['blockers'])
        self.assertIn('frontP90Distance', report['seats']['2:1']['differences'])

    def test_hops_increase_blocks_existing_kind(self):
        before, after = run(), run()
        after['seats']['2:1']['verticalCycles'] += 1
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')

    def test_new_detector_kind_blocks(self):
        before, after = run(), run()
        before['seats']['3:6']['detectors']['B1']['count'] = 0
        report = g.compare(before, after, 'post-landing')
        self.assertIn('3:6: new standing detector kind: B1', report['blockers'])
        self.assertEqual(report['comparison'], 'DIFFERENT')

    def test_existing_count_increase_only_review(self):
        before, after = run(), run()
        after['seats']['2:1']['detectors']['B1']['count'] = 2
        report = g.compare(before, after, 'post-landing')
        self.assertEqual(report['status'], 'REVIEW_REQUIRED')
        self.assertFalse(report['blockers'])

    def test_far_goal_30_boundary(self):
        for duration, expected in [(29.999, False), (30, True), (30.001, True)]:
            before, after = run(), run()
            before['seats']['2:1']['events']['farGoalStationary'] = [{'farGoalSeconds': 10}]
            after['seats']['2:1']['events']['farGoalStationary'] = [{'farGoalSeconds': duration}]
            self.assertEqual(bool(g.compare(before, after, 'post-landing')['blockers']), expected)

    def test_unknown_not_zero_or_pass(self):
        before, after = run(), run()
        before['seats']['2:1']['advancePerMinute'] = None
        after['seats']['2:1']['advancePerMinute'] = None
        report = g.compare(before, after, 'step5')
        self.assertIsNone(report['seats']['2:1']['deltas']['advancePerMinute'])
        self.assertEqual(report['status'], 'INCOMPLETE')

    def test_configuration_or_capture_gap_incomplete(self):
        before, after = run(), run()
        after['configuration'] = {'persona': 'different'}
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'INCOMPLETE')
        after = run()
        after['captureIssues'] = ['trace gap/loss']
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'INCOMPLETE')

    def test_frame_bars_and_count(self):
        before, after = run(), run()
        before['frame']['p95'] = 4.5
        after['frame'].update(ticks=1024, p95=5, maximum=15.6)
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'NO_AUTOMATIC_BLOCKER')
        after['frame']['ticks'] = 0
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'INCOMPLETE')

    def test_frame_window_tick_boundary_and_aggregation(self):
        packet = dict(frames=[dict(tick=tick, time=tick / 64, totalMs=cost)
            for tick, cost in [(1023, 500), (1024, 3), (1024, 4), (1025, 20), (1026, 5)]])
        clocks = {tick: tick / 64 for tick in range(1023, 1027)}
        result = g.frame_metrics([packet], clocks, 100, 0, 60)
        self.assertEqual(result['lowerTick'], 1024)
        self.assertEqual(result['ticks'], 3)
        self.assertEqual(result['maximum'], 20)
        self.assertEqual(result['hitches'][0]['tick'], 1025)
        self.assertEqual(result['hitches'][0]['gameClock'], 1025 / 64)
        self.assertEqual(g.frame_metrics([packet], clocks, 1026, 0, 60)['ticks'], 1)

    def test_preexisting_hitch_requires_supported_envelope(self):
        before, after = run(), run()
        before['frame'].update(maximum=55, over15_6=3, longestHitchRun=1)
        after['frame'].update(maximum=50, over15_6=2, longestHitchRun=1)
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'NO_AUTOMATIC_BLOCKER')
        after['frame']['maximum'] = 56
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')
        after['frame'].update(maximum=50, over15_6=4)
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')
        after['frame'].update(over15_6=3, longestHitchRun=4)
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')

    def test_removed_p95_relative_rule_and_new_p99_bar(self):
        before, after = run(), run()
        after['frame'].update(p95=3.001, p99=7.08)
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')
        after['frame']['p99'] = 7.07
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'NO_AUTOMATIC_BLOCKER')

    def test_unknown_share_ten_point_boundary(self):
        before, after = run(), run()
        before['seats']['2:1']['unknownFrontLaneShare'] = 0
        after['seats']['2:1']['unknownFrontLaneShare'] = .1
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'NO_AUTOMATIC_BLOCKER')
        after['seats']['2:1']['unknownFrontLaneShare'] = .100001
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'REVIEW_REQUIRED')

    def test_unmapped_frame_clocks_are_not_silently_dropped(self):
        before, after = run(), run()
        after['frame']['unmappedFrames'] = 1
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'INCOMPLETE')

    def test_error_witness_blocks(self):
        before, after = run(), run()
        after['failures'] = ['Unhandled exception: evidence']
        self.assertEqual(g.compare(before, after, 'post-landing')['status'], 'BLOCKER')

    def test_weighted_quantile_is_time_not_sample_count(self):
        self.assertEqual(g.weighted_quantile([(10, 1), (100, 9)], .5), 100)
        self.assertEqual(g.weighted_quantile([(10, 9), (100, 1)], .9), 10)

    def test_front_exact_selection_join_and_advancing_rate(self):
        ends, receipts = {}, []
        for i in range(3):
            end = dict(actor=12, life=1, decision=i + 1, tick=100 + 32 * i, time=.5 * i, kind=g.LANE)
            ends[(12, 1, i + 1)] = end
            receipts.append(dict(actor=12, life=1, decision=i + 1, tick=end['tick'], sampling={'periodTicks': 32},
                personaMetric=dict(frontKnown=True, frontFresh=True, frontCaptureTick=end['tick'],
                                   frontProgress=1000 + i * 100, ownPoseProgress=500 + i * 50,
                                   activityAtEvaluation='RetreatHeal')))
        result = g.front_metrics(receipts, ends, 0, 2)
        self.assertEqual(result['within600Share'], 1)
        self.assertEqual(result['advancePerMinute'], 6000)
        self.assertEqual(result['evidence']['knownFrontLaneSeconds'], 1)
        receipts[1]['decision'] = 99
        result = g.front_metrics(receipts, ends, 0, 2)
        self.assertEqual(result['evidence']['unjoinedReceipts'], 1)
        # Missing middle is a gap, not permission to interpolate two periods.
        self.assertIsNone(result['advancePerMinute'])

    def test_stale_front_and_respawn_break_intervals(self):
        ends = {(7, life, 1): dict(actor=7, life=life, decision=1, tick=life * 32, time=life / 2, kind=g.LANE) for life in (1, 2)}
        receipts = [dict(actor=7, life=life, decision=1, tick=life * 32, sampling={'periodTicks': 32},
            personaMetric=dict(frontKnown=True, frontFresh=True, frontCaptureTick=life * 32,
                               frontProgress=1000, ownPoseProgress=500)) for life in (1, 2)]
        report = g.front_metrics(receipts, ends, 0, 2)
        self.assertIsNone(report['frontMedianDistance'])
        self.assertIsNone(report['advancePerMinute'])

    def test_front_bounds_cover_all_lane_time_without_hiding_unknown(self):
        jank, kinematics = g.vendor_modules()
        samples = [dict(actor=7, life=1, decision=1, time=i * .5, tick=100 + i * 32,
            position=[0, 0, 0], yaw=0, hp=100, maxHp=100, stand=[0, 0, 0], standKnown=1,
            target=0, facingError=None, activity=g.LANE) for i in range(5)]
        ends, fronts = [], []
        for i in range(3):
            ends.append(dict(actor=7, life=1, decision=i + 1, time=i * .5, tick=100 + i * 32,
                             sequence=i + 1, kind=g.LANE))
            fronts.append(dict(actor=7, life=1, decision=i + 1, tick=100 + i * 32, sampling={'periodTicks': 32},
                personaMetric=dict(frontKnown=True, frontFresh=True, frontCaptureTick=100 + i * 32,
                                   frontProgress=1000, ownPoseProgress=500)))
        result = g.seat_metrics(samples, ends, fronts, jank, kinematics, 0, 2)
        self.assertEqual(result['within600Share'], 1)
        self.assertEqual(result['within600LowerBoundShare'], .5)
        self.assertEqual(result['within600UpperBoundShare'], 1)
        self.assertEqual(result['unknownFrontLaneShare'], .5)
        self.assertEqual(result['evidence']['unknownFrontLaneSeconds'], 1)

    def test_vendored_readers_match_original_definitions(self):
        jank, kinematics = g.vendor_modules()
        samples = [dict(time=i * .2, tick=i * 13, life=1, position=[0, 0, z], hp=100) for i, z in enumerate([0, 35, 0])]
        self.assertEqual(len(kinematics.bounce_candidates(samples)), 1)
        samples = [dict(time=i * .2, tick=i * 13, life=1, position=[0, 0, 0]) for i in range(17)]
        self.assertEqual(jank.stationary(samples)[0]['duration'], 3.2)

    def test_actor_generation_change_cannot_bridge_stationary_window(self):
        jank, kinematics = g.vendor_modules()
        samples, ends = [], []
        for i in range(20):
            actor = 7 if i < 10 else 70000
            samples.append(dict(actor=actor, life=1, decision=1, time=i * .2, tick=100 + i * 13,
                position=[0, 0, 0], yaw=0, hp=100, maxHp=100, stand=[0, 0, 0], standKnown=1,
                target=0, facingError=None, activity=g.LANE))
        for actor, time in ((7, 0), (70000, 2)):
            ends.append(dict(actor=actor, life=1, decision=1, time=time, tick=100, sequence=1, kind=g.LANE))
        metrics = g.seat_metrics(samples, ends, [], jank, kinematics, 0, 4)
        self.assertEqual(metrics['stationarySeconds'], 0)

    def test_existing_output_is_refused_without_touching_it(self):
        with tempfile.TemporaryDirectory() as folder:
            output = Path(folder) / 'existing.json'
            output.write_text('retained evidence\n')
            result = subprocess.run([sys.executable, str(ROOT / 'scripts/compare-postlanding-run.py'),
                '--baseline', '/nonexistent', '--candidate', '/nonexistent', '--output', str(output)],
                capture_output=True, text=True)
            self.assertEqual(result.returncode, 1)
            self.assertIn('output exists', result.stdout)
            self.assertEqual(output.read_text(), 'retained evidence\n')



class AmendedFrameTests(unittest.TestCase):
    def test_smoke_does_not_inherit480s_hitch_allowance(self):
        before, after = run(), run()
        before['frame'].update(maximum=55, over15_6=3, longestHitchRun=1)
        after['frame'].update(maximum=20, over15_6=1, longestHitchRun=1)
        self.assertEqual(g.compare(before, after, 'post-landing', seconds=60)['status'], 'BLOCKER')
    def test_hitch_allowance_scales_by_actual_window_with_floor_and_minimum(self):
        before, after = run(), run()
        after['frame'].update(maximum=20, over15_6=4, longestHitchRun=1, inWindowSeconds=639)
        self.assertEqual(g.compare(before, after, 'post-landing', seconds=960)['status'], 'BLOCKER')
        after['frame']['inWindowSeconds'] = 640
        self.assertEqual(g.compare(before, after, 'post-landing', seconds=960)['status'], 'NO_AUTOMATIC_BLOCKER')

if __name__ == '__main__':
    unittest.main()
