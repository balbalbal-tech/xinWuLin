
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000485df4 <_ZN6KMutexD1Ev@@Base+0x2a6e8>:
  485df4:	55                   	push   rbp
  485df5:	48 89 e5             	mov    rbp,rsp
  485df8:	48 83 ec 20          	sub    rsp,0x20
  485dfc:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  485dff:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  485e03:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  485e06:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  485e09:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  485e0d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  485e10:	89 c6                	mov    esi,eax
  485e12:	bf 00 58 f6 01       	mov    edi,0x1f65800
  485e17:	e8 72 5a 01 00       	call   49b88e <_ZN6KMutexD1Ev@@Base+0x40182>
  485e1c:	c9                   	leave
  485e1d:	c3                   	ret
