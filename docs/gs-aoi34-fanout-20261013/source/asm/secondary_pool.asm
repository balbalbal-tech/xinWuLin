
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d53e0:
  4d53e0:	55                   	push   rbp
  4d53e1:	48 89 e5             	mov    rbp,rsp
  4d53e4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d53e8:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d53eb:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4d53ef:	78 25                	js     4d5416
  4d53f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d53f5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4d53f8:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4d53fb:	7e 19                	jle    4d5416
  4d53fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d5401:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5404:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4d5407:	48 63 d2             	movsxd rdx,edx
  4d540a:	48 c1 e2 03          	shl    rdx,0x3
  4d540e:	48 01 d0             	add    rax,rdx
  4d5411:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5414:	eb 05                	jmp    4d541b
  4d5416:	b8 00 00 00 00       	mov    eax,0x0
  4d541b:	c9                   	leave
  4d541c:	c3                   	ret
