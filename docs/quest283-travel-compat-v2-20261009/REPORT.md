# Internal quest283 compatibility v2

This remains an internal transaction slice: quest283 has no Host opcode/NPC registration and the existing travel feature remains default off. The exact d922 baseline and the seven owned production files are inherited from the preserved v1 candidate. Only two of those seven change in v2.

Independent review identified a missing relationship, not a missing checksum: after a real quest acceptance and later pure basic damage, a copied acceptance could be rehashed with a later timestamp, or with only its actor/player revision axis moved after the damage, while existing independent histories remained individually plausible. This is a consistency check over stored records, not a claim of resisting arbitrary coordinated save rewriting.

The fix checks each of at most two quest receipts against every retained damage receipt. Either both quest output revisions precede the damage's input revisions and quest time is no later, or both damage output revisions precede the quest inputs and damage time is no later. Equal milliseconds remain valid for distinct ordered steps. Legacy RabbitHit records contain only player revisions, so only their actual player/time evidence is checked. No actor revision is invented. Existing bounded receipt/history validation remains active. Captured historical owners and prefixes still validate recursively through their existing bounded structure.

LiveRabbit's staging fence also prevents an input clock earlier than the latest committed quest receipt before applying damage. No persisted prefix, EXP balance, skill, growth receipt, source event, map/FightState or return reservation is rewritten.

New tests use both previously earned fixtures, real login/Ready/navigation/acceptance/basic attack, then copy those genuine states for adversarial mutations. Every case runs static validation and a separately instantiated cold BusinessStore before asserting either result. A nonlethal basic step isolates chronology from EXP. Tests retain valid same-millisecond orderings and captured prefixes. All earlier six lesson/quest orderings, real pre/post-completion rabbit deaths, pending-cast cold acceptance, capacity, identity and previous atomic/travel/Host recovery suites are rerun on the final source.

The old71 manifest and source tree are never modified. The red tree is byte-equal to that old production/resource tree and runs the exact same new tests as green. Raw red output is retained, including both static and cold outcomes.

## Author final runs

{
  "compatibility": {
    "report": "full-01.json",
    "checks": 721,
    "sha256": "89120200c781a16803e569446f53218a2d1901454bf1727396daeaecc07fca9d"
  },
  "atomic": {
    "report": "final-atomic.json",
    "checks": 564,
    "sha256": "8cb4f8d2639a0b5e1348f91bd3f557fd9bf56a900c233acbbc05a44964742bb7"
  },
  "travel": {
    "report": "final-travel.json",
    "checks": 833,
    "sha256": "5b546310ca393ae83302ff80f472be06c8d6dc9151843a86cf15bd20f7b85397"
  },
  "hostGate": {
    "report": "final-gate.json",
    "checks": 188,
    "sha256": "ead439f4ed99b632a81429a963250c356df81a0959b49533483a311595866cf8"
  }
}

All final processes exited. The prior-v1 directory preserves historical697 evidence and its earlier LiveRabbit EXP red/green; it is not the final v2 source. Current acceptance is contingent on independent review. No publication or CI pass is claimed.
