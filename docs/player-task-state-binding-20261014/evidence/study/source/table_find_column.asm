
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5b918 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1964>:
  f5b918:	55                   	push   rbp
  f5b919:	48 89 e5             	mov    rbp,rsp
  f5b91c:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  f5b923:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  f5b92a:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  f5b931:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f5b938:	eb 57                	jmp    f5b991 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x19dd>
  f5b93a:	48 8d 8d 70 ff ff ff 	lea    rcx,[rbp-0x90]
  f5b941:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f5b944:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f5b94b:	41 b8 80 00 00 00    	mov    r8d,0x80
  f5b951:	be 00 00 00 00       	mov    esi,0x0
  f5b956:	48 89 c7             	mov    rdi,rax
  f5b959:	e8 92 fd ff ff       	call   f5b6f0 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x173c>
  f5b95e:	83 f8 01             	cmp    eax,0x1
  f5b961:	0f 94 c0             	sete   al
  f5b964:	84 c0                	test   al,al
  f5b966:	74 25                	je     f5b98d <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x19d9>
  f5b968:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  f5b96f:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  f5b976:	48 89 d6             	mov    rsi,rdx
  f5b979:	48 89 c7             	mov    rdi,rax
  f5b97c:	e8 97 02 4f ff       	call   44bc18 <strcmp@plt>
  f5b981:	85 c0                	test   eax,eax
  f5b983:	75 08                	jne    f5b98d <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x19d9>
  f5b985:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5b988:	83 c0 01             	add    eax,0x1
  f5b98b:	eb 1d                	jmp    f5b9aa <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x19f6>
  f5b98d:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f5b991:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  f5b998:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5b99b:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f5b99e:	0f 9f c0             	setg   al
  f5b9a1:	84 c0                	test   al,al
  f5b9a3:	75 95                	jne    f5b93a <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1986>
  f5b9a5:	b8 ff ff ff ff       	mov    eax,0xffffffff
  f5b9aa:	c9                   	leave
  f5b9ab:	c3                   	ret
