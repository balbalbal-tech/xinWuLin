
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000673eb4:
  673eb4:	55                   	push   rbp
  673eb5:	48 89 e5             	mov    rbp,rsp
  673eb8:	48 83 ec 10          	sub    rsp,0x10
  673ebc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  673ec0:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  673ec3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  673ec6:	89 c6                	mov    esi,eax
  673ec8:	48 8b 05 19 8b 81 01 	mov    rax,QWORD PTR [rip+0x1818b19]        # 1e8c9e8
  673ecf:	48 89 c7             	mov    rdi,rax
  673ed2:	e8 a3 d4 e3 ff       	call   4b137a
  673ed7:	c9                   	leave
  673ed8:	c3                   	ret
  673ed9:	90                   	nop
