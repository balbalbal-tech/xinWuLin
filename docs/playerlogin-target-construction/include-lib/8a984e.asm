
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a984e <_ZN12KGlobalValueD1Ev@@Base+0x635a>:
  8a984e:	55                   	push   rbp
  8a984f:	48 89 e5             	mov    rbp,rsp
  8a9852:	48 83 ec 20          	sub    rsp,0x20
  8a9856:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  8a985a:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  8a985e:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  8a9865:	eb 50                	jmp    8a98b7 <_ZN12KGlobalValueD1Ev@@Base+0x63c3>
  8a9867:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a986b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8a986e:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  8a9871:	48 c1 e2 04          	shl    rdx,0x4
  8a9875:	48 01 d0             	add    rax,rdx
  8a9878:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  8a987c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  8a9880:	ba 00 00 00 00       	mov    edx,0x0
  8a9885:	48 89 ce             	mov    rsi,rcx
  8a9888:	48 89 c7             	mov    rdi,rax
  8a988b:	e8 a5 c2 6d 00       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  8a9890:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a9894:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8a9897:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  8a989a:	48 c1 e2 04          	shl    rdx,0x4
  8a989e:	48 01 d0             	add    rax,rdx
  8a98a1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  8a98a4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  8a98a8:	48 89 d6             	mov    rsi,rdx
  8a98ab:	48 89 c7             	mov    rdi,rax
  8a98ae:	e8 70 c9 6d 00       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  8a98b3:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  8a98b7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a98bb:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  8a98be:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  8a98c1:	0f 97 c0             	seta   al
  8a98c4:	84 c0                	test   al,al
  8a98c6:	75 9f                	jne    8a9867 <_ZN12KGlobalValueD1Ev@@Base+0x6373>
  8a98c8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  8a98cc:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  8a98cf:	c9                   	leave
  8a98d0:	c3                   	ret
