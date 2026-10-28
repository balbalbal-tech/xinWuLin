
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005daa0c:
  5daa0c:	55                   	push   rbp
  5daa0d:	48 89 e5             	mov    rbp,rsp
  5daa10:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5daa14:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5daa18:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5daa1c:	3c 04                	cmp    al,0x4
  5daa1e:	7f 67                	jg     5daa87
  5daa20:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5daa24:	0f b6 40 79          	movzx  eax,BYTE PTR [rax+0x79]
  5daa28:	0f be d0             	movsx  edx,al
  5daa2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5daa2f:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5daa33:	0f be c0             	movsx  eax,al
  5daa36:	8d 0c 02             	lea    ecx,[rdx+rax*1]
  5daa39:	ba 67 66 66 66       	mov    edx,0x66666667
  5daa3e:	89 c8                	mov    eax,ecx
  5daa40:	f7 ea                	imul   edx
  5daa42:	d1 fa                	sar    edx,1
  5daa44:	89 c8                	mov    eax,ecx
  5daa46:	c1 f8 1f             	sar    eax,0x1f
  5daa49:	29 c2                	sub    edx,eax
  5daa4b:	89 d0                	mov    eax,edx
  5daa4d:	c1 e0 02             	shl    eax,0x2
  5daa50:	01 d0                	add    eax,edx
  5daa52:	89 ca                	mov    edx,ecx
  5daa54:	29 c2                	sub    edx,eax
  5daa56:	88 55 ff             	mov    BYTE PTR [rbp-0x1],dl
  5daa59:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5daa5d:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5daa61:	8d 50 01             	lea    edx,[rax+0x1]
  5daa64:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5daa68:	88 50 78             	mov    BYTE PTR [rax+0x78],dl
  5daa6b:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5daa6f:	48 0f be 55 ff       	movsx  rdx,BYTE PTR [rbp-0x1]
  5daa74:	48 89 d0             	mov    rax,rdx
  5daa77:	48 01 c0             	add    rax,rax
  5daa7a:	48 01 d0             	add    rax,rdx
  5daa7d:	48 c1 e0 03          	shl    rax,0x3
  5daa81:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5daa85:	eb 05                	jmp    5daa8c
  5daa87:	b8 00 00 00 00       	mov    eax,0x0
  5daa8c:	c9                   	leave
  5daa8d:	c3                   	ret
