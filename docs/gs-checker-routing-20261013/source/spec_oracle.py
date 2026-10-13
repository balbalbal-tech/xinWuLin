#!/usr/bin/env python3
"""Independent handwritten source contract. No candidate import/native execution.
Only source-bound algorithms over supplied bytes; not an x86 emulator.
"""
import struct

GOT_VARIABLE = 0x1e8e4c8
GOT_FUNCTION = 0x1e8c9e8
CHECKER_SIZE = 448

def sx(v, bits): return v if v < (1 << (bits-1)) else v - (1 << bits)
def hx(v): return f'0x{v:016x}'

class BoundaryFault(Exception): pass

class Spec:
    def __init__(self, case):
        self.case = case
        self.c = bytearray.fromhex(case['checker_hex'])
        assert len(self.c) == CHECKER_SIZE
        self.m = {}
        for seg in case['memory']:
            for off, value in enumerate(bytes.fromhex(seg['hex'])):
                addr = int(seg['address'], 16)+off
                assert addr not in self.m, 'overlapping input segments'
                self.m[addr] = value
        self.events = []
        self.built = []
        self.read_count = 0
        self.tape_used = []

    def getc(self, off, width): return int.from_bytes(self.c[off:off+width], 'little')
    def putc(self, off, width, value): self.c[off:off+width] = (value % (1 << (8*width))).to_bytes(width, 'little')
    def patch(self, patches):
        for p in patches:
            off = p['offset']; b = bytes.fromhex(p['hex']); assert 0 <= off and off+len(b) <= 448
            self.c[off:off+len(b)] = b

    def read(self, addr, width):
        addr %= 1 << 64
        self.read_count += 1
        event = {'event':'read','read_index':self.read_count,'address':hx(addr),'width':width,'checker_hex':self.c.hex()}
        script = next((x for x in self.case.get('read_tape', []) if x['read_index'] == self.read_count), None)
        if script:
            self.tape_used.append(self.read_count)
            assert int(script['address'],16) == addr and script['width'] == width, ('tape order/address mismatch', event, script)
        fault = script.get('fault') if script else None
        if not fault:
            if script and 'value_hex' in script:
                value = int(script['value_hex'],16)
            else:
                try:
                    value = sum(self.m[addr+i] << (8*i) for i in range(width))
                except KeyError:
                    fault = 'NEW_UNMAPPED_READ'
        if fault:
            event['fault'] = fault; self.events.append(event)
            raise BoundaryFault(fault)
        assert 0 <= value < (1 << (8*width))
        event['value_hex'] = f'{value:0{width*2}x}'
        self.events.append(event)
        if script and script.get('after_checker_patches'):
            self.patch(script['after_checker_patches'])
            event['checker_hex_after_injection'] = self.c.hex()
        return value

    def pool(self, pool, raw_index):
        index = sx(raw_index,32)
        if index < 0: return 0
        count = sx(self.read(pool+8,4),32)
        if count <= index: return 0
        table = self.read(pool,8)
        return self.read(table+8*index,8)

    def read_owner_link(self):
        return sx(self.read(self.getc(0x1a0,8)+0x2fc,4),32)

    def resolve_npc(self):
        # Separate direct checker read: must never reuse read_owner_link's owner.
        owner = self.getc(0x1a0,8)
        index = self.read(owner+0x178,4)
        global_var = self.read(GOT_VARIABLE,8)
        pool = self.read(global_var+0x12a9e8,8)
        return self.pool(pool,index)

    def outer_gate(self):
        link = self.read_owner_link()
        if link < 0: return {'outcome':'NegativeLink','npc':None}
        npc = self.resolve_npc()
        if not npc: return {'outcome':'MissingNpc','npc':None}
        return {'outcome':'Resolved','npc':hx(npc)}

    def whole_owner(self,npc):
        if (self.read(npc+0x138,4) & 0x200) == 0: return 0
        index = self.read(npc+0x13c,4)
        global_var = self.read(GOT_VARIABLE,8)
        pool = self.read(global_var+0x12a9e0,8)
        return self.pool(pool,index)

    def boundary(self, kind, packet, **identity):
        opts = self.case.get('boundaries',{})
        event = {'event':kind, **identity, 'packet_hex':packet.hex(), 'length':len(packet), 'checker_hex':self.c.hex()}
        self.events.append(event)
        if kind == 'aoi64844a':
            for patch in opts.get('aoi_packet_patches',[]):
                off=patch['offset']; b=bytes.fromhex(patch['hex']); packet[off:off+len(b)] = b
            if opts.get('aoi_packet_patches'): event['packet_hex_after_boundary'] = packet.hex()
        prefix = 'aoi' if kind == 'aoi64844a' else 'direct'
        if opts.get(prefix+'_throw'):
            event['fault']='NEW_BOUNDARY_THROW'; raise BoundaryFault('NEW_BOUNDARY_THROW')
        if kind == 'direct130b20': event['return_int'] = opts.get('direct_return',0)

    def builder34(self, command, npc, count, route):
        assert 1 <= count <= 5
        # Private stack/header stores aren't an observable event. NPC read precedes pairs.
        raw_id=self.read(npc+8,4)
        packet=bytearray([0x34])+bytearray((8+4*count).to_bytes(4,'little'))+bytearray(raw_id.to_bytes(4,'little'))
        for i in range(count):
            packet += self.getc(0x1a8+4*i,2).to_bytes(2,'little')
            packet += self.getc(0x1aa+4*i,2).to_bytes(2,'little')
        self.built.append(packet.hex())
        if route == 'Aoi':
            self.boundary('aoi64844a',packet,command=hx(command),npc=hx(npc),budget=100)
            return
        assert route == 'Self'
        if (self.read(npc+0x138,4)&0x200)==0: return
        first=self.whole_owner(npc)
        if first == 0: return
        if self.read(first+0x178,4)==0: return
        global_var=self.read(GOT_VARIABLE,8)
        sender=self.read(global_var+0x130b20,8)
        second=self.whole_owner(npc)
        # No invented null-owner check or signed-negative connection test here.
        link=sx(self.read(second+0x2fc,4),32)
        self.boundary('direct130b20',packet,sender=hx(sender),link=link)

    def dispatch34(self,npc,count,route):
        command=(self.read(GOT_FUNCTION,8)+0x2950) % (1<<64)
        self.builder34(command,npc,count,route)

    def slot9(self,npc):
        if not npc: return
        if self.read(npc+0x138,4)&0x200: self.whole_owner(npc) # deliberately ignore result
        for i in range(10):
            old=sx(self.getc(0x168+2*i,2),16)&0xffffffff
            value=self.read(npc+0x1c0+4*(0x191+i),4)
            if value == old: continue
            value=self.read(npc+0x1c0+4*(0x191+i),4)
            count=sx(self.getc(0x1bc,1),8)
            if count > 4: return
            assert count >= 0, 'outside normal helper domain'
            self.putc(0x168+2*i,2,value)
            self.putc(0x1a8+4*count,2,0x72+i)
            self.putc(0x1aa+4*count,2,value)
            self.putc(0x1bc,1,count+1)

    def tick(self, body):
        gate=self.outer_gate()
        if gate['outcome'] != 'Resolved': return gate['outcome']
        npc=int(gate['npc'],16)
        slot=sx(self.getc(0xa0,4),32)
        assert slot == body, 'This fixture oracle only composes real known slot8/slot9 bodies, not injected arbitrary no-ops'
        if body == 9: self.slot9(npc)
        # Native slot8 is genuinely empty.
        newslot=sx(self.getc(0xa0,4),32)+1
        self.putc(0xa0,4,newslot)
        if newslot > 9: self.putc(0xa0,4,0)
        count=sx(self.getc(0x1bc,1),8)
        if 1 <= count <= 5:
            self.dispatch34(npc,count,'Aoi' if self.getc(0xa0,4)==1 else 'Self')
        remain=sx(self.getc(0x1bc,1),8)
        if remain>5:
            self.events.append({'event':'excess_pending','signed_count':remain,'checker_hex':self.c.hex()})
            if self.case.get('boundaries',{}).get('diagnostic_throw'): raise BoundaryFault('NEW_BOUNDARY_THROW')
        self.putc(0x1bc,1,0)
        return 'Completed'

    def run(self):
        op=self.case['operation']; npc=int(self.case.get('npc','0x0'),16); ret=None; error=None
        try:
            if op=='outer_gate': ret=self.outer_gate()
            elif op=='read_owner_link': ret=self.read_owner_link()
            elif op=='resolve_npc': ret=hx(self.resolve_npc())
            elif op=='whole_owner': ret=hx(self.whole_owner(npc))
            elif op=='builder34': self.builder34(int(self.case['command'],16),npc,self.case['count'],self.case['route'])
            elif op=='dispatch34': self.dispatch34(npc,self.case['count'],self.case['route'])
            elif op=='slot9': self.slot9(npc)
            elif op=='tick_empty8': ret=self.tick(8)
            elif op=='tick_slot9': ret=self.tick(9)
            else: raise AssertionError('unknown operation')
        except BoundaryFault as ex: error=str(ex)
        assert self.tape_used == [x['read_index'] for x in self.case.get('read_tape',[])], ('unused or unsorted tape',self.case['id'])
        return {'events':self.events,'return':ret,'error':error,'checker_hex':self.c.hex(),
                'reference_constructed_packets':self.built,
                'constructed_packet_note':'Reference bytes only; production observable packet comparison is at external boundary. No private-stack instrumentation is claimed.'}

def run(case): return Spec(case).run()
