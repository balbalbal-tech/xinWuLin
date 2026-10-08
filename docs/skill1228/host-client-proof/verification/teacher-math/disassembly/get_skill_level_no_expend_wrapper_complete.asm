
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e636e0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e5c>:
  e636e0:	55                   	push   %rbp
  e636e1:	48 89 e5             	mov    %rsp,%rbp
  e636e4:	48 83 ec 40          	sub    $0x40,%rsp
  e636e8:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  e636ec:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e636f0:	48 89 c7             	mov    %rax,%rdi
  e636f3:	e8 72 1b fd ff       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e636f8:	89 45 dc             	mov    %eax,-0x24(%rbp)
  e636fb:	83 7d dc 00          	cmpl   $0x0,-0x24(%rbp)
  e636ff:	7f 16                	jg     e63717 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57e93>
  e63701:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63705:	48 89 c7             	mov    %rax,%rdi
  e63708:	e8 a5 22 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e6370d:	b8 01 00 00 00       	mov    $0x1,%eax
  e63712:	e9 6a 01 00 00       	jmp    e63881 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ffd>
  e63717:	48 8b 05 aa ad 02 01 	mov    0x102adaa(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e6371e:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e63725:	8b 55 dc             	mov    -0x24(%rbp),%edx
  e63728:	89 d6                	mov    %edx,%esi
  e6372a:	48 89 c7             	mov    %rax,%rdi
  e6372d:	e8 0a 18 67 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e63732:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  e63736:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  e6373b:	75 16                	jne    e63753 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ecf>
  e6373d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63741:	48 89 c7             	mov    %rax,%rdi
  e63744:	e8 69 22 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e63749:	b8 01 00 00 00       	mov    $0x1,%eax
  e6374e:	e9 2e 01 00 00       	jmp    e63881 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ffd>
  e63753:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  e63757:	8b 90 78 01 00 00    	mov    0x178(%rax),%edx
  e6375d:	48 8b 05 64 ad 02 01 	mov    0x102ad64(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e63764:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  e6376b:	89 d6                	mov    %edx,%esi
  e6376d:	48 89 c7             	mov    %rax,%rdi
  e63770:	e8 b9 7c 65 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e63775:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  e63779:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  e6377e:	75 16                	jne    e63796 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57f12>
  e63780:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63784:	48 89 c7             	mov    %rax,%rdi
  e63787:	e8 26 22 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e6378c:	b8 01 00 00 00       	mov    $0x1,%eax
  e63791:	e9 eb 00 00 00       	jmp    e63881 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ffd>
  e63796:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e6379a:	48 89 c7             	mov    %rax,%rdi
  e6379d:	e8 55 15 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e637a2:	83 e8 01             	sub    $0x1,%eax
  e637a5:	89 45 f0             	mov    %eax,-0x10(%rbp)
  e637a8:	83 7d f0 01          	cmpl   $0x1,-0x10(%rbp)
  e637ac:	74 16                	je     e637c4 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57f40>
  e637ae:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e637b2:	48 89 c7             	mov    %rax,%rdi
  e637b5:	e8 f8 21 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e637ba:	b8 01 00 00 00       	mov    $0x1,%eax
  e637bf:	e9 bd 00 00 00       	jmp    e63881 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ffd>
  e637c4:	c7 45 f4 00 00 00 00 	movl   $0x0,-0xc(%rbp)
  e637cb:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e637cf:	be 01 00 00 00       	mov    $0x1,%esi
  e637d4:	48 89 c7             	mov    %rax,%rdi
  e637d7:	e8 b9 1c 12 00       	call   f85495 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3b51>
  e637dc:	85 c0                	test   %eax,%eax
  e637de:	0f 95 c0             	setne  %al
  e637e1:	84 c0                	test   %al,%al
  e637e3:	74 1a                	je     e637ff <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57f7b>
  e637e5:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e637e9:	be 01 00 00 00       	mov    $0x1,%esi
  e637ee:	48 89 c7             	mov    %rax,%rdi
  e637f1:	e8 a4 1e 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e637f6:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e637fa:	89 45 f4             	mov    %eax,-0xc(%rbp)
  e637fd:	eb 2e                	jmp    e6382d <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57fa9>
  e637ff:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63803:	be 01 00 00 00       	mov    $0x1,%esi
  e63808:	48 89 c7             	mov    %rax,%rdi
  e6380b:	e8 ea 1e 12 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e63810:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  e63814:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  e63818:	48 89 c6             	mov    %rax,%rsi
  e6381b:	48 8b 05 fe a0 02 01 	mov    0x102a0fe(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  e63822:	48 89 c7             	mov    %rax,%rdi
  e63825:	e8 32 1a b8 ff       	call   9e525c <_ZN11KAffairDataD1Ev@@Base+0x2ab1e>
  e6382a:	89 45 f4             	mov    %eax,-0xc(%rbp)
  e6382d:	83 7d f4 00          	cmpl   $0x0,-0xc(%rbp)
  e63831:	7e 09                	jle    e6383c <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57fb8>
  e63833:	81 7d f4 ff ff 00 00 	cmpl   $0xffff,-0xc(%rbp)
  e6383a:	7e 13                	jle    e6384f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57fcb>
  e6383c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63840:	48 89 c7             	mov    %rax,%rdi
  e63843:	e8 6a 21 12 00       	call   f859b2 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x406e>
  e63848:	b8 01 00 00 00       	mov    $0x1,%eax
  e6384d:	eb 32                	jmp    e63881 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x57ffd>
  e6384f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  e63853:	48 8d 88 d8 14 00 00 	lea    0x14d8(%rax),%rcx
  e6385a:	8b 45 f4             	mov    -0xc(%rbp),%eax
  e6385d:	ba 00 00 00 00       	mov    $0x0,%edx
  e63862:	89 c6                	mov    %eax,%esi
  e63864:	48 89 cf             	mov    %rcx,%rdi
  e63867:	e8 7a ec 68 ff       	call   4f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>
  e6386c:	f2 0f 2a c0          	cvtsi2sd %eax,%xmm0
  e63870:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e63874:	48 89 c7             	mov    %rax,%rdi
  e63877:	e8 88 21 12 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  e6387c:	b8 01 00 00 00       	mov    $0x1,%eax
  e63881:	c9                   	leave
  e63882:	c3                   	ret
