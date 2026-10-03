# Static <input> only; nearest exported symbol labels are not method identities.

# concrete close and release

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59b3e <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x612>:
  f59b3e:	55                   	push   rbp
  f59b3f:	48 89 e5             	mov    rbp,rsp
  f59b42:	48 83 ec 10          	sub    rsp,0x10
  f59b46:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59b4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b4e:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f59b52:	48 85 c0             	test   rax,rax
  f59b55:	74 1c                	je     f59b73 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x647>
  f59b57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b5b:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f59b5f:	48 89 c7             	mov    rdi,rax
  f59b62:	e8 59 a8 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59b67:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b6b:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f59b72:	00 
  f59b73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b77:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f59b7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b82:	66 c7 40 0e ff ff    	mov    WORD PTR [rax+0xe],0xffff
  f59b88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b8c:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f59b93:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59b97:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  f59b9e:	c9                   	leave
  f59b9f:	c3                   	ret
  f59ba0:	55                   	push   rbp
  f59ba1:	48 89 e5             	mov    rbp,rsp
  f59ba4:	48 83 ec 10          	sub    rsp,0x10
  f59ba8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59bac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59bb0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59bb3:	48 83 c0 58          	add    rax,0x58
  f59bb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59bba:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f59bbe:	48 89 d7             	mov    rdi,rdx
  f59bc1:	ff d0                	call   rax
  f59bc3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59bc7:	48 89 c6             	mov    rsi,rax
  f59bca:	48 8b 05 27 0f f3 00 	mov    rax,QWORD PTR [rip+0xf30f27]        # 1e8aaf8 <_ZN9KPackFile10ms_RecycleE@@Base-0x2a736a8>
  f59bd1:	48 89 c7             	mov    rdi,rax
  f59bd4:	e8 29 02 00 00       	call   f59e02 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x8d6>
  f59bd9:	c9                   	leave
  f59bda:	c3                   	ret

# four-slot constructor and put

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59dc2 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x896>:
  f59dc2:	55                   	push   rbp
  f59dc3:	48 89 e5             	mov    rbp,rsp
  f59dc6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f59dca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f59dce:	c7 40 20 01 00 00 00 	mov    DWORD PTR [rax+0x20],0x1
  f59dd5:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f59ddc:	eb 16                	jmp    f59df4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x8c8>
  f59dde:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f59de1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f59de5:	48 63 d2             	movsxd rdx,edx
  f59de8:	48 c7 04 d0 00 00 00 	mov    QWORD PTR [rax+rdx*8],0x0
  f59def:	00 
  f59df0:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f59df4:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  f59df8:	0f 9e c0             	setle  al
  f59dfb:	84 c0                	test   al,al
  f59dfd:	75 df                	jne    f59dde <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x8b2>
  f59dff:	c9                   	leave
  f59e00:	c3                   	ret
  f59e01:	90                   	nop
  f59e02:	55                   	push   rbp
  f59e03:	48 89 e5             	mov    rbp,rsp
  f59e06:	48 83 ec 20          	sub    rsp,0x20
  f59e0a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f59e0e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f59e12:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f59e17:	0f 84 b8 00 00 00    	je     f59ed5 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9a9>
  f59e1d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f59e24:	eb 3e                	jmp    f59e64 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x938>
  f59e26:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f59e29:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f59e2d:	48 63 d2             	movsxd rdx,edx
  f59e30:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f59e34:	48 85 c0             	test   rax,rax
  f59e37:	75 27                	jne    f59e60 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x934>
  f59e39:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f59e3c:	48 98                	cdqe
  f59e3e:	48 c1 e0 03          	shl    rax,0x3
  f59e42:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f59e46:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f59e4a:	48 89 d6             	mov    rsi,rdx
  f59e4d:	48 89 c7             	mov    rdi,rax
  f59e50:	e8 e6 9a c7 ff       	call   bd393b <_ZN19KPlayerRegularClearD1Ev@@Base+0x1b1c3>
  f59e55:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f59e59:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f59e5e:	74 11                	je     f59e71 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x945>
  f59e60:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f59e64:	83 7d fc 03          	cmp    DWORD PTR [rbp-0x4],0x3
  f59e68:	0f 9e c0             	setle  al
  f59e6b:	84 c0                	test   al,al
  f59e6d:	75 b7                	jne    f59e26 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x8fa>
  f59e6f:	eb 01                	jmp    f59e72 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x946>
  f59e71:	90                   	nop
  f59e72:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f59e77:	74 60                	je     f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59e79:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f59e7d:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  f59e80:	83 f8 01             	cmp    eax,0x1
  f59e83:	74 17                	je     f59e9c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x970>
  f59e85:	83 f8 02             	cmp    eax,0x2
  f59e88:	74 32                	je     f59ebc <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x990>
  f59e8a:	85 c0                	test   eax,eax
  f59e8c:	75 4b                	jne    f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59e8e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f59e92:	48 89 c7             	mov    rdi,rax
  f59e95:	e8 26 a5 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59e9a:	eb 3d                	jmp    f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59e9c:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f59ea1:	74 35                	je     f59ed8 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ac>
  f59ea3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f59ea7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59eaa:	48 83 c0 70          	add    rax,0x70
  f59eae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59eb1:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f59eb5:	48 89 d7             	mov    rdi,rdx
  f59eb8:	ff d0                	call   rax
  f59eba:	eb 1d                	jmp    f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59ebc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f59ec0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59ec3:	48 83 c0 60          	add    rax,0x60
  f59ec7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f59eca:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f59ece:	48 89 d7             	mov    rdi,rdx
  f59ed1:	ff d0                	call   rax
  f59ed3:	eb 04                	jmp    f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59ed5:	90                   	nop
  f59ed6:	eb 01                	jmp    f59ed9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9ad>
  f59ed8:	90                   	nop
  f59ed9:	c9                   	leave
  f59eda:	c3                   	ret

