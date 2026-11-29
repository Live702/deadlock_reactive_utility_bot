# Self-test for stand_arrival.classify: python3 -I ValveReplayTool/test_stand_arrival.py ValveReplayTool/stand_arrival.py
import importlib.util,sys
spec=importlib.util.spec_from_file_location('sa',sys.argv[1]);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
P=(0,0);Q=(1000,0)
assert m.classify((50,150),(400,0),P,Q,1,1)==('random-draw',None)                 # lateral 150, along 50
assert m.classify((0,430),(400,0),P,Q,1,1)[0]=='random-draw'                       # lateral 430 = 200 + 236 (edge)
assert m.classify((600,0),(400,0),P,Q,1,1)[0]=='uncertain-semantics'              # along 600 > 236
assert m.classify((0,0),(400,0),P,Q,None,1)[0]=='unavailable-input'               # no brain lane
assert m.classify((0,0),None,P,Q,1,1)[0]=='unavailable-input'
assert m.classify((50,0),(400,0),P,Q,4,1)==('code-defect','lane')                  # brain lane != replica lane
assert m.classify((-3700,0),(-5000,0),P,Q,1,1)==('random-draw','leg')            # leg: 1300 from X toward P
assert m.classify((-4500,0),(-5000,0),P,Q,1,1)==('code-defect','leg-length')     # a 500 u "leg"
print('stand_arrival classify: 8/8')
