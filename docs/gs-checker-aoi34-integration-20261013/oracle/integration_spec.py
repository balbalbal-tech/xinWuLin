#!/usr/bin/env python3
"""Independent source-spec composition. No target ISA, ELF execution, SDK or C# imports.
AOI rules cite frozen original disassembly; old ten-slot source oracle is reused unchanged.
"""
import importlib.util, os, pathlib, sys
HERE=pathlib.Path(__file__).resolve().parent
ROOT=pathlib.Path(os.environ.get('GS_SOURCE_ROOT',str(HERE/'source-root') if (HERE/'source-root').is_dir() else '/workspace/scratch/82170c2f696a'))
BASE=ROOT/'gs-checker-composition-oracle-20261013'
sys.path.insert(0,str(BASE))
import source_model as old
hx=old.hx; sx=old.sx; Fault=old.route.BoundaryFault
GG=0x1e8e4c8; GF=0x1e8c9e8; GS=0x1e8df68

def source_aoi(read,send,owner,npc,packet,length,budget):
    """64844a/6d1478 + 4f230c and pool leaves, in source load order.
    Scoped to constructed KNpc/default-null34. Unsupported domain errors are NEW.
    """
    if npc==0 or packet is None:return
    if not packet:raise Fault('NEW_EMPTY_PRESENT_PACKET')
    if packet[0]!=0x34:raise Fault('NEW_UNSUPPORTED_OPCODE')
    vptr=read(npc,8)
    if read(vptr+0x10,8)!=0x5d74e8:raise Fault('NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET')
    world=sx(read(npc+0x74,4),32);ri=sx(read(npc+0x7c,4),32)
    if ri<0:return
    st=read(GS,8);wa=read(st,8);worldptr=wa+world*0xc70
    def nxt(node):
        if read(node+8,8)==0:return 0
        p=read(node+8,8)
        if read(p+8,8)==0:return 0
        return read(node+8,8)
    def pool(p,idx):
        if idx<0:return 0
        if idx>=sx(read(p+8,4),32):return 0
        arr=read(p,8);return read(arr+idx*8,8)
    left=budget
    def region(addr):
        nonlocal left
        # Head is intentionally before left>0 for both lists, including later regions.
        node=nxt(addr+0xc8)
        while node and left>0:
            idx=sx(read(node+0x18,4),32)
            g=read(GG,8);pp=read(g+0x12a9e0,8);p=pool(pp,idx)
            ni=sx(read(p+0x178,4),32)
            g=read(GG,8);np=read(g+0x12a9e8,8);receiver=pool(np,ni)
            link=sx(read(p+0x2fc,4),32)
            eligible=(link>=0 and read(p+0x8720c,4)&4==0) or receiver==npc
            if eligible:
                if packet[0]!=0x34:raise Fault('NEW_UNSUPPORTED_OPCODE')
                f=read(GF,8)
                if f!=owner:raise Fault('NEW_CONSTRUCTOR_OWNER_CHANGED')
                if read(f+0x2950+0x340,8)!=0:raise Fault('NEW_NON_NULL_MODIFIER34')
                g=read(GG,8);sender=read(g+0x130b20,8)
                link=sx(read(p+0x2fc,4),32)
                send(sender,link,packet,length)
            left-=1;node=nxt(node)
        node=nxt(addr+0xf8)
        while node and left>0:
            idx=sx(read(node+0x18,4),32)
            g=read(GG,8);sp=read(g+0x1307a8,8);p=pool(sp,idx)
            link=sx(read(p+0x150,4),32)
            if link>=0 and read(p+0x198,4)!=0:
                g=read(GG,8);sender=read(g+0x130b20,8)
                link=sx(read(p+0x150,4),32)
                send(sender,link,packet,length)
            left-=1;node=nxt(node)
    regions=read(worldptr+0x18,8);region(regions+ri*0x1f88)
    for k in range(8):
        current=read(worldptr+0x18,8)+ri*0x1f88
        neighbor=sx(read(current+0x128+4*k,4),32)
        if neighbor<0:continue
        targets=read(worldptr+0x18,8)
        current=read(worldptr+0x18,8)+ri*0x1f88
        neighbor=sx(read(current+0x128+4*k,4),32)
        region(targets+neighbor*0x1f88)

class Integrated(old.Composition):
    def __init__(self,case):
        super().__init__(case)
        self.active_packet=None;self.direct_count=0
    def boundary(self,kind,packet,**identity):
        if kind!='aoi64844a':
            assert kind=='direct130b20'
            self.direct_count+=1
            e={'event':kind,**identity,'packet_hex':packet.hex(),'length':len(packet),'state':self.state()}
            if self.active_packet is not None:e['same_aoi_backing']=packet is self.active_packet
            self.events.append(e)
            opts=self.case.get('boundaries',{})
            if opts.get('direct_throw') or opts.get('direct_throw_at')==self.direct_count:
                e['fault']='NEW_BOUNDARY_THROW';raise Fault('NEW_BOUNDARY_THROW')
            e['return_int']=opts.get('direct_return',0)
            return
        # Observation around REAL adapter entrance; never a substitute whole-AOI sender.
        e={'event':kind,**identity,'packet_hex':packet.hex(),'length':len(packet),'state':self.state()}
        self.events.append(e);self.active_packet=packet
        def send(sender,link,p,length):
            assert length==len(p)
            self.boundary('direct130b20',p,sender=hx(sender),link=link)
        try:
            source_aoi(self.read,send,int(self.case['aoi_owner'],16),int(identity['npc'],16),packet,len(packet),identity['budget'])
            self.events.append({'event':'aoi_return','packet_hex':packet.hex(),'length':len(packet),'state':self.state()})
        finally:
            # Observer lifetime cleanup only. No source/checker state clear on failure.
            self.active_packet=None

def run(case):return Integrated(case).run()
