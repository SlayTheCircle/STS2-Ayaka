"""Run against a prepared isolated combat with RuntimeReview and the actual candidate loaded."""
import argparse
import json
import socket
import time
from pathlib import Path


def run(port, evidence):
    with socket.create_connection(("127.0.0.1", port), timeout=15) as conn, evidence.open("w") as log:
        conn.settimeout(30)
        reader = conn.makefile("r", encoding="utf-8")

        def probe(args):
            request = {"cmd": "ayaka_probe", "args": args}
            conn.sendall((json.dumps(request) + "\n").encode())
            response = json.loads(reader.readline())
            log.write(json.dumps({"request": request, "response": response}, ensure_ascii=False) + "\n")
            assert response.get("type") == "ayaka_probe", response
            return response

        deadline = time.monotonic() + 10
        while True:
            conn.sendall(b'{"cmd":"get_combat","args":{}}\n')
            ready = json.loads(reader.readline())
            if ready.get("phase") == "Play": break
            assert time.monotonic() < deadline, ready
            time.sleep(.05)
        probe({"op": "reset"})
        before = probe({"op": "spawn", "entry": "STS2_AYAKA_CARD_FROSTVEIL_GATE", "pile": "Hand"})
        after = probe({"op": "exhaust", "index": 0})
        assert after["registered_cards"] == before["registered_cards"] + 1, "copy missing from registered combat state"
        assert after["all_cards"] == before["all_cards"] + 1, "copy missing from combat instances"
        assert after["generated_gates"] == before["generated_gates"] + 1, "copy missing from generated history"
        assert after["exhausted_gates"] == before["exhausted_gates"] + 1, "original missing from exhausted history"
        assert after["piles"]["Exhaust"][0]["damage"] == 5, "exhaust changed original damage"
        assert after["piles"]["Discard"][0]["damage"] == 6, "copy lost its +1 growth"
        ui = {p["name"]: p for p in after["ui_piles"]}
        assert ui["DiscardPile"]["count"] == len(after["piles"]["Discard"]), "discard UI counter missed generated copy"
        assert ui["DiscardPile"]["label"] == str(len(after["piles"]["Discard"])), "discard UI label stale"
        assert ui["ExhaustPile"]["count"] == len(after["piles"]["Exhaust"]), "original exhaust UI counter stale"
        print("PASS V01: copied gate is registered, grows by 1 and updates the real discard UI count/label")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--port", type=int, required=True)
    parser.add_argument("--evidence", type=Path, required=True)
    opts = parser.parse_args()
    run(opts.port, opts.evidence)
