import unittest,json,copy,importlib.util
from pathlib import Path
from dns_answer_history import AnswerHistory
T='2026-11-26T10:00:00+00:00'
def ts(sec):return '2026-11-26T10:'+f'{sec//60:02d}:{sec%60:02d}'+'+00:00'
def answer(ip='203.0.113.1',at=0,name='api.steampowered.com'):return dict(requestedName=name,completedUTC=ts(at),addresses=[ip])
class Test(unittest.TestCase):
 def history(self,**kw):return AnswerHistory('run',['api.steampowered.com'],T,**kw)
 def test_rotated_name_history_admits(self):
  h=self.history();h.observe('run','api.steampowered.com',answer());h.observe('run','api.steampowered.com',answer('203.0.113.2',10));self.assertIsNotNone(h.witness('run','203.0.113.1',ts(11)))
 def test_never_answered_address_denied(self):
  h=self.history();h.observe('run','api.steampowered.com',answer());self.assertIsNone(h.witness('run','203.0.113.2',ts(1)))
 def test_cross_run_cannot_import_or_admit(self):
  h=self.history();self.assertEqual(h.observe('other','api.steampowered.com',answer()),0);h.observe('run','api.steampowered.com',answer());self.assertIsNone(h.witness('other','203.0.113.1',ts(1)));self.assertIsNone(self.history().witness('run','203.0.113.1',ts(1)))
 def test_unknown_private_name_not_retained(self):
  h=self.history();h.observe('run','private.example',answer(name='private.example'));self.assertFalse(h.entries)
 def test_mismatched_requested_name_denied(self):
  h=self.history();h.observe('run','api.steampowered.com',answer(name='other.example'));self.assertFalse(h.entries)
 def test_future_answer_not_authority(self):
  h=self.history();h.observe('run','api.steampowered.com',answer(at=10));self.assertIsNone(h.witness('run','203.0.113.1',ts(9)))
 def test_exact_expiry_and_prestart(self):
  h=self.history();h.observe('run','api.steampowered.com',answer());self.assertIsNotNone(h.witness('run','203.0.113.1',ts(119)));self.assertIsNone(h.witness('run','203.0.113.1',ts(120)))
 def test_closed_run_cleared(self):
  h=self.history();h.observe('run','api.steampowered.com',answer());h.close();self.assertIsNone(h.witness('run','203.0.113.1',ts(1)));self.assertFalse(h.entries)
 def test_finite_capacity_fail_closed(self):
  h=self.history(max_entries=1,max_per_name=1);h.observe('run','api.steampowered.com',answer());self.assertEqual(h.observe('run','api.steampowered.com',answer('203.0.113.2')),0);self.assertIsNone(h.witness('run','203.0.113.2',ts(1)))
 def test_wrong_protocol_owner_inbound_not_overridden(self):
  h=self.history();h.observe('run','api.steampowered.com',answer());row=dict(OwningProcess=7,StateCode=5,RemotePort=443,RemoteAddress='203.0.113.1',LocalPort=50000);self.assertIsNotNone(h.authorize_endpoint('run',row,ts(1),7))
  for k,v in [('OwningProcess',8),('StateCode',2),('RemotePort',80),('LocalPort',27067),('LocalPort',29000),('LocalPort',27068),('LocalPort',50111)]:
   x=dict(row);x[k]=v;self.assertIsNone(h.authorize_endpoint('run',x,ts(1),7,{50111}))
 def test_bad_special_ip_never_retained(self):
  h=self.history()
  for ip in ['bad','127.0.0.1','0.0.0.0','224.0.0.1','169.254.1.1','::1']:h.observe('run','api.steampowered.com',answer(ip))
  self.assertFalse(h.entries)
 def test_error_answer_not_retained(self):
  h=self.history();a=answer();a['error']='failed';h.observe('run','api.steampowered.com',a);self.assertFalse(h.entries)
 def test_non_api_allowed_name_not_443_authority(self):
  h=AnswerHistory('run',['api.steampowered.com','ca.example'],T);h.observe('run','ca.example',answer(name='ca.example'));self.assertIsNone(h.witness('run','203.0.113.1',ts(1)))
 def test_drop_in_history_admits_without_dns_probe(self):
  p=Path(__file__).with_name('steam-reresolution.py');s=importlib.util.spec_from_file_location('oldplus',p);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);now=m.utc();h=AnswerHistory('run',['api.steampowered.com'],now);h.observe('run','api.steampowered.com',dict(requestedName='api.steampowered.com',completedUTC=now,addresses=['203.0.113.1']))
  g=m.SteamReResolution(probe=lambda *a,**k:(_ for _ in ()).throw(AssertionError('must use history')),answer_history=h,run_id='run');self.assertTrue(g.admit('203.0.113.1',m.utc()));self.assertEqual(g.events[0]['reason'],'admitted by bounded same-run allowed-name answer history');self.assertEqual(g.events[0]['answers'],[])
if __name__=='__main__':unittest.main()
