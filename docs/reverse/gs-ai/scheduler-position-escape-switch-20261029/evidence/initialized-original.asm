
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b932 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0xae>:
  e0b932:	55                   	push   %rbp
  e0b933:	48 89 e5             	mov    %rsp,%rbp
  e0b936:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  e0b93a:	89 75 f4             	mov    %esi,-0xc(%rbp)
  e0b93d:	89 55 f0             	mov    %edx,-0x10(%rbp)
  e0b940:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  e0b944:	78 1e                	js     e0b964 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0xe0>
  e0b946:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  e0b94a:	7f 18                	jg     e0b964 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0xe0>
  e0b94c:	8b 55 f4             	mov    -0xc(%rbp),%edx
  e0b94f:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  e0b953:	48 63 d2             	movslq %edx,%rdx
  e0b956:	8b 4d f0             	mov    -0x10(%rbp),%ecx
  e0b959:	89 4c 90 08          	mov    %ecx,0x8(%rax,%rdx,4)
  e0b95d:	b8 01 00 00 00       	mov    $0x1,%eax
  e0b962:	eb 05                	jmp    e0b969 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0xe5>
  e0b964:	b8 00 00 00 00       	mov    $0x0,%eax
  e0b969:	c9                   	leave
  e0b96a:	c3                   	ret


recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000055490b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x2303d>:
  55490b:	bf d0 00 00 00       	mov    $0xd0,%edi
  554910:	e8 eb 06 e0 00       	call   1355000 <_Znam@@Base>
  554915:	48 89 c3             	mov    %rax,%rbx
  554918:	48 89 d8             	mov    %rbx,%rax
  55491b:	48 89 c7             	mov    %rax,%rdi
  55491e:	e8 9d 85 8a 00       	call   dfcec0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x132ca>
  554923:	eb 1c                	jmp    554941 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x23073>
  554925:	41 89 d4             	mov    %edx,%r12d
  554928:	49 89 c5             	mov    %rax,%r13
  55492b:	48 89 df             	mov    %rbx,%rdi
  55492e:	e8 8d fa df 00       	call   13543c0 <_ZdaPv@@Base>
  554933:	4c 89 e8             	mov    %r13,%rax
  554936:	49 63 d4             	movslq %r12d,%rdx
  554939:	48 89 c7             	mov    %rax,%rdi
  55493c:	e8 e7 6e ef ff       	call   44b828 <_Unwind_Resume@plt>
  554941:	48 89 d8             	mov    %rbx,%rax
  554944:	48 89 c2             	mov    %rax,%rdx
  554947:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  55494b:	48 89 50 18          	mov    %rdx,0x18(%rax)
  55494f:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  554953:	48 8b 40 18          	mov    0x18(%rax),%rax
  554957:	48 8b 00             	mov    (%rax),%rax
  55495a:	48 83 c0 18          	add    $0x18,%rax
  55495e:	48 8b 00             	mov    (%rax),%rax
  554961:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  554965:	48 8b 4a 18          	mov    0x18(%rdx),%rcx
  554969:	ba 03 00 00 00       	mov    $0x3,%edx
  55496e:	be 00 00 00 00       	mov    $0x0,%esi
  554973:	48 89 cf             	mov    %rcx,%rdi
  554976:	ff d0                	call   *%rax
