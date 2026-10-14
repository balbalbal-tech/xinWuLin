
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf6ca:
  6cf6ca:	55                   	push   rbp
  6cf6cb:	48 89 e5             	mov    rbp,rsp
  6cf6ce:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cf6d2:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6cf6d5:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  6cf6d8:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  6cf6dc:	78 12                	js     6cf6f0
  6cf6de:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  6cf6e2:	78 0c                	js     6cf6f0
  6cf6e4:	83 7d f4 0f          	cmp    DWORD PTR [rbp-0xc],0xf
  6cf6e8:	7f 06                	jg     6cf6f0
  6cf6ea:	83 7d f0 1f          	cmp    DWORD PTR [rbp-0x10],0x1f
  6cf6ee:	7e 07                	jle    6cf6f7
  6cf6f0:	b8 00 00 00 00       	mov    eax,0x0
  6cf6f5:	eb 22                	jmp    6cf719
  6cf6f7:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  6cf6fa:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  6cf6fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf701:	48 63 d2             	movsxd rdx,edx
  6cf704:	48 63 c9             	movsxd rcx,ecx
  6cf707:	48 c1 e1 05          	shl    rcx,0x5
  6cf70b:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6cf70f:	48 81 c2 5c 02 00 00 	add    rdx,0x25c
  6cf716:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6cf719:	c9                   	leave
  6cf71a:	c3                   	ret
