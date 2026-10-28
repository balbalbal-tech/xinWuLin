
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005daa8e:
  5daa8e:	55                   	push   rbp
  5daa8f:	48 89 e5             	mov    rbp,rsp
  5daa92:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5daa96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5daa9a:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5daa9e:	84 c0                	test   al,al
  5daaa0:	7e 23                	jle    5daac5
  5daaa2:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  5daaa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5daaaa:	0f b6 40 79          	movzx  eax,BYTE PTR [rax+0x79]
  5daaae:	48 0f be d0          	movsx  rdx,al
  5daab2:	48 89 d0             	mov    rax,rdx
  5daab5:	48 01 c0             	add    rax,rax
  5daab8:	48 01 d0             	add    rax,rdx
  5daabb:	48 c1 e0 03          	shl    rax,0x3
  5daabf:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5daac3:	eb 05                	jmp    5daaca
  5daac5:	b8 00 00 00 00       	mov    eax,0x0
  5daaca:	c9                   	leave
  5daacb:	c3                   	ret
