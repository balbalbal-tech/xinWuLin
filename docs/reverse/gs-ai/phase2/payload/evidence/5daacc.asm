
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005daacc:
  5daacc:	55                   	push   rbp
  5daacd:	48 89 e5             	mov    rbp,rsp
  5daad0:	48 83 ec 10          	sub    rsp,0x10
  5daad4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5daad8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5daadc:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5daae0:	84 c0                	test   al,al
  5daae2:	7e 44                	jle    5dab28
  5daae4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5daae8:	0f b6 40 79          	movzx  eax,BYTE PTR [rax+0x79]
  5daaec:	0f be c0             	movsx  eax,al
  5daaef:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  5daaf3:	48 63 d0             	movsxd rdx,eax
  5daaf6:	48 89 d0             	mov    rax,rdx
  5daaf9:	48 01 c0             	add    rax,rax
  5daafc:	48 01 d0             	add    rax,rdx
  5daaff:	48 c1 e0 03          	shl    rax,0x3
  5dab03:	c7 04 08 00 00 00 00 	mov    DWORD PTR [rax+rcx*1],0x0
  5dab0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab0e:	48 89 c7             	mov    rdi,rax
  5dab11:	e8 2e 00 00 00       	call   5dab44
  5dab16:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab1a:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5dab1e:	8d 50 ff             	lea    edx,[rax-0x1]
  5dab21:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab25:	88 50 78             	mov    BYTE PTR [rax+0x78],dl
  5dab28:	c9                   	leave
  5dab29:	c3                   	ret
