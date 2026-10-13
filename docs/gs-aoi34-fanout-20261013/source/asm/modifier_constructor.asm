
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006483e4:
  6483e4:	55                   	push   rbp
  6483e5:	48 89 e5             	mov    rbp,rsp
  6483e8:	48 83 ec 10          	sub    rsp,0x10
  6483ec:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6483f0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6483f4:	ba d0 0a 00 00       	mov    edx,0xad0
  6483f9:	be 00 00 00 00       	mov    esi,0x0
  6483fe:	48 89 c7             	mov    rdi,rax
  648401:	e8 62 2e e0 ff       	call   44b268
  648406:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64840a:	48 8b 15 97 48 84 01 	mov    rdx,QWORD PTR [rip+0x1844897]        # 1e8cca8
  648411:	48 89 90 50 02 00 00 	mov    QWORD PTR [rax+0x250],rdx
  648418:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64841c:	48 c7 80 58 02 00 00 	mov    QWORD PTR [rax+0x258],0x0
  648423:	00 00 00 00 
  648427:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64842b:	48 8b 15 06 1f 84 01 	mov    rdx,QWORD PTR [rip+0x1841f06]        # 1e8a338
  648432:	48 89 90 d0 06 00 00 	mov    QWORD PTR [rax+0x6d0],rdx
  648439:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64843d:	48 c7 80 d8 06 00 00 	mov    QWORD PTR [rax+0x6d8],0x0
  648444:	00 00 00 00 
  648448:	c9                   	leave
  648449:	c3                   	ret
