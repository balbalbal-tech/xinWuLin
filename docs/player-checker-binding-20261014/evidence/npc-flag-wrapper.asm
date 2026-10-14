
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e7c9c <_ZN12KNpcTemplateD1Ev@@Base+0xf4f2>:
  4e7c9c:	55                   	push   rbp
  4e7c9d:	48 89 e5             	mov    rbp,rsp
  4e7ca0:	53                   	push   rbx
  4e7ca1:	48 83 ec 38          	sub    rsp,0x38
  4e7ca5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4e7ca9:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4e7cac:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  4e7cb0:	74 07                	je     4e7cb9 <_ZN12KNpcTemplateD1Ev@@Base+0xf50f>
  4e7cb2:	b8 01 00 00 00       	mov    eax,0x1
  4e7cb7:	eb 05                	jmp    4e7cbe <_ZN12KNpcTemplateD1Ev@@Base+0xf514>
  4e7cb9:	b8 00 00 00 00       	mov    eax,0x0
  4e7cbe:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4e7cc1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4e7cc4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7cc8:	89 d6                	mov    esi,edx
  4e7cca:	48 89 c7             	mov    rdi,rax
  4e7ccd:	e8 88 ff ff ff       	call   4e7c5a <_ZN12KNpcTemplateD1Ev@@Base+0xf4b0>
  4e7cd2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e7cd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7cd9:	41 b8 07 00 00 00    	mov    r8d,0x7
  4e7cdf:	b9 00 00 00 00       	mov    ecx,0x0
  4e7ce4:	be 19 0c 00 00       	mov    esi,0xc19
  4e7ce9:	48 89 c7             	mov    rdi,rax
  4e7cec:	e8 ef f9 ff ff       	call   4e76e0 <_ZN12KNpcTemplateD1Ev@@Base+0xef36>
  4e7cf1:	c6 45 d0 34          	mov    BYTE PTR [rbp-0x30],0x34
  4e7cf5:	c7 45 d1 0c 00 00 00 	mov    DWORD PTR [rbp-0x2f],0xc
  4e7cfc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7d00:	48 89 c7             	mov    rdi,rax
  4e7d03:	e8 4a b7 ff ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  4e7d08:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4e7d0c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4e7d11:	74 44                	je     4e7d57 <_ZN12KNpcTemplateD1Ev@@Base+0xf5ad>
  4e7d13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e7d17:	48 89 c7             	mov    rdi,rax
  4e7d1a:	e8 ab 21 fd ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4e7d1f:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  4e7d22:	66 c7 45 d9 71 00    	mov    WORD PTR [rbp-0x27],0x71
  4e7d28:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4e7d2b:	66 89 45 db          	mov    WORD PTR [rbp-0x25],ax
  4e7d2f:	48 8b 05 92 67 9a 01 	mov    rax,QWORD PTR [rip+0x19a6792]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7d36:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  4e7d3d:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4e7d41:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  4e7d47:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  4e7d4b:	ba 0d 00 00 00       	mov    edx,0xd
  4e7d50:	48 89 de             	mov    rsi,rbx
  4e7d53:	89 cf                	mov    edi,ecx
  4e7d55:	ff d0                	call   rax
  4e7d57:	48 83 c4 38          	add    rsp,0x38
  4e7d5b:	5b                   	pop    rbx
  4e7d5c:	c9                   	leave
  4e7d5d:	c3                   	ret
