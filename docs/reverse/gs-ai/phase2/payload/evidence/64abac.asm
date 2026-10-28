
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000064abac:
  64abac:	55                   	push   rbp
  64abad:	48 89 e5             	mov    rbp,rsp
  64abb0:	41 54                	push   r12
  64abb2:	53                   	push   rbx
  64abb3:	48 83 ec 40          	sub    rsp,0x40
  64abb7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  64abbb:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  64abbf:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  64abc4:	0f 84 15 01 00 00    	je     64acdf
  64abca:	c6 45 d0 40          	mov    BYTE PTR [rbp-0x30],0x40
  64abce:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64abd2:	48 89 c7             	mov    rdi,rax
  64abd5:	e8 f0 f2 e6 ff       	call   4b9eca
  64abda:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  64abdd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64abe1:	48 89 c7             	mov    rdi,rax
  64abe4:	e8 e5 9c e8 ff       	call   4d48ce
  64abe9:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64abec:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64abf0:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64abf4:	48 83 c2 0d          	add    rdx,0xd
  64abf8:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  64abfc:	48 83 c1 09          	add    rcx,0x9
  64ac00:	48 89 ce             	mov    rsi,rcx
  64ac03:	48 89 c7             	mov    rdi,rax
  64ac06:	e8 7f 50 fb ff       	call   5ffc8a
  64ac0b:	8b 45 d9             	mov    eax,DWORD PTR [rbp-0x27]
  64ac0e:	25 ff ff ff 00       	and    eax,0xffffff
  64ac13:	89 45 d9             	mov    DWORD PTR [rbp-0x27],eax
  64ac16:	8b 45 dd             	mov    eax,DWORD PTR [rbp-0x23]
  64ac19:	25 ff ff ff 00       	and    eax,0xffffff
  64ac1e:	89 45 dd             	mov    DWORD PTR [rbp-0x23],eax
  64ac21:	44 8b 65 d9          	mov    r12d,DWORD PTR [rbp-0x27]
  64ac25:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ac29:	48 05 c0 01 00 00    	add    rax,0x1c0
  64ac2f:	be 02 00 00 00       	mov    esi,0x2
  64ac34:	48 89 c7             	mov    rdi,rax
  64ac37:	e8 fe 9b e8 ff       	call   4d483a
  64ac3c:	6b d8 64             	imul   ebx,eax,0x64
  64ac3f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ac43:	48 05 c0 01 00 00    	add    rax,0x1c0
  64ac49:	be 01 00 00 00       	mov    esi,0x1
  64ac4e:	48 89 c7             	mov    rdi,rax
  64ac51:	e8 e4 9b e8 ff       	call   4d483a
  64ac56:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  64ac59:	89 da                	mov    edx,ebx
  64ac5b:	89 d0                	mov    eax,edx
  64ac5d:	c1 fa 1f             	sar    edx,0x1f
  64ac60:	f7 7d bc             	idiv   DWORD PTR [rbp-0x44]
  64ac63:	89 c1                	mov    ecx,eax
  64ac65:	89 c8                	mov    eax,ecx
  64ac67:	c1 e0 18             	shl    eax,0x18
  64ac6a:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64ac6e:	89 45 d9             	mov    DWORD PTR [rbp-0x27],eax
  64ac71:	8b 5d dd             	mov    ebx,DWORD PTR [rbp-0x23]
  64ac74:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64ac78:	8b 88 40 18 00 00    	mov    ecx,DWORD PTR [rax+0x1840]
  64ac7e:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  64ac83:	89 c8                	mov    eax,ecx
  64ac85:	f7 ea                	imul   edx
  64ac87:	c1 fa 02             	sar    edx,0x2
  64ac8a:	89 c8                	mov    eax,ecx
  64ac8c:	c1 f8 1f             	sar    eax,0x1f
  64ac8f:	89 d1                	mov    ecx,edx
  64ac91:	29 c1                	sub    ecx,eax
  64ac93:	89 c8                	mov    eax,ecx
  64ac95:	83 c0 01             	add    eax,0x1
  64ac98:	c1 e0 18             	shl    eax,0x18
  64ac9b:	8d 04 03             	lea    eax,[rbx+rax*1]
  64ac9e:	89 45 dd             	mov    DWORD PTR [rbp-0x23],eax
  64aca1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64aca5:	8b 80 44 13 00 00    	mov    eax,DWORD PTR [rax+0x1344]
  64acab:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  64acae:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64acb2:	8b 80 4c 13 00 00    	mov    eax,DWORD PTR [rax+0x134c]
  64acb8:	89 45 e5             	mov    DWORD PTR [rbp-0x1b],eax
  64acbb:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  64acbf:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64acc3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64acc7:	41 b8 64 00 00 00    	mov    r8d,0x64
  64accd:	b9 19 00 00 00       	mov    ecx,0x19
  64acd2:	48 89 de             	mov    rsi,rbx
  64acd5:	48 89 c7             	mov    rdi,rax
  64acd8:	e8 6d d7 ff ff       	call   64844a
  64acdd:	eb 01                	jmp    64ace0
  64acdf:	90                   	nop
  64ace0:	48 83 c4 40          	add    rsp,0x40
  64ace4:	5b                   	pop    rbx
  64ace5:	41 5c                	pop    r12
  64ace7:	c9                   	leave
  64ace8:	c3                   	ret
