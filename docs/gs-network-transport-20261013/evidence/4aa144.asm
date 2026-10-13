Disassembly of section .text:

00000000004aa144:
  4aa144:	55                   	push   rbp
  4aa145:	48 89 e5             	mov    rbp,rsp
  4aa148:	48 83 ec 20          	sub    rsp,0x20
  4aa14c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4aa150:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa154:	48 83 c0 20          	add    rax,0x20
  4aa158:	48 89 c7             	mov    rdi,rax
  4aa15b:	e8 7a 98 ff ff       	call   4a39da
  4aa160:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4aa163:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4aa167:	74 05                	je     4aa16e
  4aa169:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4aa16c:	eb 11                	jmp    4aa17f
  4aa16e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa172:	48 89 c7             	mov    rdi,rax
  4aa175:	e8 b2 04 00 00       	call   4aa62c
  4aa17a:	b8 00 00 00 00       	mov    eax,0x0
  4aa17f:	c9                   	leave
  4aa180:	c3                   	ret
