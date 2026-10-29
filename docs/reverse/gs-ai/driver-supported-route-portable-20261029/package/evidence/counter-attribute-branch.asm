
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa957 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79089>:
  5aa957:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa95b:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5aa961:	8d 50 01             	lea    edx,[rax+0x1]
  5aa964:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa968:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5aa96e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa972:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa978:	be 02 00 00 00       	mov    esi,0x2
  5aa97d:	48 89 c7             	mov    rdi,rax
  5aa980:	e8 b5 9e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aa985:	85 c0                	test   eax,eax
  5aa987:	0f 9e c0             	setle  al
  5aa98a:	84 c0                	test   al,al
  5aa98c:	0f 84 a5 00 00 00    	je     5aaa37 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79169>
