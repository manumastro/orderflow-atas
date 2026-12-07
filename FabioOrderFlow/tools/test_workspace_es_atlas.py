"""Fixture sintetiche; non richiede ATAS, non scrive workspace reali."""
import copy
import json
import unittest

from workspace_es_atlas import costruisci, chart_di, inventario, OVERLAY, SOTTO, TITOLO


def fixture():
    c = {"ContractId": 123, "TimeFrame": {"Period": "timeFrame", "PeriodParameters": {"VisualName": "M5"}},
         "Template": {"Panels": [], "FixedProfile": {"Visible": True}},
         "DrawingObjectses": [{"$type": "Example"}], "TradingLoggerId": "old"}
    t = {"Title": "Seduta ES", "Layout": {"Parameter": {"Item1": {"Type": "chart", "Parameter": c}}}}
    return {"Windows": [{"Tabs": [{"Title": "NQ"}]}, {"Tabs": [t]}]}


class WorkspaceEs(unittest.TestCase):
    def test_isolamento_e_layout(self):
        w = fixture()
        prima = copy.deepcopy(w)
        nuovo = costruisci(w, 1, 0, 123)
        self.assertEqual(w, prima)
        self.assertEqual(nuovo["Windows"][0], w["Windows"][0])
        self.assertEqual(nuovo["Windows"][1]["Tabs"][0], w["Windows"][1]["Tabs"][0])
        t = nuovo["Windows"][1]["Tabs"][1]
        self.assertEqual(t["Title"], TITOLO)
        c = chart_di(t)
        self.assertEqual(c["ContractId"], 123)
        self.assertEqual(c["TimeFrame"]["PeriodParameters"]["VisualName"], "M1")
        self.assertFalse(c["Template"]["FixedProfile"]["Visible"])
        self.assertEqual(c["DrawingObjectses"], [])
        self.assertNotEqual(c["TradingLoggerId"], "old")
        nomi = [json.loads(s)["Type"].split(",")[0].split(".")[-1]
                for p in c["Template"]["Panels"] for s in p["SerializedIndicators"]]
        self.assertEqual(nomi, list(OVERLAY + SOTTO))
        self.assertEqual(len(inventario(nuovo)), 2)

    def test_rifiuta_contratto_o_indice_errato(self):
        for args in [(1, 0, 456), (-1, 0, 123), (1, 2, 123)]:
            with self.assertRaises(ValueError):
                costruisci(fixture(), *args)

    def test_duplicati(self):
        w = costruisci(fixture(), 1, 0, 123)
        with self.assertRaises(ValueError):
            costruisci(w, 1, 0, 123)
        self.assertEqual(len(costruisci(w, 1, 0, 123, sostituisci=True)["Windows"][1]["Tabs"]), 2)

    def test_riusa_settings(self):
        w = fixture()
        c = chart_di(w["Windows"][1]["Tabs"][0])
        raw = json.dumps({"Type": "GexHeatmap.KeyLevels, GexHeatmap, Version=1.0.0.0", "Settings": "{\"custom\": true}"})
        c["Template"]["Panels"] = [{"SerializedIndicators": [raw]}]
        out = costruisci(w, 1, 0, 123)
        self.assertIn(raw, chart_di(out["Windows"][1]["Tabs"][1])["Template"]["Panels"][0]["SerializedIndicators"])


if __name__ == "__main__":
    unittest.main()
