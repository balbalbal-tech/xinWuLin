
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000554678 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22daa>:
  554678:	55                   	push   %rbp
  554679:	48 89 e5             	mov    %rsp,%rbp
  55467c:	48 83 ec 10          	sub    $0x10,%rsp
  554680:	48 89 7d f8          	mov    %rdi,-0x8(%rbp)
  554684:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  554688:	ba c0 00 00 00       	mov    $0xc0,%edx
  55468d:	be 00 00 00 00       	mov    $0x0,%esi
  554692:	48 89 c7             	mov    %rax,%rdi
  554695:	e8 ce 6b ef ff       	call   44b268 <memset@plt>
  55469a:	c9                   	leave
  55469b:	c3                   	ret


recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005546b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22de8>:
  5546b6:	55                   	push   %rbp
  5546b7:	48 89 e5             	mov    %rsp,%rbp
  5546ba:	48 83 ec 20          	sub    $0x20,%rsp
  5546be:	48 89 7d e8          	mov    %rdi,-0x18(%rbp)
  5546c2:	c7 45 fc 00 00 00 00 	movl   $0x0,-0x4(%rbp)
  5546c9:	eb 3f                	jmp    55470a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22e3c>
  5546cb:	8b 55 fc             	mov    -0x4(%rbp),%edx
  5546ce:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  5546d2:	48 63 d2             	movslq %edx,%rdx
  5546d5:	48 8b 04 d0          	mov    (%rax,%rdx,8),%rax
  5546d9:	48 85 c0             	test   %rax,%rax
  5546dc:	74 28                	je     554706 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22e38>
  5546de:	8b 55 fc             	mov    -0x4(%rbp),%edx
  5546e1:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  5546e5:	48 63 d2             	movslq %edx,%rdx
  5546e8:	48 8b 04 d0          	mov    (%rax,%rdx,8),%rax
  5546ec:	48 89 c7             	mov    %rax,%rdi
  5546ef:	e8 cc fc df 00       	call   13543c0 <_ZdaPv@@Base>
  5546f4:	8b 55 fc             	mov    -0x4(%rbp),%edx
  5546f7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  5546fb:	48 63 d2             	movslq %edx,%rdx
  5546fe:	48 c7 04 d0 00 00 00 	movq   $0x0,(%rax,%rdx,8)
  554705:	00 
  554706:	83 45 fc 01          	addl   $0x1,-0x4(%rbp)
  55470a:	83 7d fc 17          	cmpl   $0x17,-0x4(%rbp)
  55470e:	0f 9e c0             	setle  %al
  554711:	84 c0                	test   %al,%al
  554713:	75 b6                	jne    5546cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22dfd>
  554715:	c9                   	leave
  554716:	c3                   	ret


recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000004b0b22 <Decrypt@@Base+0x3353>:
  4b0b22:	48 8b 05 9f d9 9d 01 	mov    0x19dd99f(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0b29:	48 8d b8 e8 08 13 00 	lea    0x1308e8(%rax),%rdi
  4b0b30:	e8 e3 3b 0a 00       	call   554718 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22e4a>


recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000004bf2a3 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x229>:
  4bf2a3:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  4bf2a7:	48 05 e8 08 13 00    	add    $0x1308e8,%rax
  4bf2ad:	48 89 c7             	mov    %rax,%rdi
  4bf2b0:	e8 c3 53 09 00       	call   554678 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22daa>


recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000554b99 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x232cb>:
  554b99:	bf d0 00 00 00       	mov    $0xd0,%edi
  554b9e:	e8 5d 04 e0 00       	call   1355000 <_Znam@@Base>
  554ba3:	48 89 c3             	mov    %rax,%rbx
  554ba6:	48 89 d8             	mov    %rbx,%rax
  554ba9:	48 89 c7             	mov    %rax,%rdi
  554bac:	e8 bf 1e 01 00       	call   566a70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x351a2>
  554bb1:	eb 1c                	jmp    554bcf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x23301>
  554bb3:	41 89 d4             	mov    %edx,%r12d
  554bb6:	49 89 c5             	mov    %rax,%r13
  554bb9:	48 89 df             	mov    %rbx,%rdi
  554bbc:	e8 ff f7 df 00       	call   13543c0 <_ZdaPv@@Base>
  554bc1:	4c 89 e8             	mov    %r13,%rax
  554bc4:	49 63 d4             	movslq %r12d,%rdx
  554bc7:	48 89 c7             	mov    %rax,%rdi
  554bca:	e8 59 6c ef ff       	call   44b828 <_Unwind_Resume@plt>
  554bcf:	48 89 d8             	mov    %rbx,%rax
  554bd2:	48 89 c2             	mov    %rax,%rdx
  554bd5:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  554bd9:	48 89 50 48          	mov    %rdx,0x48(%rax)
  554bdd:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  554be1:	48 8b 40 48          	mov    0x48(%rax),%rax
  554be5:	48 8b 00             	mov    (%rax),%rax
  554be8:	48 83 c0 18          	add    $0x18,%rax
  554bec:	48 8b 00             	mov    (%rax),%rax
  554bef:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  554bf3:	48 8b 4a 48          	mov    0x48(%rdx),%rcx
  554bf7:	ba 09 00 00 00       	mov    $0x9,%edx
  554bfc:	be 00 00 00 00       	mov    $0x0,%esi
  554c01:	48 89 cf             	mov    %rcx,%rdi
  554c04:	ff d0                	call   *%rax
