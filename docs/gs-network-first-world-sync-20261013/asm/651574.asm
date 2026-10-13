
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000651574:
  651574:	55                   	push   rbp
  651575:	48 89 e5             	mov    rbp,rsp
  651578:	53                   	push   rbx
  651579:	48 83 ec 38          	sub    rsp,0x38
  65157d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  651581:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  651585:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  651589:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  65158e:	74 18                	je     6515a8
  651590:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  651594:	48 89 c7             	mov    rdi,rax
  651597:	e8 b6 1e e9 ff       	call   4e3452
  65159c:	48 85 c0             	test   rax,rax
  65159f:	74 07                	je     6515a8
  6515a1:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6515a6:	75 07                	jne    6515af
  6515a8:	b8 01 00 00 00       	mov    eax,0x1
  6515ad:	eb 05                	jmp    6515b4
  6515af:	b8 00 00 00 00       	mov    eax,0x0
  6515b4:	84 c0                	test   al,al
  6515b6:	75 6f                	jne    651627
  6515b8:	c6 45 e0 34          	mov    BYTE PTR [rbp-0x20],0x34
  6515bc:	c7 45 e1 0c 00 00 00 	mov    DWORD PTR [rbp-0x1f],0xc
  6515c3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6515c7:	48 89 c7             	mov    rdi,rax
  6515ca:	e8 83 1e e9 ff       	call   4e3452
  6515cf:	48 89 c7             	mov    rdi,rax
  6515d2:	e8 f3 88 e6 ff       	call   4b9eca
  6515d7:	89 45 e5             	mov    DWORD PTR [rbp-0x1b],eax
  6515da:	66 c7 45 e9 6f 00    	mov    WORD PTR [rbp-0x17],0x6f
  6515e0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6515e4:	48 89 c7             	mov    rdi,rax
  6515e7:	e8 66 1e e9 ff       	call   4e3452
  6515ec:	be 01 00 00 00       	mov    esi,0x1
  6515f1:	48 89 c7             	mov    rdi,rax
  6515f4:	e8 23 78 00 00       	call   658e1c
  6515f9:	66 89 45 eb          	mov    WORD PTR [rbp-0x15],ax
  6515fd:	48 8b 05 c4 ce 83 01 	mov    rax,QWORD PTR [rip+0x183cec4]        # 1e8e4c8
  651604:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  65160b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  65160f:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  651615:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  651619:	ba 0d 00 00 00       	mov    edx,0xd
  65161e:	48 89 de             	mov    rsi,rbx
  651621:	89 cf                	mov    edi,ecx
  651623:	ff d0                	call   rax
  651625:	eb 01                	jmp    651628
  651627:	90                   	nop
  651628:	48 83 c4 38          	add    rsp,0x38
  65162c:	5b                   	pop    rbx
  65162d:	c9                   	leave
  65162e:	c3                   	ret
