
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a3c6:
  66a3c6:	55                   	push   rbp
  66a3c7:	48 89 e5             	mov    rbp,rsp
  66a3ca:	48 83 ec 40          	sub    rsp,0x40
  66a3ce:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a3d2:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a3d5:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a3d9:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a3dc:	48 8b 05 e5 40 82 01 	mov    rax,QWORD PTR [rip+0x18240e5]        # 1e8e4c8
  66a3e3:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a3ea:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a3ed:	89 d6                	mov    esi,edx
  66a3ef:	48 89 c7             	mov    rdi,rax
  66a3f2:	e8 45 ab e6 ff       	call   4d4f3c
  66a3f7:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a3fb:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66a400:	74 2f                	je     66a431
  66a402:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a406:	48 05 b0 72 08 00    	add    rax,0x872b0
  66a40c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66a410:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66a414:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66a418:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a41c:	8b 48 01             	mov    ecx,DWORD PTR [rax+0x1]
  66a41f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  66a423:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66a427:	89 ce                	mov    esi,ecx
  66a429:	48 89 c7             	mov    rdi,rax
  66a42c:	e8 d5 a0 e7 ff       	call   4e4506
  66a431:	c9                   	leave
  66a432:	c3                   	ret
