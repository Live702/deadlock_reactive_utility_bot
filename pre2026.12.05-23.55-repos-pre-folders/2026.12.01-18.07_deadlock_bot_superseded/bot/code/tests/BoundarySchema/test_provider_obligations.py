import json,unittest
from pathlib import Path
from provider_obligations import declarations
class ProviderObligations(unittest.TestCase):
    def setUp(self):
        self.pin=json.loads((Path(__file__).parent/'provider-input-pin.json').read_text())
        self.source='\n'.join(r['declaration'] for r in self.pin['records'].values())
    def test_declarations_reproduce_explicit_field_map(self):
        self.assertEqual(self.pin,declarations(self.source))
    def test_new_provider_input_is_a_hard_failure(self):
        source=self.source.replace('string Schema,string Run,','string Schema,string Run,bool UncapturedNewInput,')
        with self.assertRaisesRegex(ValueError,'UNMAPPED'):declarations(source)
    def test_removed_provider_input_is_a_hard_failure(self):
        source=self.source.replace('int Hull,','')
        with self.assertRaisesRegex(ValueError,'mismatch'):declarations(source)
    def test_type_change_changes_pin(self):
        changed=declarations(self.source.replace('Vector3? Result','Vector3 Result'))
        self.assertNotEqual(self.pin,changed)
