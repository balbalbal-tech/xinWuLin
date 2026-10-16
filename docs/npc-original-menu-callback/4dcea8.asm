
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>:
  4dcea8:	55                   	push   rbp
  4dcea9:	48 89 e5             	mov    rbp,rsp
  4dceac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4dceb0:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4dceb3:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  4dceb6:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  4dceba:	74 1b                	je     4dced7 <_ZN12KNpcTemplateD1Ev@@Base+0x472d>
  4dcebc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4dcec0:	8b 90 0c 72 08 00    	mov    edx,DWORD PTR [rax+0x8720c]
  4dcec6:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4dcec9:	09 c2                	or     edx,eax
  4dcecb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4dcecf:	89 90 0c 72 08 00    	mov    DWORD PTR [rax+0x8720c],edx
  4dced5:	eb 1b                	jmp    4dcef2 <_ZN12KNpcTemplateD1Ev@@Base+0x4748>
  4dced7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4dcedb:	8b 80 0c 72 08 00    	mov    eax,DWORD PTR [rax+0x8720c]
  4dcee1:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4dcee4:	f7 d2                	not    edx
  4dcee6:	21 c2                	and    edx,eax
  4dcee8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4dceec:	89 90 0c 72 08 00    	mov    DWORD PTR [rax+0x8720c],edx
  4dcef2:	c9                   	leave
  4dcef3:	c3                   	ret
