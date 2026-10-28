
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09b42:
  e09b42:	55                   	push   rbp
  e09b43:	48 89 e5             	mov    rbp,rsp
  e09b46:	41 54                	push   r12
  e09b48:	53                   	push   rbx
  e09b49:	48 83 ec 30          	sub    rsp,0x30
  e09b4d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e09b51:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  e09b55:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  e09b59:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e09b60:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e09b65:	74 1e                	je     e09b85
  e09b67:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e09b6c:	74 17                	je     e09b85
  e09b6e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09b72:	48 89 c7             	mov    rdi,rax
  e09b75:	e8 74 03 6b ff       	call   4b9eee
  e09b7a:	85 c0                	test   eax,eax
  e09b7c:	74 07                	je     e09b85
  e09b7e:	b8 01 00 00 00       	mov    eax,0x1
  e09b83:	eb 05                	jmp    e09b8a
  e09b85:	b8 00 00 00 00       	mov    eax,0x0
  e09b8a:	84 c0                	test   al,al
  e09b8c:	74 39                	je     e09bc7
  e09b8e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e09b92:	48 89 c7             	mov    rdi,rax
  e09b95:	e8 42 03 6b ff       	call   4b9edc
  e09b9a:	41 89 c4             	mov    r12d,eax
  e09b9d:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  e09ba1:	e8 b4 3a f6 ff       	call   d6d65a
  e09ba6:	45 89 e0             	mov    r8d,r12d
  e09ba9:	48 8d 0d 10 ed 72 00 	lea    rcx,[rip+0x72ed10]        # 15388c0
  e09bb0:	48 8d 15 18 ed 72 00 	lea    rdx,[rip+0x72ed18]        # 15388cf
  e09bb7:	48 89 de             	mov    rsi,rbx
  e09bba:	48 89 c7             	mov    rdi,rax
  e09bbd:	b8 00 00 00 00       	mov    eax,0x0
  e09bc2:	e8 ad 3b f6 ff       	call   d6d774
  e09bc7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e09bca:	48 83 c4 30          	add    rsp,0x30
  e09bce:	5b                   	pop    rbx
  e09bcf:	41 5c                	pop    r12
  e09bd1:	c9                   	leave
  e09bd2:	c3                   	ret
