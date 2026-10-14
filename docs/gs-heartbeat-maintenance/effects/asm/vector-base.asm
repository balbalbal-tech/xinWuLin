
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000618204:
  618204:	55                   	push   rbp
  618205:	48 89 e5             	mov    rbp,rsp
  618208:	48 83 ec 10          	sub    rsp,0x10
  61820c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  618210:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  618214:	48 89 c7             	mov    rdi,rax
  618217:	e8 da 1f 00 00       	call   61a1f6
  61821c:	c9                   	leave
  61821d:	c3                   	ret
  61821e:	55                   	push   rbp
  61821f:	48 89 e5             	mov    rbp,rsp
  618222:	48 83 ec 10          	sub    rsp,0x10
  618226:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61822a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61822e:	48 89 c7             	mov    rdi,rax
  618231:	e8 82 1f 00 00       	call   61a1b8
  618236:	c9                   	leave
  618237:	c3                   	ret
  618238:	55                   	push   rbp
  618239:	48 89 e5             	mov    rbp,rsp
  61823c:	41 54                	push   r12
  61823e:	53                   	push   rbx
  61823f:	48 83 ec 10          	sub    rsp,0x10
  618243:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  618247:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61824b:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  61824f:	48 89 c2             	mov    rdx,rax
  618252:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618256:	48 8b 00             	mov    rax,QWORD PTR [rax]
  618259:	48 89 d1             	mov    rcx,rdx
  61825c:	48 29 c1             	sub    rcx,rax
  61825f:	48 89 c8             	mov    rax,rcx
  618262:	48 89 c2             	mov    rdx,rax
  618265:	48 c1 fa 03          	sar    rdx,0x3
  618269:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  618270:	aa aa aa 
  618273:	48 0f af c2          	imul   rax,rdx
  618277:	48 89 c2             	mov    rdx,rax
  61827a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61827e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  618281:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618285:	48 89 ce             	mov    rsi,rcx
  618288:	48 89 c7             	mov    rdi,rax
  61828b:	e8 80 1f 00 00       	call   61a210
  618290:	eb 1f                	jmp    6182b1
  618292:	89 d3                	mov    ebx,edx
  618294:	49 89 c4             	mov    r12,rax
  618297:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61829b:	48 89 c7             	mov    rdi,rax
  61829e:	e8 61 ff ff ff       	call   618204
  6182a3:	4c 89 e0             	mov    rax,r12
  6182a6:	48 63 d3             	movsxd rdx,ebx
  6182a9:	48 89 c7             	mov    rdi,rax
  6182ac:	e8 77 35 e3 ff       	call   44b828
  6182b1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6182b5:	48 89 c7             	mov    rdi,rax
  6182b8:	e8 47 ff ff ff       	call   618204
  6182bd:	48 83 c4 10          	add    rsp,0x10
  6182c1:	5b                   	pop    rbx
  6182c2:	41 5c                	pop    r12
  6182c4:	c9                   	leave
  6182c5:	c3                   	ret
  6182c6:	55                   	push   rbp
  6182c7:	48 89 e5             	mov    rbp,rsp
  6182ca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6182ce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6182d2:	c9                   	leave
  6182d3:	c3                   	ret
  6182d4:	55                   	push   rbp
  6182d5:	48 89 e5             	mov    rbp,rsp
  6182d8:	48 83 ec 20          	sub    rsp,0x20
  6182dc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6182e0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6182e4:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  6182e8:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6182ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6182f0:	48 89 d6             	mov    rsi,rdx
  6182f3:	48 89 c7             	mov    rdi,rax
  6182f6:	e8 49 1f 00 00       	call   61a244
  6182fb:	c9                   	leave
  6182fc:	c3                   	ret
