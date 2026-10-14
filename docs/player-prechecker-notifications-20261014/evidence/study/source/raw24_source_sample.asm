
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e8251 <_ZN12KSubWorldSetD1Ev@@Base+0x153b>:
  6e8251:	48 8b 05 70 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6270]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8258:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e825b:	83 e0 0f                                        	and    eax,0xf
  6e825e:	85 c0                                           	test   eax,eax
  6e8260:	75 63                                           	jne    6e82c5 <_ZN12KSubWorldSetD1Ev@@Base+0x15af>
  6e8262:	bf 00 00 00 00                                  	mov    edi,0x0
  6e8267:	e8 6c 37 d6 ff                                  	call   44b9d8 <time@plt>
  6e826c:	48 89 45 a8                                     	mov    QWORD PTR [rbp-0x58],rax
  6e8270:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6e8274:	89 c2                                           	mov    edx,eax
  6e8276:	48 8b 05 4b 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a624b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e827d:	89 50 24                                        	mov    DWORD PTR [rax+0x24],edx
