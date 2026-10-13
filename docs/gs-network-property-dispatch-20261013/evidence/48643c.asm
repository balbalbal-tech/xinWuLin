
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000048643c <_ZN6KMutexD1Ev@@Base+0x2ad30>:
  48643c:	55                   	push   rbp
  48643d:	48 89 e5             	mov    rbp,rsp
  486440:	48 83 ec 10          	sub    rsp,0x10
  486444:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  486448:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  48644b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  48644f:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  486452:	89 d6                	mov    esi,edx
  486454:	48 89 c7             	mov    rdi,rax
  486457:	e8 02 55 01 00       	call   49b95e <_ZN6KMutexD1Ev@@Base+0x40252>
  48645c:	c9                   	leave
  48645d:	c3                   	ret
