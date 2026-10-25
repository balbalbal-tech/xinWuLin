
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b7c2f:
  5b7c2f:	0f b6 85 77 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x89]
  5b7c36:	83 f0 01             	xor    eax,0x1
  5b7c39:	84 c0                	test   al,al
  5b7c3b:	74 29                	je     5b7c66
  5b7c3d:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b7c43:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c4a:	89 d1                	mov    ecx,edx
  5b7c4c:	ba 00 00 00 00       	mov    edx,0x0
  5b7c51:	48 89 c6             	mov    rsi,rax
  5b7c54:	48 8b 05 6d 68 8d 01 	mov    rax,QWORD PTR [rip+0x18d686d]        # 1e8e4c8
  5b7c5b:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b7c5f:	e8 d6 41 f1 ff       	call   4cbe3a
  5b7c64:	eb 41                	jmp    5b7ca7
  5b7c66:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c6d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b7c74:	00 
  5b7c75:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b7c7c:	00 
  5b7c7d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b7c84:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b7c8a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b7c90:	b9 00 00 00 00       	mov    ecx,0x0
  5b7c95:	ba 00 00 00 00       	mov    edx,0x0
  5b7c9a:	be 09 00 00 00       	mov    esi,0x9
  5b7c9f:	48 89 c7             	mov    rdi,rax
  5b7ca2:	e8 ab 4d ff ff       	call   5aca52
