
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005dab44:
  5dab44:	55                   	push   rbp
  5dab45:	48 89 e5             	mov    rbp,rsp
  5dab48:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5dab4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab50:	0f b6 40 79          	movzx  eax,BYTE PTR [rax+0x79]
  5dab54:	8d 50 01             	lea    edx,[rax+0x1]
  5dab57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab5b:	88 50 79             	mov    BYTE PTR [rax+0x79],dl
  5dab5e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab62:	0f b6 48 79          	movzx  ecx,BYTE PTR [rax+0x79]
  5dab66:	ba 67 00 00 00       	mov    edx,0x67
  5dab6b:	89 c8                	mov    eax,ecx
  5dab6d:	f6 ea                	imul   dl
  5dab6f:	66 c1 e8 08          	shr    ax,0x8
  5dab73:	89 c2                	mov    edx,eax
  5dab75:	d0 fa                	sar    dl,1
  5dab77:	89 c8                	mov    eax,ecx
  5dab79:	c0 f8 07             	sar    al,0x7
  5dab7c:	28 c2                	sub    dl,al
  5dab7e:	89 d0                	mov    eax,edx
  5dab80:	c1 e0 02             	shl    eax,0x2
  5dab83:	01 d0                	add    eax,edx
  5dab85:	89 ca                	mov    edx,ecx
  5dab87:	28 c2                	sub    dl,al
  5dab89:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5dab8d:	88 50 79             	mov    BYTE PTR [rax+0x79],dl
  5dab90:	c9                   	leave
  5dab91:	c3                   	ret
