
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e7c5a <_ZN12KNpcTemplateD1Ev@@Base+0xf4b0>:
  4e7c5a:	55                   	push   rbp
  4e7c5b:	48 89 e5             	mov    rbp,rsp
  4e7c5e:	48 83 ec 20          	sub    rsp,0x20
  4e7c62:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4e7c66:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4e7c69:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e7c6d:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e7c70:	89 90 78 29 09 00    	mov    DWORD PTR [rax+0x92978],edx
  4e7c76:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e7c7a:	48 89 c7             	mov    rdi,rax
  4e7c7d:	e8 d0 b7 ff ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  4e7c82:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e7c86:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4e7c8b:	74 0d                	je     4e7c9a <_ZN12KNpcTemplateD1Ev@@Base+0xf4f0>
  4e7c8d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7c91:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e7c94:	89 90 d8 19 00 00    	mov    DWORD PTR [rax+0x19d8],edx
  4e7c9a:	c9                   	leave
  4e7c9b:	c3                   	ret
