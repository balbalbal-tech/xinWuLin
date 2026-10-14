
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>:
  f5a0d4:	55                   	push   rbp
  f5a0d5:	48 89 e5             	mov    rbp,rsp
  f5a0d8:	48 83 ec 30          	sub    rsp,0x30
  f5a0dc:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f5a0e0:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f5a0e3:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  f5a0e6:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f5a0ed:	00 
  f5a0ee:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  f5a0f1:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  f5a0f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f5a0f8:	89 ce                	mov    esi,ecx
  f5a0fa:	48 89 c7             	mov    rdi,rax
  f5a0fd:	e8 85 b9 ff ff       	call   f55a87 <_ZN17KStateChessConfigD1Ev@@Base+0x1bc1>
  f5a102:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f5a106:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f5a10d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f5a112:	0f 84 bf 00 00 00    	je     f5a1d7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x223>
  f5a118:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  f5a11c:	0f 85 8a 00 00 00    	jne    f5a1ac <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1f8>
  f5a122:	e8 57 02 00 00       	call   f5a37e <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3ca>
  f5a127:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5a12b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a130:	0f 95 c0             	setne  al
  f5a133:	84 c0                	test   al,al
  f5a135:	0f 84 9c 00 00 00    	je     f5a1d7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x223>
  f5a13b:	e8 a6 bf 01 00       	call   f760e6 <_ZN8KMemListD1Ev@@Base+0x154a4>
  f5a140:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5a144:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f5a149:	74 1e                	je     f5a169 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1b5>
  f5a14b:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f5a14f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a153:	48 89 d6             	mov    rsi,rdx
  f5a156:	48 89 c7             	mov    rdi,rax
  f5a159:	e8 c6 bf 01 00       	call   f76124 <_ZN8KMemListD1Ev@@Base+0x154e2>
  f5a15e:	85 c0                	test   eax,eax
  f5a160:	74 07                	je     f5a169 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1b5>
  f5a162:	b8 01 00 00 00       	mov    eax,0x1
  f5a167:	eb 05                	jmp    f5a16e <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1ba>
  f5a169:	b8 00 00 00 00       	mov    eax,0x0
  f5a16e:	84 c0                	test   al,al
  f5a170:	74 1d                	je     f5a18f <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1db>
  f5a172:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a176:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f5a17a:	ba 01 00 00 00       	mov    edx,0x1
  f5a17f:	48 89 ce             	mov    rsi,rcx
  f5a182:	48 89 c7             	mov    rdi,rax
  f5a185:	e8 0a 02 00 00       	call   f5a394 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3e0>
  f5a18a:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a18d:	eb 48                	jmp    f5a1d7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x223>
  f5a18f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a193:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f5a197:	ba 00 00 00 00       	mov    edx,0x0
  f5a19c:	48 89 ce             	mov    rsi,rcx
  f5a19f:	48 89 c7             	mov    rdi,rax
  f5a1a2:	e8 ed 01 00 00       	call   f5a394 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3e0>
  f5a1a7:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a1aa:	eb 2b                	jmp    f5a1d7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x223>
  f5a1ac:	e8 01 20 00 00       	call   f5c1b2 <_ZN11KRecycleBinI8KTabFileLi2EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x226>
  f5a1b1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5a1b5:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a1ba:	0f 95 c0             	setne  al
  f5a1bd:	84 c0                	test   al,al
  f5a1bf:	74 16                	je     f5a1d7 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x223>
  f5a1c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a1c5:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f5a1c9:	48 89 d6             	mov    rsi,rdx
  f5a1cc:	48 89 c7             	mov    rdi,rax
  f5a1cf:	e8 f4 1f 00 00       	call   f5c1c8 <_ZN11KRecycleBinI8KTabFileLi2EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x23c>
  f5a1d4:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f5a1d7:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f5a1db:	75 26                	jne    f5a203 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x24f>
  f5a1dd:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f5a1e2:	74 1f                	je     f5a203 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x24f>
  f5a1e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a1e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a1eb:	48 83 c0 08          	add    rax,0x8
  f5a1ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a1f2:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f5a1f6:	48 89 d7             	mov    rdi,rdx
  f5a1f9:	ff d0                	call   rax
  f5a1fb:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f5a202:	00 
  f5a203:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f5a208:	74 1f                	je     f5a229 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x275>
  f5a20a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5a20e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a211:	48 83 c0 60          	add    rax,0x60
  f5a215:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f5a218:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f5a21c:	48 89 d7             	mov    rdi,rdx
  f5a21f:	ff d0                	call   rax
  f5a221:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  f5a228:	00 
  f5a229:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5a22d:	c9                   	leave
  f5a22e:	c3                   	ret
