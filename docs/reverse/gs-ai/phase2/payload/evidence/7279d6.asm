
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000007279d6:
  7279d6:	55                   	push   rbp
  7279d7:	48 89 e5             	mov    rbp,rsp
  7279da:	53                   	push   rbx
  7279db:	48 83 ec 28          	sub    rsp,0x28
  7279df:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7279e3:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7279e6:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  7279ea:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  7279ed:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  7279f1:	0f 8e 90 00 00 00    	jle    727a87
  7279f7:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  7279fb:	74 66                	je     727a63
  7279fd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  727a00:	89 c2                	mov    edx,eax
  727a02:	f7 da                	neg    edx
  727a04:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  727a08:	48 05 c0 01 00 00    	add    rax,0x1c0
  727a0e:	b9 01 00 00 00       	mov    ecx,0x1
  727a13:	be 5a 01 00 00       	mov    esi,0x15a
  727a18:	48 89 c7             	mov    rdi,rax
  727a1b:	e8 c0 31 ee ff       	call   60abe0
  727a20:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  727a24:	48 05 c0 01 00 00    	add    rax,0x1c0
  727a2a:	be 5a 01 00 00       	mov    esi,0x15a
  727a2f:	48 89 c7             	mov    rdi,rax
  727a32:	e8 03 ce da ff       	call   4d483a
  727a37:	85 c0                	test   eax,eax
  727a39:	0f 9e c0             	setle  al
  727a3c:	84 c0                	test   al,al
  727a3e:	74 48                	je     727a88
  727a40:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  727a44:	48 05 c0 01 00 00    	add    rax,0x1c0
  727a4a:	b9 00 00 00 00       	mov    ecx,0x0
  727a4f:	ba 00 00 00 00       	mov    edx,0x0
  727a54:	be 5a 01 00 00       	mov    esi,0x15a
  727a59:	48 89 c7             	mov    rdi,rax
  727a5c:	e8 7f 31 ee ff       	call   60abe0
  727a61:	eb 25                	jmp    727a88
  727a63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  727a67:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  727a6e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  727a71:	b9 01 00 00 00       	mov    ecx,0x1
  727a76:	89 c2                	mov    edx,eax
  727a78:	be 5a 01 00 00       	mov    esi,0x15a
  727a7d:	48 89 df             	mov    rdi,rbx
  727a80:	e8 5b 31 ee ff       	call   60abe0
  727a85:	eb 01                	jmp    727a88
  727a87:	90                   	nop
  727a88:	48 83 c4 28          	add    rsp,0x28
  727a8c:	5b                   	pop    rbx
  727a8d:	c9                   	leave
  727a8e:	c3                   	ret
