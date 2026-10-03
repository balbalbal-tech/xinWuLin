"""NEW static selector transcription only; no cipher, file access, or original execution."""
from dataclasses import dataclass, field


@dataclass(frozen=True)
class RecoveredConfig:
    """Values after proven INI getters, not a new general INI parser.

    switch_status 0 means missing; count is already caller-defaulted to zero.
    paths maps X_i indices to (getter status, logical bytes), before 256-byte output truncation.
    """
    switch_status: int = 0
    switch_value: int = 0
    count: int = 0
    paths: dict = field(default_factory=dict)


class KAesSelector:
    """Original class prefix; all method names below are NEW semantic aliases.

    No key/material field exists. This object cannot transform content.
    """
    def __init__(self):
        self.inited = False
        self.decode_mode = False
        self.paths = []
        self.init_attempts = 0

    def recovered_initialize(self, config):
        self.init_attempts += 1
        if config is None:  # f75ec4..f75ed5: config open failed
            return False
        if not isinstance(config, RecoveredConfig):
            raise TypeError('only approved getter results are supported')
        if config.switch_status not in (0, 1):
            raise ValueError('invalid proven INI getter status')
        if not -(1 << 31) <= config.count < (1 << 31):
            raise ValueError('signed 32-bit count required')
        if config.count > 10000:
            raise ValueError('NEW safety cap; original loop bound is not clamped here')
        if config.switch_status:
            self.decode_mode = config.switch_value == 1
        for i in range(1, config.count + 1):
            status, value = config.paths.get(i, (0, b''))
            if status not in (0, 1) or not isinstance(value, bytes) or b'\0' in value:
                raise ValueError('unsupported getter result')
            if status and value:
                self.paths.append(value[:255])
        self.inited = True
        return True

    def recovered_get_instance(self, supplier):
        if not self.inited:
            self.recovered_initialize(supplier())
        return self.inited

    def recovered_select(self, raw_path, supplier):
        if raw_path is None:
            return False
        if not isinstance(raw_path, bytes) or b'\0' in raw_path:
            raise ValueError('raw NUL-free path bytes required')
        if not self.inited:
            self.recovered_initialize(supplier())
        return self.decode_mode and raw_path in self.paths

    def recovered_load_decision(self, raw_path, snapshots, *, table_open=True,
                                writable=False, byte_count=1, read_success=True):
        """Call-order model of f5a0d4/f5a394, not a loader or a file backend.

        Each cold init consumes one supplied config snapshot (None means failed open).
        Unknown/malformed config must be rejected upstream, not disguised as None.
        """
        if byte_count < 0:
            raise ValueError('NEW nonnegative byte-count guard')
        snapshots = iter(snapshots)
        def supply():
            try: return next(snapshots)
            except StopIteration: return None
        if not table_open:
            return dict(selected_transform=False, route='table-open-failed')
        if writable:
            return dict(selected_transform=False, route='writable-outside-scope')
        instance = self.recovered_get_instance(supply)
        selected = bool(instance and self.recovered_select(raw_path, supply))
        if byte_count == 0:
            return dict(selected_transform=selected, route='empty-table-success')
        if not read_success:
            return dict(selected_transform=selected, route='stream-read-failed')
        instance = self.recovered_get_instance(supply)
        route = 'unsupported-transform' if instance and selected else 'plain-parser'
        return dict(selected_transform=selected, route=route)
