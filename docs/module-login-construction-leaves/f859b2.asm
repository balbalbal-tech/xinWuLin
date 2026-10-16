
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>:
  f859b2:	55                   	push   rbp
  f859b3:	48 89 e5             	mov    rbp,rsp
  f859b6:	48 83 ec 10          	sub    rsp,0x10
  f859ba:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f859be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859c2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f859c5:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  f859cb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859cf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f859d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859d6:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f859da:	48 39 c2             	cmp    rdx,rax
  f859dd:	75 11                	jne    f859f0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40ac>
  f859df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859e3:	be 01 00 00 00       	mov    esi,0x1
  f859e8:	48 89 c7             	mov    rdi,rax
  f859eb:	e8 da 32 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f859f0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859f4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f859f7:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f859fb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f859ff:	48 89 10             	mov    QWORD PTR [rax],rdx
  f85a02:	c9                   	leave
  f85a03:	c3                   	ret
