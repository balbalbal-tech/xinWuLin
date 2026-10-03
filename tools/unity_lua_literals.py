"""Extract constant Lua return tables with a tiny non-executing grammar.

Only numbers, strings, booleans, nil and table constructors are accepted. No
variables, calls, arithmetic, conditions, loops, bytecode or Lua runtime.
"""
from __future__ import annotations
import re
from decode_unity_worlddb import DecodeError

_TOKEN = re.compile(r'''\s+|--\[\[[\s\S]*?\]\]|--[^\n]*|(?P<number>-?\d+(?:\.\d*)?(?:[eE][+-]?\d+)?)|(?P<string>"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*')|(?P<name>[A-Za-z_]\w*)|(?P<punct>[{}\[\],;=])''')


class LiteralParser:
    def __init__(self, source):
        self.tokens = []
        pos = 0
        while pos < len(source):
            match = _TOKEN.match(source, pos)
            if not match:
                raise DecodeError(f'Non-literal Lua token at {pos}: {source[pos:pos+24]!r}')
            if match.lastgroup:
                self.tokens.append((match.lastgroup, match[0]))
            pos = match.end()
        self.pos = 0

    def peek(self, value=None):
        token = self.tokens[self.pos][1] if self.pos < len(self.tokens) else None
        return token == value if value is not None else token

    def take(self, value=None):
        if self.pos >= len(self.tokens):
            raise DecodeError('Unexpected end of Lua literal')
        token = self.tokens[self.pos]
        if value is not None and token[1] != value:
            raise DecodeError(f'Expected {value!r}, found {token[1]!r}')
        self.pos += 1
        return token

    def value(self):
        if self.peek('{'):
            return self.table()
        kind, value = self.take()
        if kind == 'number':
            return float(value) if any(c in value for c in '.eE') else int(value)
        if kind == 'string':
            # Known simple Lua escapes, no interpreter or eval.
            def unescape(match):
                char = match[1]
                mapping = {'n': '\n', 'r': '\r', 't': '\t', '\\': '\\', '"': '"', "'": "'"}
                if char not in mapping:
                    raise DecodeError(f'Unsupported Lua escape \\{char}')
                return mapping[char]
            return re.sub(r'\\(.)', unescape, value[1:-1])
        if value in ('true', 'false', 'nil'):
            return {'true': True, 'false': False, 'nil': None}[value]
        raise DecodeError(f'Non-literal Lua expression {value!r}')

    def table(self):
        self.take('{')
        array, fields, indexed = [], {}, []
        while not self.peek('}'):
            if self.pos + 1 < len(self.tokens) and self.tokens[self.pos][0] == 'name' and self.tokens[self.pos + 1][1] == '=':
                key = self.take()[1]
                self.take('=')
                if key in fields:
                    raise DecodeError(f'Duplicate Lua field {key}')
                fields[key] = self.value()
            elif self.peek('['):
                self.take('[')
                key = self.value()
                self.take(']')
                self.take('=')
                if isinstance(key, str):
                    if key in fields or key in ('$array', '$indexed'):
                        raise DecodeError(f'Duplicate/reserved Lua field {key}')
                    fields[key] = self.value()
                elif isinstance(key, (int, float)) and not isinstance(key, bool):
                    if any(entry['key'] == key for entry in indexed):
                        raise DecodeError(f'Duplicate numeric Lua key {key}')
                    indexed.append({'key': key, 'value': self.value()})
                else:
                    raise DecodeError('Unsupported explicit Lua table key type')
            else:
                array.append(self.value())
            if self.peek(',') or self.peek(';'):
                self.take()
            elif not self.peek('}'):
                raise DecodeError('Expected Lua table separator')
        self.take('}')
        if indexed:
            if any(isinstance(entry['key'], int) and 1 <= entry['key'] <= len(array) for entry in indexed):
                raise DecodeError('Overlapping explicit and implicit Lua array keys')
            fields['$indexed'] = indexed
        if fields:
            if array:
                fields['$array'] = array
            return fields
        return array


def extract_literal_functions(source: str):
    functions = list(re.finditer(r'(?m)^\s*function\s+(\w+)\s*\(([^)]*)\)', source))
    result, unsupported, seen = {}, [], set()
    for index, match in enumerate(functions):
        name = match[1]
        if name == 'main':
            # Dispatch is deliberately not interpreted.
            continue
        end = functions[index + 1].start() if index + 1 < len(functions) else len(source)
        body = source[match.end():end].strip()
        if name in seen:
            result.pop(name, None)
            unsupported.append({'function': name, 'reason': 'duplicate function definition; not choosing a version'})
            continue
        seen.add(name)
        try:
            parser = LiteralParser(body)
            parser.take('return')
            result[name] = parser.value()
            parser.take('end')
            if parser.pos != len(parser.tokens):
                raise DecodeError('Extra non-literal function statements')
        except DecodeError as error:
            result.pop(name, None)
            unsupported.append({'function': name, 'reason': str(error)})
    return {'literalFunctions': result, 'unsupportedFunctions': unsupported,
            'mainDispatchInterpreted': False, 'executed': False}
