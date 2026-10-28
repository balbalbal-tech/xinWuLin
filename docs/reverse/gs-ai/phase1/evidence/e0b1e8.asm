
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b1e8:
  e0b1e8:	55                   	push   rbp
  e0b1e9:	48 89 e5             	mov    rbp,rsp
  e0b1ec:	53                   	push   rbx
  e0b1ed:	48 83 ec 38          	sub    rsp,0x38
  e0b1f1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e0b1f5:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  e0b1f9:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  e0b1fd:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e0b204:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e0b209:	74 34                	je     e0b23f
  e0b20b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e0b210:	74 2d                	je     e0b23f
  e0b212:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e0b216:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b219:	48 83 c0 58          	add    rax,0x58
  e0b21d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b220:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0b224:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  e0b228:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  e0b22c:	48 89 de             	mov    rsi,rbx
  e0b22f:	48 89 cf             	mov    rdi,rcx
  e0b232:	ff d0                	call   rax
  e0b234:	85 c0                	test   eax,eax
  e0b236:	75 07                	jne    e0b23f
  e0b238:	b8 01 00 00 00       	mov    eax,0x1
  e0b23d:	eb 05                	jmp    e0b244
  e0b23f:	b8 00 00 00 00       	mov    eax,0x0
  e0b244:	84 c0                	test   al,al
  e0b246:	74 27                	je     e0b26f
  e0b248:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e0b24c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b24f:	48 05 e0 00 00 00    	add    rax,0xe0
  e0b255:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0b258:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0b25c:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  e0b260:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  e0b264:	48 89 de             	mov    rsi,rbx
  e0b267:	48 89 cf             	mov    rdi,rcx
  e0b26a:	ff d0                	call   rax
  e0b26c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0b26f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0b272:	48 83 c4 38          	add    rsp,0x38
  e0b276:	5b                   	pop    rbx
  e0b277:	c9                   	leave
  e0b278:	c3                   	ret
