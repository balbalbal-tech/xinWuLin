
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa0a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787d6>:
  5aa0a4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	8b 90 e8 18 00 00    	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	48 8b 05 13 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4413]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0b5:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	39 c2                	cmp    edx,eax
  5aa0ba:	0f 84 df 0d 00 00    	je     5aae9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d1>
  5aa0c0:	48 8b 05 01 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4401]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0c7:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	89 90 e8 18 00 00    	mov    DWORD PTR [rax+0x18e8],edx
  5aa0d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0d8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0de:	83 f8 0b             	cmp    eax,0xb
  5aa0e1:	0f 84 bb 0d 00 00    	je     5aaea2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d4>
  5aa0e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0eb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0f1:	83 f8 04             	cmp    eax,0x4
  5aa0f4:	0f 85 94 06 00 00    	jne    5aa78e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec0>