# deleting and base destructor normal closure

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f596c4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x198>:
  f596c4:	55                   	push   rbp
  f596c5:	48 89 e5             	mov    rbp,rsp
  f596c8:	41 54                	push   r12
  f596ca:	53                   	push   rbx
  f596cb:	48 83 ec 10          	sub    rsp,0x10
  f596cf:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f596d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f596d7:	48 8b 15 5a 46 f3 00 	mov    rdx,QWORD PTR [rip+0xf3465a]        # 1e8dd38 <_ZTV9KPackFile@@Base+0x2674f8>
  f596de:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f596e2:	48 89 10             	mov    QWORD PTR [rax],rdx
  f596e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f596e9:	48 89 c7             	mov    rdi,rax
  f596ec:	e8 4d 04 00 00       	call   f59b3e <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x612>
  f596f1:	eb 1f                	jmp    f59712 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1e6>
  f596f3:	89 d3                	mov    ebx,edx
  f596f5:	49 89 c4             	mov    r12,rax
  f596f8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f596fc:	48 89 c7             	mov    rdi,rax
  f596ff:	e8 dc 05 00 00       	call   f59ce0 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x7b4>
  f59704:	4c 89 e0             	mov    rax,r12
  f59707:	48 63 d3             	movsxd rdx,ebx
  f5970a:	48 89 c7             	mov    rdi,rax
  f5970d:	e8 16 21 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f59712:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f59716:	48 89 c7             	mov    rdi,rax
  f59719:	e8 c2 05 00 00       	call   f59ce0 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x7b4>
  f5971e:	b8 00 00 00 00       	mov    eax,0x0
  f59723:	84 c0                	test   al,al
  f59725:	74 0c                	je     f59733 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x207>
  f59727:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5972b:	48 89 c7             	mov    rdi,rax
  f5972e:	e8 8d ac 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59733:	48 83 c4 10          	add    rsp,0x10
  f59737:	5b                   	pop    rbx
  f59738:	41 5c                	pop    r12
  f5973a:	c9                   	leave
  f5973b:	c3                   	ret
  f5973c:	55                   	push   rbp
  f5973d:	48 89 e5             	mov    rbp,rsp
  f59740:	48 83 ec 10          	sub    rsp,0x10
  f59744:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59748:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5974c:	48 89 c7             	mov    rdi,rax
  f5974f:	e8 70 ff ff ff       	call   f596c4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x198>
  f59754:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59758:	48 89 c7             	mov    rdi,rax
  f5975b:	e8 60 ac 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59760:	c9                   	leave
  f59761:	c3                   	ret

