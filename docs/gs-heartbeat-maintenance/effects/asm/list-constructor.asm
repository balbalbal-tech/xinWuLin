
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9cc6:
  4b9cc6:	55                   	push   rbp
  4b9cc7:	48 89 e5             	mov    rbp,rsp
  4b9cca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9cce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9cd2:	48 8b 15 0f 0c 9d 01 	mov    rdx,QWORD PTR [rip+0x19d0c0f]        # 1e8a8e8
  4b9cd9:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  4b9cdd:	48 89 10             	mov    QWORD PTR [rax],rdx
  4b9ce0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9ce4:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4b9ceb:	00 
  4b9cec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9cf0:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4b9cf7:	00 
  4b9cf8:	c9                   	leave
  4b9cf9:	c3                   	ret
  4b9cfa:	55                   	push   rbp
  4b9cfb:	48 89 e5             	mov    rbp,rsp
  4b9cfe:	48 83 ec 10          	sub    rsp,0x10
  4b9d02:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9d06:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d0a:	48 89 c7             	mov    rdi,rax
  4b9d0d:	e8 b4 ff ff ff       	call   4b9cc6
  4b9d12:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d16:	48 83 c0 18          	add    rax,0x18
  4b9d1a:	48 89 c7             	mov    rdi,rax
  4b9d1d:	e8 a4 ff ff ff       	call   4b9cc6
  4b9d22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d26:	48 8d 50 18          	lea    rdx,[rax+0x18]
  4b9d2a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d2e:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4b9d32:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4b9d36:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9d3a:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  4b9d3e:	c9                   	leave
  4b9d3f:	c3                   	ret
