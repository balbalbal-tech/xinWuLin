
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59772 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x246>:
  f59772:	55                   	push   rbp
  f59773:	48 89 e5             	mov    rbp,rsp
  f59776:	48 83 ec 10          	sub    rsp,0x10
  f5977a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5977e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f59782:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59786:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59789:	48 83 c0 58          	add    rax,0x58
  f5978d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59790:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f59794:	48 89 d7             	mov    rdi,rdx
  f59797:	ff d0                	call   rax
  f59799:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5979d:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f597a1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f597a5:	48 89 c6             	mov    rsi,rax
  f597a8:	48 8b 05 e9 28 f3 00 	mov    rax,QWORD PTR [rip+0xf328e9]        # 1e8c098 <g_EnginePackList@@Base-0x2a72188>
  f597af:	48 89 c7             	mov    rdi,rax
  f597b2:	e8 99 50 00 00       	call   f5e850 <_ZN9KPackListD1Ev@@Base+0xf8>
  f597b7:	85 c0                	test   eax,eax
  f597b9:	0f 95 c0             	setne  al
  f597bc:	84 c0                	test   al,al
  f597be:	74 07                	je     f597c7 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x29b>
  f597c0:	b8 01 00 00 00       	mov    eax,0x1
  f597c5:	eb 1c                	jmp    f597e3 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x2b7>
  f597c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f597cb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f597ce:	48 83 c0 58          	add    rax,0x58
  f597d2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f597d5:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f597d9:	48 89 d7             	mov    rdi,rdx
  f597dc:	ff d0                	call   rax
  f597de:	b8 00 00 00 00       	mov    eax,0x0
  f597e3:	c9                   	leave
  f597e4:	c3                   	ret