# base destructor

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59ce0 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x7b4>:
  f59ce0:	55                   	push   rbp
  f59ce1:	48 89 e5             	mov    rbp,rsp
  f59ce4:	48 83 ec 10          	sub    rsp,0x10
  f59ce8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59cec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59cf0:	48 8b 15 d1 2d f3 00 	mov    rdx,QWORD PTR [rip+0xf32dd1]        # 1e8cac8 <_ZTV5IFile@@Base+0x2661e8>
  f59cf7:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f59cfb:	48 89 10             	mov    QWORD PTR [rax],rdx
  f59cfe:	b8 00 00 00 00       	mov    eax,0x0
  f59d03:	84 c0                	test   al,al
  f59d05:	74 0c                	je     f59d13 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x7e7>
  f59d07:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59d0b:	48 89 c7             	mov    rdi,rax
  f59d0e:	e8 ad a6 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59d13:	c9                   	leave
  f59d14:	c3                   	ret
  f59d15:	90                   	nop

# slot exchange

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000bd393b <_ZN19KPlayerRegularClearD1Ev@@Base+0x1b1c3>:
  bd393b:	55                   	push   rbp
  bd393c:	48 89 e5             	mov    rbp,rsp
  bd393f:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  bd3943:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  bd3947:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  bd394b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  bd394f:	48 87 02             	xchg   QWORD PTR [rdx],rax
  bd3952:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  bd3956:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  bd395a:	c9                   	leave
  bd395b:	c3                   	ret

# holder null/positive release and assignment

<input>:     file format elf64-x86-64


Disassembly of section .text:

00000000006d869e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe394>:
  6d869e:	55                   	push   rbp
  6d869f:	48 89 e5             	mov    rbp,rsp
  6d86a2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86a6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86aa:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d86b1:	c9                   	leave
  6d86b2:	c3                   	ret
  6d86b3:	90                   	nop
  6d86b4:	55                   	push   rbp
  6d86b5:	48 89 e5             	mov    rbp,rsp
  6d86b8:	48 83 ec 10          	sub    rsp,0x10
  6d86bc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86c4:	48 89 c7             	mov    rdi,rax
  6d86c7:	e8 56 00 00 00       	call   6d8722 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe418>
  6d86cc:	c9                   	leave
  6d86cd:	c3                   	ret
  6d86ce:	55                   	push   rbp
  6d86cf:	48 89 e5             	mov    rbp,rsp
  6d86d2:	48 83 ec 10          	sub    rsp,0x10
  6d86d6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d86da:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6d86de:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86e2:	48 89 c7             	mov    rdi,rax
  6d86e5:	e8 38 00 00 00       	call   6d8722 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe418>
  6d86ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86ee:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6d86f2:	48 89 10             	mov    QWORD PTR [rax],rdx
  6d86f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d86f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d86fc:	c9                   	leave
  6d86fd:	c3                   	ret
  6d86fe:	55                   	push   rbp
  6d86ff:	48 89 e5             	mov    rbp,rsp
  6d8702:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d8706:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d870a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d870d:	c9                   	leave
  6d870e:	c3                   	ret
  6d870f:	90                   	nop
  6d8710:	55                   	push   rbp
  6d8711:	48 89 e5             	mov    rbp,rsp
  6d8714:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d8718:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d871c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d871f:	c9                   	leave
  6d8720:	c3                   	ret
  6d8721:	90                   	nop
  6d8722:	55                   	push   rbp
  6d8723:	48 89 e5             	mov    rbp,rsp
  6d8726:	48 83 ec 10          	sub    rsp,0x10
  6d872a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d872e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d8732:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8735:	48 85 c0             	test   rax,rax
  6d8738:	74 28                	je     6d8762 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe458>
  6d873a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d873e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8741:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d8744:	48 83 c0 60          	add    rax,0x60
  6d8748:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6d874b:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6d874f:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6d8752:	48 89 d7             	mov    rdi,rdx
  6d8755:	ff d0                	call   rax
  6d8757:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d875b:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  6d8762:	c9                   	leave
  6d8763:	c3                   	ret

