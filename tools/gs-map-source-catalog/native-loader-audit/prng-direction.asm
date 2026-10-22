
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f628c6:
  f628c6:	55                   	push   rbp
  f628c7:	48 89 e5             	mov    rbp,rsp
  f628ca:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  f628cd:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f628d1:	74 29                	je     f628fc
  f628d3:	8b 05 c7 a4 f3 00    	mov    eax,DWORD PTR [rip+0xf3a4c7]        # 1e9cda0
  f628d9:	69 c0 25 0f 00 00    	imul   eax,eax,0xf25
  f628df:	05 85 73 00 00       	add    eax,0x7385
  f628e4:	89 05 b6 a4 f3 00    	mov    DWORD PTR [rip+0xf3a4b6],eax        # 1e9cda0
  f628ea:	8b 05 b0 a4 f3 00    	mov    eax,DWORD PTR [rip+0xf3a4b0]        # 1e9cda0
  f628f0:	ba 00 00 00 00       	mov    edx,0x0
  f628f5:	f7 75 fc             	div    DWORD PTR [rbp-0x4]
  f628f8:	89 d0                	mov    eax,edx
  f628fa:	eb 05                	jmp    f62901
  f628fc:	b8 00 00 00 00       	mov    eax,0x0
  f62901:	c9                   	leave
  f62902:	c3                   	ret


<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7854:
  5d7854:	55                   	push   rbp
  5d7855:	48 89 e5             	mov    rbp,rsp
  5d7858:	48 83 ec 10          	sub    rsp,0x10
  5d785c:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  5d785f:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
  5d7862:	48 8b 05 47 30 8b 01 	mov    rax,QWORD PTR [rip+0x18b3047]        # 1e8a8b0
  5d7869:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d786c:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5d786f:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5d7872:	89 ce                	mov    esi,ecx
  5d7874:	48 89 c7             	mov    rdi,rax
  5d7877:	e8 54 9e ee ff       	call   4c16d0
  5d787c:	c9                   	leave
  5d787d:	c3                   	ret
  5d787e:	55                   	push   rbp
  5d787f:	48 89 e5             	mov    rbp,rsp
  5d7882:	48 83 ec 10          	sub    rsp,0x10
  5d7886:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  5d7889:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
  5d788c:	48 8b 05 bd 47 8b 01 	mov    rax,QWORD PTR [rip+0x18b47bd]        # 1e8c050
  5d7893:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d7896:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5d7899:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5d789c:	89 ce                	mov    esi,ecx
  5d789e:	48 89 c7             	mov    rdi,rax
  5d78a1:	e8 2a 9e ee ff       	call   4c16d0
  5d78a6:	c9                   	leave
  5d78a7:	c3                   	ret


<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004c16d0:
  4c16d0:	55                   	push   rbp
  4c16d1:	48 89 e5             	mov    rbp,rsp
  4c16d4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4c16d8:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4c16db:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  4c16de:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4c16e2:	78 08                	js     4c16ec
  4c16e4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4c16e7:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  4c16ea:	7c 07                	jl     4c16f3
  4c16ec:	b8 ff ff ff ff       	mov    eax,0xffffffff
  4c16f1:	eb 20                	jmp    4c1713
  4c16f3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4c16f6:	c1 e0 06             	shl    eax,0x6
  4c16f9:	89 c2                	mov    edx,eax
  4c16fb:	c1 fa 1f             	sar    edx,0x1f
  4c16fe:	f7 7d e0             	idiv   DWORD PTR [rbp-0x20]
  4c1701:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4c1704:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4c1707:	48 98                	cdqe
  4c1709:	48 c1 e0 02          	shl    rax,0x2
  4c170d:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4c1711:	8b 00                	mov    eax,DWORD PTR [rax]
  4c1713:	c9                   	leave
  4c1714:	c3                   	ret
