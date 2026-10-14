
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>:
  4bb42e:	55                   	push   rbp
  4bb42f:	48 89 e5             	mov    rbp,rsp
  4bb432:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bb436:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4bb439:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4bb43d:	78 25                	js     4bb464 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x950>
  4bb43f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bb443:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4bb446:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4bb449:	7e 19                	jle    4bb464 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x950>
  4bb44b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bb44f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bb452:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4bb455:	48 63 d2             	movsxd rdx,edx
  4bb458:	48 c1 e2 03          	shl    rdx,0x3
  4bb45c:	48 01 d0             	add    rax,rdx
  4bb45f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bb462:	eb 05                	jmp    4bb469 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x955>
  4bb464:	b8 00 00 00 00       	mov    eax,0x0
  4bb469:	c9                   	leave
  4bb46a:	c3                   	ret
