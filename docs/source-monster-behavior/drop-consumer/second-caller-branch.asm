
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b8057:
  5b8057:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b805e:	be 00 00 40 00       	mov    esi,0x400000
  5b8063:	48 89 c7             	mov    rdi,rax
  5b8066:	e8 77 c8 f1 ff       	call   4d48e2
  5b806b:	85 c0                	test   eax,eax
  5b806d:	0f 95 c0             	setne  al
  5b8070:	84 c0                	test   al,al
  5b8072:	0f 84 46 04 00 00    	je     5b84be
  5b8078:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b807f:	ba 00 00 00 00       	mov    edx,0x0
  5b8084:	be 00 00 40 00       	mov    esi,0x400000
  5b8089:	48 89 c7             	mov    rdi,rax
  5b808c:	e8 07 13 ff ff       	call   5a9398
  5b8091:	e9 28 04 00 00       	jmp    5b84be
  5b8096:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b809c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b80a3:	89 d1                	mov    ecx,edx
  5b80a5:	ba 00 00 00 00       	mov    edx,0x0
  5b80aa:	48 89 c6             	mov    rsi,rax
  5b80ad:	48 8b 05 14 64 8d 01 	mov    rax,QWORD PTR [rip+0x18d6414]        # 1e8e4c8
  5b80b4:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b80b8:	e8 7d 3d f1 ff       	call   4cbe3a
