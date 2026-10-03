"""NEW safe Python transcription of a bounded GS configuration byte contract.

Not a GS execution/emulation, complete loader, or production server module.
Original class names are retained; Python method names are semantic aliases.
See CONTRACT.md for addresses, exclusions and deliberate safety differences.
"""
import re

MAX_INPUT = 8 * 1024 * 1024  # NEW resource bound, not an original GS constant.
MAX_CELLS = 1_000_000         # NEW bound on the original dense table layout.


def raw_bytes(value):
    if not isinstance(value, bytes):
        raise TypeError("raw bytes required; choose display encoding separately")
    if b"\0" in value:
        raise ValueError("embedded NUL outside supported safe subset")
    return value


def input_bytes(value):
    raw_bytes(value)
    if len(value) > MAX_INPUT:
        raise ValueError("NEW input-size limit")
    return value


def capacity_bound(capacity):
    if type(capacity) is not int or not 1 <= capacity <= MAX_INPUT:
        raise ValueError("NEW positive bounded output capacity")


def c_string(value, capacity):
    """Logical output before terminating NUL, not the entire C destination buffer."""
    raw_bytes(value)
    capacity_bound(capacity)
    return value[:capacity - 1]


def ini_hash(value):
    """0xf5744e: signed char arithmetic; no path/case normalization."""
    raw_bytes(value)
    h = 0
    for i, c in enumerate(value, 1):
        c = c if c < 128 else c - 256
        h = (h + i * c) & 0xffffffff
        if h >= 0x8000000b:
            h -= 0x8000000b
        h = (-17 * h) & 0xffffffff
    return h ^ 0x12345678


def atoi_defined(value):
    """Defined signed-32-bit atoi subset; overflow is explicitly rejected."""
    raw_bytes(value)
    match = re.match(rb"[ \t\n\r\v\f]*([+-]?[0-9]+)", value)
    result = int(match.group(1)) if match else 0
    if not -(1 << 31) <= result < (1 << 31):
        raise ValueError("atoi overflow outside supported safe subset")
    return result


class KIniFile:
    """Plain byte parser/getters; not the original C++ class implementation."""
    def __init__(self, data):
        input_bytes(data)
        self.sections = {}
        section = b"[MAIN]"
        for line in re.split(rb"[\r\n]", data):
            if not line:
                continue
            first = line[0]
            if (65 <= first <= 90 or 97 <= first <= 122 or
                    48 <= first <= 57 or first in b"$._-"):
                if b"=" not in line:
                    raise ValueError("accepted key line without '=' is unsafe in GS")
                key, value = line.split(b"=", 1)
                self.sections.setdefault(ini_hash(section), {})[ini_hash(key)] = value
            elif first == 91:
                section = line[:63]  # original 64-byte local including final NUL

    @staticmethod
    def _section(section):
        raw_bytes(section)
        normalized = section if section.startswith(b"[") else b"[" + section + b"]"
        if len(normalized) > 63:
            raise ValueError("NEW guard for original fixed-size section stack buffer")
        return normalized

    def get_string(self, section, key, default=b"", capacity=4096):
        capacity_bound(capacity)
        key_hash = ini_hash(key)
        values = self.sections.get(ini_hash(self._section(section)), {})
        if key_hash in values:
            return 1, c_string(values[key_hash], capacity)
        # 0xf57dc9 tests the caller's capacity, not the default string's length.
        if default is None or capacity > 4096:
            return 0, b""
        return 0, c_string(default, capacity)

    def get_integer(self, section, key, default=0):
        if type(default) is not int or not -(1 << 31) <= default < (1 << 31):
            raise ValueError("signed 32-bit default required")
        status, value = self.get_string(section, key, None, 32)
        return (status, atoi_defined(value)) if status else (0, default)


class KTabFile:
    """0xf5a90c plain-table subset; pre-load transformation is NOT implemented."""
    def __init__(self, data):
        input_bytes(data)
        rows, offset, n, widest = [], 0, len(data), 0
        while offset < n:
            row = []
            while offset < n:
                begin = offset
                while offset < n and data[offset] not in (9, 10, 13):
                    offset += 1
                row.append(data[begin:offset])
                if len(row) > MAX_CELLS:
                    raise ValueError("NEW column limit")
                if offset == n:
                    break
                delimiter = data[offset]
                offset += 1
                if offset == n:
                    break  # final TAB does not add a new cell in original loop
                if delimiter in (10, 13):
                    if delimiter == 13 and data[offset] == 10:
                        offset += 1
                    break
            widest = max(widest, len(row))
            rows.append(row)
            if len(rows) * widest > MAX_CELLS:
                raise ValueError("NEW dense cell-count limit")
        self.rows = rows
        self.row_count, self.column_count = len(rows), widest

    def get_string(self, row, column, default=b"", capacity=4096):
        raw_bytes(default)
        capacity_bound(capacity)
        if type(row) is not int or type(column) is not int:
            raise TypeError("integer one-based indices required")
        if not 1 <= row <= self.row_count or not 1 <= column <= self.column_count:
            return 0, c_string(default, capacity)
        cells = self.rows[row - 1]
        value = cells[column - 1] if column <= len(cells) else b""
        if not value:
            return -1, c_string(default, capacity)
        return 1, c_string(value, capacity)

    def find_row(self, name):
        raw_bytes(name)
        for row in range(1, self.row_count + 1):
            status, value = self.get_string(row, 1, capacity=128)
            if status == 1 and value == name:
                return row
        return -1

    def find_column(self, name):
        raw_bytes(name)
        for column in range(1, self.column_count + 1):
            status, value = self.get_string(1, column, capacity=128)
            if status == 1 and value == name:
                return column
        return -1


def backend_order(flag, mode_arg1=0, mode_arg2=0):
    """0xf55a87 semantic backend labels. Does not read any filesystem."""
    if mode_arg1 or mode_arg2:
        return ("KAloneFile",)
    return ("KPackFile", "KAloneFile") if flag else ("KAloneFile", "KPackFile")


def loose_attempts(resolved_path):
    """0xf81030 / 0xf810da after root resolution; second attempt only if first fails."""
    raw_bytes(resolved_path)
    path = resolved_path.replace(b"\\", b"/")
    lower = bytes(c + 32 if 65 <= c <= 90 else c for c in path)
    return path, lower
