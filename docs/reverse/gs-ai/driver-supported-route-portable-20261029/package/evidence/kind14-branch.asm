
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa78e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec0>:
  5aa78e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa792:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa798:	83 f8 0e             	cmp    eax,0xe
  5aa79b:	0f 85 0e 01 00 00    	jne    5aa8af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78fe1>
