
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa8af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78fe1>:
  5aa8af:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8b3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aa8b6:	85 c0                	test   eax,eax
  5aa8b8:	0f 8e f3 05 00 00    	jle    5aaeb1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e3>
  5aa8be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8c2:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8c8:	25 00 02 00 00       	and    eax,0x200
  5aa8cd:	85 c0                	test   eax,eax
  5aa8cf:	0f 85 df 05 00 00    	jne    5aaeb4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e6>
  5aa8d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8d9:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8df:	25 00 00 00 10       	and    eax,0x10000000
  5aa8e4:	85 c0                	test   eax,eax
  5aa8e6:	74 6f                	je     5aa957 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79089>
