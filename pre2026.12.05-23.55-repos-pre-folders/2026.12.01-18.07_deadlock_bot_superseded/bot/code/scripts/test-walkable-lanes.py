import importlib.util,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('movement',Path(__file__).with_name('derive-walkable-lanes.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
class MaskTests(unittest.TestCase):
 def test_native_node_parent_and_lane_join(self):
  text="""====0====
lane_number "4"
classname "citadel_zipline_path"
origin [0,0,1000]
hammeruniqueid "path"
====1====
classname "citadel_zipline_path_node"
origin [0,0,1000]
hammeruniqueid "node0"
path_uniqueid "path"
path_index 0
====2====
classname "citadel_zipline_path_node"
origin [0,1000,1000]
hammeruniqueid "node1"
path_uniqueid "path"
path_index 1
"""
  paths=m.parse_native(text);self.assertEqual(paths[0]['lane'],4);self.assertEqual([n['index'] for n in paths[0]['nodes']],[0,1])
 def test_level_gap_is_strict(self):
  rows=[dict(position=(0,0,z)) for z in [100,250,401]];self.assertEqual([len(c) for c in m.clusters(rows,150)],[2,1])
 def test_ground_under_rail_is_not_masked_for_xy_only(self):
  paths=[dict(nodes=[dict(position=(0,0,1000)),dict(position=(0,1000,1000))])]
  self.assertEqual(m.rail_distance((0,500,1000),paths),0);self.assertEqual(m.rail_distance((0,500,200),paths),800)
 def test_continuity_resolves_multilevel_bin(self):
  def cluster(z,rail=False):return dict(median=dict(z=z),onNativeZiplineChord=rail)
  bins={0:dict(clusters=[cluster(200)]),1:dict(clusters=[cluster(250),cluster(800)]),2:dict(clusters=[cluster(300)])}
  m.choose_levels(bins,150);self.assertEqual(bins[1]['chosenCluster'],0)
 def test_isolated_disembark_height_stays_unresolved(self):
  bins={0:dict(clusters=[dict(median=dict(z=900),onNativeZiplineChord=False)]),1:dict(clusters=[dict(median=dict(z=385),onNativeZiplineChord=False)]),2:dict(clusters=[dict(median=dict(z=380),onNativeZiplineChord=False)])}
  m.choose_levels(bins,150);self.assertIsNone(bins[0]['chosenCluster']);self.assertEqual(bins[1]['chosenCluster'],0)
if __name__=='__main__':unittest.main()
