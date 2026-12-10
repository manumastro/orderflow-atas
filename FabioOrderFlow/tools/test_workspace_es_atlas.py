"""Fixture sintetiche: i nomi degli indicatori sono fittizi, non DLL reali."""
import copy
import json
import unittest

from workspace_es_atlas import costruisci, chart_di, inventario, TITOLO

PALLINE = "Fixture.GammaDots, Fixture, Version=1.0.0.0"
RAW = json.dumps({"Type": PALLINE, "Settings": "{\"fixture\": true}"})
ALTRO = json.dumps({"Type": "Fixture.Heatmap, Fixture", "Settings": "{}"})
BRIDGE = json.dumps({"Type": "FabioOrderFlow.Observation.DataBridge, FabioDataBridge", "Settings": "{}"})


def fixture():
    c = {"ContractId": 123, "TimeFrame": {"Period": "timeFrame", "PeriodParameters": {"VisualName": "M5"}},
         "Template": {"Panels": [{"IsNew": False, "SerializedIndicators": [RAW, ALTRO, BRIDGE]},
                                  {"IsNew": True, "SerializedIndicators": [ALTRO]}],
                      "FixedProfile": {"Visible": True}},
         "DrawingObjectses": [{"$type": "Example"}], "TradingLoggerId": "old"}
    t = {"Title": "Seduta ES", "Layout": {"Parameter": {"Item1": {"Type": "chart", "Parameter": c}}}}
    return {"Windows": [{"Tabs": [{"Title": "NQ"}]}, {"Tabs": [t]}]}


def genera(w, *args, **kwargs):
    return costruisci(w, *(args or (1, 0, 123)), indicatore=PALLINE, **kwargs)


class WorkspaceEs(unittest.TestCase):
    def test_isolamento_e_layout_solo_palline(self):
        w = fixture()
        prima = copy.deepcopy(w)
        nuovo = genera(w)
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
        panels = c["Template"]["Panels"]
        self.assertEqual(len(panels), 1)
        self.assertFalse(panels[0]["IsNew"])
        self.assertEqual(panels[0]["SerializedIndicators"], [RAW])
        self.assertEqual(len(inventario(nuovo)), 2)

    def test_rifiuta_contratto_o_indice_errato(self):
        for args in [(1, 0, 456), (-1, 0, 123), (1, 2, 123)]:
            with self.assertRaises(ValueError):
                genera(fixture(), *args)

    def test_duplicati(self):
        w = genera(fixture())
        with self.assertRaises(ValueError):
            genera(w)
        self.assertEqual(len(genera(w, sostituisci=True)["Windows"][1]["Tabs"]), 2)

    def test_mancante_o_bridge_non_sostituito_con_default(self):
        for tipo in ("", "Fixture.NonEsiste, Fixture", json.loads(BRIDGE)["Type"]):
            with self.assertRaises(ValueError):
                costruisci(fixture(), 1, 0, 123, indicatore=tipo)

    def test_ambiguita_e_fonte_verificata(self):
        w = fixture()
        altra = copy.deepcopy(w["Windows"][1]["Tabs"][0])
        c = chart_di(altra)
        raw2 = json.dumps({"Type": PALLINE, "Settings": "{\"fixture\": false}"})
        c["Template"]["Panels"] = [{"SerializedIndicators": [raw2]}]
        w["Windows"][1]["Tabs"].append(altra)
        with self.assertRaises(ValueError):
            genera(w)
        nuovo = genera(w, fonte=(1, 1))
        self.assertEqual(chart_di(nuovo["Windows"][1]["Tabs"][-1])["Template"]["Panels"][0]["SerializedIndicators"], [raw2])

    def test_sostituzione_toglie_vecchi_overlay(self):
        w = genera(fixture())
        c = chart_di(w["Windows"][1]["Tabs"][-1])
        c["Template"]["Panels"][0]["SerializedIndicators"].append(ALTRO)
        c["Template"]["Panels"].append({"SerializedIndicators": [ALTRO]})
        nuovo = genera(w, sostituisci=True, fonte=(1, 0))
        self.assertEqual(chart_di(nuovo["Windows"][1]["Tabs"][-1])["Template"]["Panels"][0]["SerializedIndicators"], [RAW])
        self.assertEqual(len(chart_di(nuovo["Windows"][1]["Tabs"][-1])["Template"]["Panels"]), 1)


if __name__ == "__main__":
    unittest.main()