# static mode1 initialization

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59c7d <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x751>:
  f59c7d:	55                   	push   rbp
  f59c7e:	48 89 e5             	mov    rbp,rsp
  f59c81:	48 83 ec 10          	sub    rsp,0x10
  f59c85:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  f59c88:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
  f59c8b:	83 7d fc 01          	cmp    DWORD PTR [rbp-0x4],0x1
  f59c8f:	75 38                	jne    f59cc9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x79d>
  f59c91:	81 7d f8 ff ff 00 00 	cmp    DWORD PTR [rbp-0x8],0xffff
  f59c98:	75 2f                	jne    f59cc9 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x79d>
  f59c9a:	48 8b 05 57 0e f3 00 	mov    rax,QWORD PTR [rip+0xf30e57]        # 1e8aaf8 <_ZN9KPackFile10ms_RecycleE@@Base-0x2a736a8>
  f59ca1:	48 89 c7             	mov    rdi,rax
  f59ca4:	e8 19 01 00 00       	call   f59dc2 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x896>
  f59ca9:	48 8b 05 f0 3f f3 00 	mov    rax,QWORD PTR [rip+0xf33ff0]        # 1e8dca0 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xf33cec>
  f59cb0:	48 8b 15 d1 39 f3 00 	mov    rdx,QWORD PTR [rip+0xf339d1]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  f59cb7:	48 8b 0d 3a 0e f3 00 	mov    rcx,QWORD PTR [rip+0xf30e3a]        # 1e8aaf8 <_ZN9KPackFile10ms_RecycleE@@Base-0x2a736a8>
  f59cbe:	48 89 ce             	mov    rsi,rcx
  f59cc1:	48 89 c7             	mov    rdi,rax
  f59cc4:	e8 2f 20 4f ff       	call   44bcf8 <__cxa_atexit@plt>
  f59cc9:	c9                   	leave
  f59cca:	c3                   	ret
  f59ccb:	55                   	push   rbp
  f59ccc:	48 89 e5             	mov    rbp,rsp
  f59ccf:	be ff ff 00 00       	mov    esi,0xffff
  f59cd4:	bf 01 00 00 00       	mov    edi,0x1
  f59cd9:	e8 9f ff ff ff       	call   f59c7d <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x751>
  f59cde:	c9                   	leave
  f59cdf:	c3                   	ret

