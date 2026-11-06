"""Temporary in-memory fixtures only; never writes the delivered workbook or SO assets."""
from pathlib import Path
import json, sys, tempfile, unittest
from unittest.mock import patch
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
import import_balance_workbook as decoder

class DecoderTests(unittest.TestCase):
    def altered(self,edit):
        original=decoder.records
        def rows(book,name):
            out=original(book,name)
            for row in out:edit(name,row)
            return out
        return patch.object(decoder,'records',rows)
    def test_real_xlsx_round_trips_current_so_values(self):
        data,drafts=decoder.decode(decoder.DEFAULT);src=json.loads(json.loads((decoder.ROOT/'Development/ConfigSource/balance.json').read_text(encoding='utf-8'))['payload'])
        self.assertEqual(drafts,[])
        for collection in ('units','cards','waves','stages'):
            self.assertEqual(len(data[collection]),len(src[collection]))
            for a,b in zip(data[collection],src[collection]):
                for k,v in b.items():
                    if isinstance(v,float):self.assertAlmostEqual(a[k],v,places=5)
                    elif k=='ratios':
                        for x,y in zip(a[k],v):self.assertAlmostEqual(x,y,places=6)
                    else:self.assertEqual(a[k],v)
        for key in ('levelCosts','starCoins','starFragments','starMultipliers'):self.assertEqual(data[key],src[key])
    def test_iron_fist_exports_twenty_percent_and_twelve_seconds(self):
        data,_=decoder.decode(decoder.DEFAULT);card=next(c for c in data['cards'] if c['id']=='C41')
        self.assertEqual(card['category'],2);self.assertAlmostEqual(card['effects'][0]['value'],.2,places=6);self.assertEqual(card['effects'][0]['duration'],12)
    def test_activating_blank_row_reports_specific_required_field(self):
        with self.altered(lambda name,r:r.update(status='生效',hp=None) if name=='单位' and r['id']=='E06' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'hp'):decoder.decode(decoder.DEFAULT)
    def test_blank_status_does_not_silently_drop_a_nonempty_row(self):
        with self.altered(lambda name,r:r.update(status=None) if name=='单位' and r['id']=='E06' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'status'):decoder.decode(decoder.DEFAULT)
    def test_zero_hp_is_not_treated_as_missing_or_valid(self):
        with self.altered(lambda name,r:r.update(hp=0) if name=='单位' and r['id']=='E01' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'hp'):decoder.decode(decoder.DEFAULT)
    def test_duplicate_unit_id_is_rejected(self):
        with self.altered(lambda name,r:r.update(id='E01') if name=='单位' and r['id']=='E06' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'重复'):decoder.decode(decoder.DEFAULT)
    def test_draft_enemy_cannot_silently_get_spawn_weight(self):
        with self.altered(lambda name,r:r.update(status='草稿') if name=='单位' and r['id']=='E06' else r.update(E06=.2) if name=='波次' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'草稿单位'):decoder.decode(decoder.DEFAULT)
    def test_missing_art_is_rejected_before_export(self):
        with self.altered(lambda name,r:r.update(spriteKey='missing-art') if name=='单位' and r['id']=='E01' else None):
            with self.assertRaisesRegex(decoder.BalanceError,'图片不存在'):decoder.decode(decoder.DEFAULT)
    def test_complete_fixture_exports_six_enemy_weights_and_decoder_envelope(self):
        def edit(name,r):
            if name=='单位' and r['id']=='E06':
                # Test-only values. Neither the final workbook nor a project SO receives them.
                r.update(status='生效',hp=500,attack=12,interval=2.5,range=2.2,speed=1.2,armor=25,population=0,aoeLimit=1,healing=0,threat=6,xp=8,spawnTime=0,visualScale=1.3)
            if name=='波次':r['E06']=.2
        with self.altered(edit):data,drafts=decoder.decode(decoder.DEFAULT)
        self.assertEqual(drafts,[]);self.assertGreaterEqual(len(data['units']),15);self.assertIn('E06',data['waves'][0]['enemyIds']);self.assertAlmostEqual(sum(data['waves'][0]['ratios']),1)
        self.assertEqual(next(u for u in data['units'] if u['id']=='E06')['hp'],500)
        self.assertGreater(data['waves'][0]['ratios'][data['waves'][0]['enemyIds'].index('E06')],0)
        with tempfile.TemporaryDirectory() as td:
            hash=decoder.write_export(data,td,backup=False);envelope=json.loads((Path(td)/'balance.json').read_text(encoding='utf-8'));self.assertEqual(hash,envelope['contentHash']);self.assertEqual(next(u for u in json.loads(envelope['payload'])['units'] if u['id']=='E06')['hp'],500)

if __name__=='__main__':unittest.main(verbosity=2)
