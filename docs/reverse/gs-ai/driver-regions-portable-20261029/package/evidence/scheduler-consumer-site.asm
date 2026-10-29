
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005aaa37 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79169>:
  5aaa37:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa3b:	be 02 00 00 00       	mov    esi,0x2
  5aaa40:	48 89 c7             	mov    rdi,rax
  5aaa43:	e8 76 c4 02 00       	call   5d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>
  5aaa48:	85 c0                	test   eax,eax
  5aaa4a:	0f 94 c0             	sete   al
  5aaa4d:	84 c0                	test   al,al
  5aaa4f:	74 12                	je     5aaa63 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79195>
  5aaa51:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa55:	48 05 f8 0e 00 00    	add    rax,0xef8
  5aaa5b:	48 89 c7             	mov    rdi,rax
  5aaa5e:	e8 2f 09 fe ff       	call   58b392 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x59ac4>
  5aaa63:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa67:	48 89 c7             	mov    rdi,rax
  5aaa6a:	e8 5d 49 00 00       	call   5af3cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dafe>
