
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a35c3 <_ZN12KGlobalValueD1Ev@@Base+0xcf>:
  8a35c3:	55                   	push   rbp
  8a35c4:	48 89 e5             	mov    rbp,rsp
  8a35c7:	8b 05 53 71 5f 02    	mov    eax,DWORD PTR [rip+0x25f7153]        # 2e9a720 <Lua_mapFuncLib@@Base+0x20840>
  8a35cd:	85 c0                	test   eax,eax
  8a35cf:	75 0c                	jne    8a35dd <_ZN12KGlobalValueD1Ev@@Base+0xe9>
  8a35d1:	c7 05 45 71 5f 02 01 	mov    DWORD PTR [rip+0x25f7145],0x1        # 2e9a720 <Lua_mapFuncLib@@Base+0x20840>
  8a35d8:	00 00 00 
  8a35db:	eb 01                	jmp    8a35de <_ZN12KGlobalValueD1Ev@@Base+0xea>
  8a35dd:	90                   	nop
  8a35de:	c9                   	leave
  8a35df:	c3                   	ret
