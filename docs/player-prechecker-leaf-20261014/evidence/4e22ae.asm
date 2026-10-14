
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e22ae <_ZN12KNpcTemplateD1Ev@@Base+0x9b04>:
  4e22ae:	55                   	push   rbp
  4e22af:	48 89 e5             	mov    rbp,rsp
  4e22b2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e22b6:	48 8b 05 0b c2 9a 01 	mov    rax,QWORD PTR [rip+0x19ac20b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e22bd:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  4e22c0:	89 c2                	mov    edx,eax
  4e22c2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e22c6:	8b 80 00 03 00 00    	mov    eax,DWORD PTR [rax+0x300]
  4e22cc:	89 d1                	mov    ecx,edx
  4e22ce:	29 c1                	sub    ecx,eax
  4e22d0:	89 c8                	mov    eax,ecx
  4e22d2:	89 c2                	mov    edx,eax
  4e22d4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e22d8:	89 90 7c 71 08 00    	mov    DWORD PTR [rax+0x8717c],edx
  4e22de:	c9                   	leave
  4e22df:	c3                   	ret
