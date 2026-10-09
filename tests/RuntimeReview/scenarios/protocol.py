"""Serial Harness adapter for isolated game fixtures and observations."""
import json
import socket
import time

class Session:
    def __init__(self, port, log):
        self.conn = socket.create_connection(('127.0.0.1', port), timeout=15)
        self.conn.settimeout(30)
        self.reader = self.conn.makefile('r', encoding='utf-8')
        self.log = log

    def rpc(self, cmd, args=None):
        request = {'cmd': cmd, 'args': args or {}}
        self.conn.sendall((json.dumps(request) + '\n').encode())
        result = json.loads(self.reader.readline())
        self.log.write(json.dumps({'request': request, 'response': result}, ensure_ascii=False) + '\n')
        self.log.flush()
        assert result.get('type') != 'error', result
        return result

    def probe(self, op, **args):
        return self.rpc('ayaka_probe', {'op': op, **args})

    def spawn(self, name, pile='Hand', count=1):
        return self.probe('spawn', entry='STS2_AYAKA_CARD_' + name, pile=pile, count=count)

    def play(self, name):
        combat = self.rpc('get_combat')
        card = next(c for c in combat['hand'] if c['id'] == 'CARD.STS2_AYAKA_CARD_' + name)
        args = {'card': card['uid']}
        if card['target_type'] == 'AnyEnemy':
            args['target'] = next(e['uid'] for e in combat['enemies'] if e['targetable'])
        return self.rpc('play_card', args)

    def wait_play(self):
        deadline = time.monotonic() + 10
        state = self.rpc('get_combat')
        while state.get('phase') != 'Play' and time.monotonic() < deadline:
            time.sleep(.05)
            state = self.rpc('get_combat')
        assert state.get('phase') == 'Play', state

    def prepare(self, kind=None):
        self.wait_play()
        before = self.probe('reset')
        if kind and before['next'] != kind:
            self.probe('spawn', entry='SLIMED', pile='Hand')
            combat = self.rpc('get_combat')
            uid = next(c['uid'] for c in combat['hand'] if c['id'] == 'CARD.SLIMED')
            self.rpc('play_card', {'card': uid})
        return self.probe('snapshot')

    def zero(self, response, expected_source, choices=1, *, cancel=False):
        for _ in range(choices):
            choice = self.choice(response)
            assert choice['min'] == 0 and choice['max'] > 0 and choice['cancelable'], choice
            assert choice.get('source') is None or choice['source'].endswith(expected_source), choice
            assert '0' in choice['prompt'], choice
            response = self.rpc('cancel_selection') if cancel else self.rpc('select_cards', {'cards': []})
        return self.probe('snapshot')

    def choice(self, response):
        deadline = time.monotonic() + 10
        while 'card_select' not in response and time.monotonic() < deadline:
            time.sleep(.05)
            response = self.rpc('get_state')
        assert 'card_select' in response, response
        return response['card_select']

    def raw(self, entry, pile='Hand', count=1):
        return self.probe('spawn', entry=entry, pile=pile, count=count)

    def combat(self):
        return self.rpc('get_combat')

    def play_raw(self, entry):
        state = self.combat()
        card = next(c for c in state['hand'] if c['id'] == 'CARD.' + entry)
        args = {'card': card['uid']}
        if card['target_type'] == 'AnyEnemy':
            args['target'] = next(e['uid'] for e in state['enemies'] if e['targetable'])
        return self.rpc('play_card', args)

    def power(self, name, amount=1):
        return self.probe('power', name=name, amount=amount)

    def amount(self, suffix):
        return sum(p['amount'] for p in self.combat()['player_powers'] if p['id'].endswith(suffix))

    def has_power(self, suffix):
        return any(p['id'].endswith(suffix) for p in self.combat()['player_powers'])

    def clean(self, kind=None):
        snapshot = self.prepare(kind)
        for index, enemy in enumerate(self.combat()['enemies'], 1):
            for power in enemy['powers']:
                if power['id'] == 'POWER.VULNERABLE_POWER':
                    self.rpc('debug_console', {'command': f'power VULNERABLE_POWER {-power["amount"]} {index}'})
        return snapshot

    def fight(self, encounter=None):
        self.rpc('debug_console', {'command': 'fight ' + encounter if encounter else 'room Monster'})
        deadline = time.monotonic() + 10
        while self.combat()['phase'] != 'Play' and time.monotonic() < deadline:
            time.sleep(.05)
        return self.probe('reset')
