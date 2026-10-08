
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a2804 <KMissleSet::~KMissleSet()@@Base+0xd512>:
  6a2804:	55                   	push   %rbp
  6a2805:	48 89 e5             	mov    %rsp,%rbp
  6a2808:	41 54                	push   %r12
  6a280a:	53                   	push   %rbx
  6a280b:	48 83 c4 80          	add    $0xffffffffffffff80,%rsp
  6a280f:	48 89 7d 98          	mov    %rdi,-0x68(%rbp)
  6a2813:	89 75 94             	mov    %esi,-0x6c(%rbp)
  6a2816:	89 55 90             	mov    %edx,-0x70(%rbp)
  6a2819:	89 4d 8c             	mov    %ecx,-0x74(%rbp)
  6a281c:	44 89 45 88          	mov    %r8d,-0x78(%rbp)
  6a2820:	44 89 4d 84          	mov    %r9d,-0x7c(%rbp)
  6a2824:	83 7d 8c ff          	cmpl   $0xffffffff,-0x74(%rbp)
  6a2828:	74 1c                	je     6a2846 <KMissleSet::~KMissleSet()@@Base+0xd554>
  6a282a:	83 7d 8c fe          	cmpl   $0xfffffffe,-0x74(%rbp)
  6a282e:	74 16                	je     6a2846 <KMissleSet::~KMissleSet()@@Base+0xd554>
  6a2830:	83 7d 8c 00          	cmpl   $0x0,-0x74(%rbp)
  6a2834:	78 06                	js     6a283c <KMissleSet::~KMissleSet()@@Base+0xd54a>
  6a2836:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a283a:	79 0a                	jns    6a2846 <KMissleSet::~KMissleSet()@@Base+0xd554>
  6a283c:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2841:	e9 10 0a 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2846:	48 c7 45 b0 00 00 00 	movq   $0x0,-0x50(%rbp)
  6a284d:	00 
  6a284e:	48 c7 45 b8 00 00 00 	movq   $0x0,-0x48(%rbp)
  6a2855:	00 
  6a2856:	48 c7 45 c0 00 00 00 	movq   $0x0,-0x40(%rbp)
  6a285d:	00 
  6a285e:	8b 45 84             	mov    -0x7c(%rbp),%eax
  6a2861:	83 f8 01             	cmp    $0x1,%eax
  6a2864:	0f 84 0e 02 00 00    	je     6a2a78 <KMissleSet::~KMissleSet()@@Base+0xd786>
  6a286a:	83 f8 02             	cmp    $0x2,%eax
  6a286d:	0f 84 0f 02 00 00    	je     6a2a82 <KMissleSet::~KMissleSet()@@Base+0xd790>
  6a2873:	85 c0                	test   %eax,%eax
  6a2875:	0f 85 98 04 00 00    	jne    6a2d13 <KMissleSet::~KMissleSet()@@Base+0xda21>
  6a287b:	48 8b 05 46 bc 7e 01 	mov    0x17ebc46(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a2882:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6a2889:	8b 55 94             	mov    -0x6c(%rbp),%edx
  6a288c:	89 d6                	mov    %edx,%esi
  6a288e:	48 89 c7             	mov    %rax,%rdi
  6a2891:	e8 98 8b e1 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  6a2896:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  6a289a:	48 83 7d c0 00       	cmpq   $0x0,-0x40(%rbp)
  6a289f:	74 17                	je     6a28b8 <KMissleSet::~KMissleSet()@@Base+0xd5c6>
  6a28a1:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a28a5:	48 89 c7             	mov    %rax,%rdi
  6a28a8:	e8 1d 76 e1 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  6a28ad:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a28b1:	8b 40 74             	mov    0x74(%rax),%eax
  6a28b4:	85 c0                	test   %eax,%eax
  6a28b6:	79 07                	jns    6a28bf <KMissleSet::~KMissleSet()@@Base+0xd5cd>
  6a28b8:	b8 01 00 00 00       	mov    $0x1,%eax
  6a28bd:	eb 05                	jmp    6a28c4 <KMissleSet::~KMissleSet()@@Base+0xd5d2>
  6a28bf:	b8 00 00 00 00       	mov    $0x0,%eax
  6a28c4:	84 c0                	test   %al,%al
  6a28c6:	74 0a                	je     6a28d2 <KMissleSet::~KMissleSet()@@Base+0xd5e0>
  6a28c8:	b8 00 00 00 00       	mov    $0x0,%eax
  6a28cd:	e9 84 09 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a28d2:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a28d6:	48 89 c7             	mov    %rax,%rdi
  6a28d9:	e8 10 76 e1 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  6a28de:	85 c0                	test   %eax,%eax
  6a28e0:	0f 95 c0             	setne  %al
  6a28e3:	84 c0                	test   %al,%al
  6a28e5:	74 2a                	je     6a2911 <KMissleSet::~KMissleSet()@@Base+0xd61f>
  6a28e7:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a28eb:	48 89 c7             	mov    %rax,%rdi
  6a28ee:	e8 15 76 e1 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  6a28f3:	89 c2                	mov    %eax,%edx
  6a28f5:	48 8b 05 cc bb 7e 01 	mov    0x17ebbcc(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a28fc:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  6a2903:	89 d6                	mov    %edx,%esi
  6a2905:	48 89 c7             	mov    %rax,%rdi
  6a2908:	e8 2f 26 e3 ff       	call   4d4f3c <KBlueBoss::~KBlueBoss()@@Base+0x456>
  6a290d:	48 89 45 b8          	mov    %rax,-0x48(%rbp)
  6a2911:	83 7d 8c ff          	cmpl   $0xffffffff,-0x74(%rbp)
  6a2915:	0f 85 d1 00 00 00    	jne    6a29ec <KMissleSet::~KMissleSet()@@Base+0xd6fa>
  6a291b:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a291f:	79 0a                	jns    6a292b <KMissleSet::~KMissleSet()@@Base+0xd639>
  6a2921:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2926:	e9 2b 09 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a292b:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a292f:	8b 40 18             	mov    0x18(%rax),%eax
  6a2932:	83 f8 03             	cmp    $0x3,%eax
  6a2935:	74 0c                	je     6a2943 <KMissleSet::~KMissleSet()@@Base+0xd651>
  6a2937:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a293b:	8b 40 18             	mov    0x18(%rax),%eax
  6a293e:	83 f8 19             	cmp    $0x19,%eax
  6a2941:	75 08                	jne    6a294b <KMissleSet::~KMissleSet()@@Base+0xd659>
  6a2943:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2946:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2949:	eb 29                	jmp    6a2974 <KMissleSet::~KMissleSet()@@Base+0xd682>
  6a294b:	8b 4d 88             	mov    -0x78(%rbp),%ecx
  6a294e:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a2952:	8b 50 7c             	mov    0x7c(%rax),%edx
  6a2955:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a2959:	8b 40 74             	mov    0x74(%rax),%eax
  6a295c:	89 c6                	mov    %eax,%esi
  6a295e:	48 8b 05 83 a0 7e 01 	mov    0x17ea083(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6a2965:	48 8d b8 20 34 00 00 	lea    0x3420(%rax),%rdi
  6a296c:	e8 99 ea f9 ff       	call   64140a <KResListSvr::~KResListSvr()@@Base+0x1725a>
  6a2971:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2974:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2978:	7e 0f                	jle    6a2989 <KMissleSet::~KMissleSet()@@Base+0xd697>
  6a297a:	48 8b 05 cf 88 7e 01 	mov    0x17e88cf(%rip),%rax        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6a2981:	8b 40 08             	mov    0x8(%rax),%eax
  6a2984:	3b 45 88             	cmp    -0x78(%rbp),%eax
  6a2987:	7f 0a                	jg     6a2993 <KMissleSet::~KMissleSet()@@Base+0xd6a1>
  6a2989:	b8 00 00 00 00       	mov    $0x0,%eax
  6a298e:	e9 c3 08 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2993:	48 8b 05 2e bb 7e 01 	mov    0x17ebb2e(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a299a:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6a29a1:	8b 55 88             	mov    -0x78(%rbp),%edx
  6a29a4:	89 d6                	mov    %edx,%esi
  6a29a6:	48 89 c7             	mov    %rax,%rdi
  6a29a9:	e8 80 8a e1 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  6a29ae:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  6a29b2:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  6a29b7:	75 0a                	jne    6a29c3 <KMissleSet::~KMissleSet()@@Base+0xd6d1>
  6a29b9:	b8 00 00 00 00       	mov    $0x0,%eax
  6a29be:	e9 93 08 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a29c3:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a29c7:	8b 50 74             	mov    0x74(%rax),%edx
  6a29ca:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6a29ce:	8b 40 74             	mov    0x74(%rax),%eax
  6a29d1:	39 c2                	cmp    %eax,%edx
  6a29d3:	74 0a                	je     6a29df <KMissleSet::~KMissleSet()@@Base+0xd6ed>
  6a29d5:	b8 00 00 00 00       	mov    $0x0,%eax
  6a29da:	e9 77 08 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a29df:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  6a29e3:	48 89 45 b0          	mov    %rax,-0x50(%rbp)
  6a29e7:	e9 3e 03 00 00       	jmp    6a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>
