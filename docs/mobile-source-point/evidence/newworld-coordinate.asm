
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e497be <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3df3a>:
  e497be:	55                   	push   %rbp
  e497bf:	48 89 e5             	mov    %rsp,%rbp
  e497c2:	53                   	push   %rbx
  e497c3:	48 81 ec 88 00 00 00 	sub    $0x88,%rsp
  e497ca:	48 89 7d 88          	mov    %rdi,-0x78(%rbp)
  e497ce:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  e497d2:	48 89 c7             	mov    %rax,%rdi
  e497d5:	e8 90 ba fe ff       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  e497da:	89 45 98             	mov    %eax,-0x68(%rbp)
  e497dd:	83 7d 98 00          	cmpl   $0x0,-0x68(%rbp)
  e497e1:	79 0a                	jns    e497ed <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3df69>
  e497e3:	b8 00 00 00 00       	mov    $0x0,%eax
  e497e8:	e9 c0 05 00 00       	jmp    e49dad <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3e529>
  e497ed:	c7 45 9c 00 00 00 00 	movl   $0x0,-0x64(%rbp)
  e497f4:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  e497f8:	48 89 c7             	mov    %rax,%rdi
  e497fb:	e8 f7 b4 13 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e49800:	83 f8 03             	cmp    $0x3,%eax
  e49803:	0f 9f c0             	setg   %al
  e49806:	84 c0                	test   %al,%al
  e49808:	0f 84 89 05 00 00    	je     e49d97 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x3e513>
  e4980e:	48 8b 05 b3 4c 04 01 	mov    0x1044cb3(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e49815:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e4981c:	8b 55 98             	mov    -0x68(%rbp),%edx
  e4981f:	89 d6                	mov    %edx,%esi
  e49821:	48 89 c7             	mov    %rax,%rdi
  e49824:	e8 13 b7 68 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e49829:	48 89 45 a8          	mov    %rax,-0x58(%rbp)
  e4982d:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  e49831:	be 01 00 00 00       	mov    $0x1,%esi
  e49836:	48 89 c7             	mov    %rax,%rdi
  e49839:	e8 5c be 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e4983e:	f2 48 0f 2c c0       	cvttsd2si %xmm0,%rax
  e49843:	89 45 b4             	mov    %eax,-0x4c(%rbp)
  e49846:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  e4984a:	be 02 00 00 00       	mov    $0x2,%esi
  e4984f:	48 89 c7             	mov    %rax,%rdi
  e49852:	e8 43 be 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e49857:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e4985b:	c1 e0 05             	shl    $0x5,%eax
  e4985e:	89 45 b8             	mov    %eax,-0x48(%rbp)
  e49861:	48 8b 45 88          	mov    -0x78(%rbp),%rax
  e49865:	be 03 00 00 00       	mov    $0x3,%esi
  e4986a:	48 89 c7             	mov    %rax,%rdi
  e4986d:	e8 28 be 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e49872:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e49876:	c1 e0 05             	shl    $0x5,%eax
  e49879:	89 45 bc             	mov    %eax,-0x44(%rbp)