# four-slot acquisition and original allocation branches

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59edc <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9b0>:
  f59edc:	55                   	push   rbp
  f59edd:	48 89 e5             	mov    rbp,rsp
  f59ee0:	41 55                	push   r13
  f59ee2:	41 54                	push   r12
  f59ee4:	53                   	push   rbx
  f59ee5:	48 83 ec 28          	sub    rsp,0x28
  f59ee9:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f59eed:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  f59ef4:	00 
  f59ef5:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f59efc:	eb 3c                	jmp    f59f3a <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa0e>
  f59efe:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f59f01:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f59f05:	48 63 d2             	movsxd rdx,edx
  f59f08:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f59f0c:	48 85 c0             	test   rax,rax
  f59f0f:	74 25                	je     f59f36 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa0a>
  f59f11:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f59f14:	48 98                	cdqe
  f59f16:	48 c1 e0 03          	shl    rax,0x3
  f59f1a:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  f59f1e:	be 00 00 00 00       	mov    esi,0x0
  f59f23:	48 89 c7             	mov    rdi,rax
  f59f26:	e8 10 9a c7 ff       	call   bd393b <_ZN19KPlayerRegularClearD1Ev@@Base+0x1b1c3>
  f59f2b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f59f2f:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f59f34:	75 11                	jne    f59f47 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa1b>
  f59f36:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f59f3a:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  f59f3e:	0f 9e c0             	setle  al
  f59f41:	84 c0                	test   al,al
  f59f43:	75 b9                	jne    f59efe <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x9d2>
  f59f45:	eb 01                	jmp    f59f48 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa1c>
  f59f47:	90                   	nop
  f59f48:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f59f4d:	75 55                	jne    f59fa4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa78>
  f59f4f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f59f53:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  f59f56:	85 c0                	test   eax,eax
  f59f58:	75 10                	jne    f59f6a <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa3e>
  f59f5a:	bf 28 00 00 00       	mov    edi,0x28
  f59f5f:	e8 9c ab 3f 00       	call   1354b00 <__libc_malloc@@Base>
  f59f64:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f59f68:	eb 3a                	jmp    f59fa4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa78>
  f59f6a:	bf 28 00 00 00       	mov    edi,0x28
  f59f6f:	e8 8c b0 3f 00       	call   1355000 <_Znam@@Base>
  f59f74:	48 89 c3             	mov    rbx,rax
  f59f77:	48 89 d8             	mov    rax,rbx
  f59f7a:	48 89 c7             	mov    rdi,rax
  f59f7d:	e8 ca f6 ff ff       	call   f5964c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  f59f82:	eb 1c                	jmp    f59fa0 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xa74>
  f59f84:	41 89 d4             	mov    r12d,edx
  f59f87:	49 89 c5             	mov    r13,rax
  f59f8a:	48 89 df             	mov    rdi,rbx
  f59f8d:	e8 2e a4 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f59f92:	4c 89 e8             	mov    rax,r13
  f59f95:	49 63 d4             	movsxd rdx,r12d
  f59f98:	48 89 c7             	mov    rdi,rax
  f59f9b:	e8 88 18 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f59fa0:	48 89 5d d0          	mov    QWORD PTR [rbp-0x30],rbx
  f59fa4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f59fa8:	48 83 c4 28          	add    rsp,0x28
  f59fac:	5b                   	pop    rbx
  f59fad:	41 5c                	pop    r12
  f59faf:	41 5d                	pop    r13
  f59fb1:	c9                   	leave
  f59fb2:	c3                   	ret

# fresh KPackFile constructor

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5964c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>:
  f5964c:	55                   	push   rbp
  f5964d:	48 89 e5             	mov    rbp,rsp
  f59650:	48 83 ec 10          	sub    rsp,0x10
  f59654:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59658:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5965c:	48 89 c7             	mov    rdi,rax
  f5965f:	e8 d8 06 00 00       	call   f59d3c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x810>
  f59664:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59668:	48 8b 15 c9 46 f3 00 	mov    rdx,QWORD PTR [rip+0xf346c9]        # 1e8dd38 <_ZTV9KPackFile@@Base+0x2674f8>
  f5966f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f59673:	48 89 10             	mov    QWORD PTR [rax],rdx
  f59676:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5967a:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f59681:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59685:	66 c7 40 0c 00 00    	mov    WORD PTR [rax+0xc],0x0
  f5968b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5968f:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  f59696:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5969a:	66 c7 40 0e ff ff    	mov    WORD PTR [rax+0xe],0xffff
  f596a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f596a4:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f596ab:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f596af:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  f596b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f596ba:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f596c1:	00 
  f596c2:	c9                   	leave
  f596c3:	c3                   	ret

# IFile base constructor

<input>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f59d3c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x810>:
  f59d3c:	55                   	push   rbp
  f59d3d:	48 89 e5             	mov    rbp,rsp
  f59d40:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f59d44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f59d48:	48 8b 15 79 2d f3 00 	mov    rdx,QWORD PTR [rip+0xf32d79]        # 1e8cac8 <_ZTV5IFile@@Base+0x2661e8>
  f59d4f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f59d53:	48 89 10             	mov    QWORD PTR [rax],rdx
  f59d56:	c9                   	leave
  f59d57:	c3                   	ret
