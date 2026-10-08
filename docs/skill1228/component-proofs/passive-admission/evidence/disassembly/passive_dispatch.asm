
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
  6a29ec:	83 7d 8c fe          	cmpl   $0xfffffffe,-0x74(%rbp)
  6a29f0:	0f 85 27 03 00 00    	jne    6a2d1d <KMissleSet::~KMissleSet()@@Base+0xda2b>
  6a29f6:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a29fa:	7f 0a                	jg     6a2a06 <KMissleSet::~KMissleSet()@@Base+0xd714>
  6a29fc:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2a01:	e9 50 08 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2a06:	8b 45 88             	mov    -0x78(%rbp),%eax
  6a2a09:	89 c6                	mov    %eax,%esi
  6a2a0b:	48 8b 05 ee b5 7e 01 	mov    0x17eb5ee(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2a12:	48 89 c7             	mov    %rax,%rdi
  6a2a15:	e8 8e 4e f3 ff       	call   5d78a8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5fda>
  6a2a1a:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2a1d:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2a21:	7f 0a                	jg     6a2a2d <KMissleSet::~KMissleSet()@@Base+0xd73b>
  6a2a23:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2a28:	e9 29 08 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2a2d:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a2a31:	8b 58 74             	mov    0x74(%rax),%ebx
  6a2a34:	48 8b 05 c5 b5 7e 01 	mov    0x17eb5c5(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2a3b:	48 89 c7             	mov    %rax,%rdi
  6a2a3e:	e8 8f 4e f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2a43:	48 89 c1             	mov    %rax,%rcx
  6a2a46:	8b 45 88             	mov    -0x78(%rbp),%eax
  6a2a49:	48 63 d0             	movslq %eax,%rdx
  6a2a4c:	48 89 d0             	mov    %rdx,%rax
  6a2a4f:	48 c1 e0 03          	shl    $0x3,%rax
  6a2a53:	48 01 d0             	add    %rdx,%rax
  6a2a56:	48 c1 e0 05          	shl    $0x5,%rax
  6a2a5a:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2a5e:	8b 40 3c             	mov    0x3c(%rax),%eax
  6a2a61:	39 c3                	cmp    %eax,%ebx
  6a2a63:	0f 95 c0             	setne  %al
  6a2a66:	84 c0                	test   %al,%al
  6a2a68:	0f 84 b2 02 00 00    	je     6a2d20 <KMissleSet::~KMissleSet()@@Base+0xda2e>
  6a2a6e:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2a73:	e9 de 07 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2a78:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2a7d:	e9 d4 07 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2a82:	83 7d 94 00          	cmpl   $0x0,-0x6c(%rbp)
  6a2a86:	7e 71                	jle    6a2af9 <KMissleSet::~KMissleSet()@@Base+0xd807>
  6a2a88:	48 8b 05 c1 87 7e 01 	mov    0x17e87c1(%rip),%rax        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6a2a8f:	8b 40 14             	mov    0x14(%rax),%eax
  6a2a92:	3b 45 94             	cmp    -0x6c(%rbp),%eax
  6a2a95:	7e 62                	jle    6a2af9 <KMissleSet::~KMissleSet()@@Base+0xd807>
  6a2a97:	48 8b 05 62 b5 7e 01 	mov    0x17eb562(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2a9e:	48 89 c7             	mov    %rax,%rdi
  6a2aa1:	e8 2c 4e f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2aa6:	48 89 c1             	mov    %rax,%rcx
  6a2aa9:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2aac:	48 63 d0             	movslq %eax,%rdx
  6a2aaf:	48 89 d0             	mov    %rdx,%rax
  6a2ab2:	48 c1 e0 03          	shl    $0x3,%rax
  6a2ab6:	48 01 d0             	add    %rdx,%rax
  6a2ab9:	48 c1 e0 05          	shl    $0x5,%rax
  6a2abd:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2ac1:	8b 40 2c             	mov    0x2c(%rax),%eax
  6a2ac4:	85 c0                	test   %eax,%eax
  6a2ac6:	78 31                	js     6a2af9 <KMissleSet::~KMissleSet()@@Base+0xd807>
  6a2ac8:	48 8b 05 31 b5 7e 01 	mov    0x17eb531(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2acf:	48 89 c7             	mov    %rax,%rdi
  6a2ad2:	e8 fb 4d f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2ad7:	48 89 c1             	mov    %rax,%rcx
  6a2ada:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2add:	48 63 d0             	movslq %eax,%rdx
  6a2ae0:	48 89 d0             	mov    %rdx,%rax
  6a2ae3:	48 c1 e0 03          	shl    $0x3,%rax
  6a2ae7:	48 01 d0             	add    %rdx,%rax
  6a2aea:	48 c1 e0 05          	shl    $0x5,%rax
  6a2aee:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2af2:	8b 40 3c             	mov    0x3c(%rax),%eax
  6a2af5:	85 c0                	test   %eax,%eax
  6a2af7:	79 07                	jns    6a2b00 <KMissleSet::~KMissleSet()@@Base+0xd80e>
  6a2af9:	b8 01 00 00 00       	mov    $0x1,%eax
  6a2afe:	eb 05                	jmp    6a2b05 <KMissleSet::~KMissleSet()@@Base+0xd813>
  6a2b00:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2b05:	84 c0                	test   %al,%al
  6a2b07:	74 0a                	je     6a2b13 <KMissleSet::~KMissleSet()@@Base+0xd821>
  6a2b09:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2b0e:	e9 43 07 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2b13:	83 7d 8c ff          	cmpl   $0xffffffff,-0x74(%rbp)
  6a2b17:	0f 85 48 01 00 00    	jne    6a2c65 <KMissleSet::~KMissleSet()@@Base+0xd973>
  6a2b1d:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2b21:	79 0a                	jns    6a2b2d <KMissleSet::~KMissleSet()@@Base+0xd83b>
  6a2b23:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2b28:	e9 29 07 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2b2d:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2b31:	8b 40 18             	mov    0x18(%rax),%eax
  6a2b34:	83 f8 03             	cmp    $0x3,%eax
  6a2b37:	74 0c                	je     6a2b45 <KMissleSet::~KMissleSet()@@Base+0xd853>
  6a2b39:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2b3d:	8b 40 18             	mov    0x18(%rax),%eax
  6a2b40:	83 f8 19             	cmp    $0x19,%eax
  6a2b43:	75 08                	jne    6a2b4d <KMissleSet::~KMissleSet()@@Base+0xd85b>
  6a2b45:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2b48:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2b4b:	eb 7e                	jmp    6a2bcb <KMissleSet::~KMissleSet()@@Base+0xd8d9>
  6a2b4d:	44 8b 65 88          	mov    -0x78(%rbp),%r12d
  6a2b51:	48 8b 05 a8 b4 7e 01 	mov    0x17eb4a8(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2b58:	48 89 c7             	mov    %rax,%rdi
  6a2b5b:	e8 72 4d f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2b60:	48 89 c1             	mov    %rax,%rcx
  6a2b63:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2b66:	48 63 d0             	movslq %eax,%rdx
  6a2b69:	48 89 d0             	mov    %rdx,%rax
  6a2b6c:	48 c1 e0 03          	shl    $0x3,%rax
  6a2b70:	48 01 d0             	add    %rdx,%rax
  6a2b73:	48 c1 e0 05          	shl    $0x5,%rax
  6a2b77:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2b7b:	8b 98 90 00 00 00    	mov    0x90(%rax),%ebx
  6a2b81:	48 8b 05 78 b4 7e 01 	mov    0x17eb478(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2b88:	48 89 c7             	mov    %rax,%rdi
  6a2b8b:	e8 42 4d f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2b90:	48 89 c1             	mov    %rax,%rcx
  6a2b93:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2b96:	48 63 d0             	movslq %eax,%rdx
  6a2b99:	48 89 d0             	mov    %rdx,%rax
  6a2b9c:	48 c1 e0 03          	shl    $0x3,%rax
  6a2ba0:	48 01 d0             	add    %rdx,%rax
  6a2ba3:	48 c1 e0 05          	shl    $0x5,%rax
  6a2ba7:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2bab:	8b 40 3c             	mov    0x3c(%rax),%eax
  6a2bae:	44 89 e1             	mov    %r12d,%ecx
  6a2bb1:	89 da                	mov    %ebx,%edx
  6a2bb3:	89 c6                	mov    %eax,%esi
  6a2bb5:	48 8b 05 2c 9e 7e 01 	mov    0x17e9e2c(%rip),%rax        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6a2bbc:	48 8d b8 20 34 00 00 	lea    0x3420(%rax),%rdi
  6a2bc3:	e8 42 e8 f9 ff       	call   64140a <KResListSvr::~KResListSvr()@@Base+0x1725a>
  6a2bc8:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2bcb:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2bcf:	7e 0f                	jle    6a2be0 <KMissleSet::~KMissleSet()@@Base+0xd8ee>
  6a2bd1:	48 8b 05 78 86 7e 01 	mov    0x17e8678(%rip),%rax        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6a2bd8:	8b 40 08             	mov    0x8(%rax),%eax
  6a2bdb:	3b 45 88             	cmp    -0x78(%rbp),%eax
  6a2bde:	7f 0a                	jg     6a2bea <KMissleSet::~KMissleSet()@@Base+0xd8f8>
  6a2be0:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2be5:	e9 6c 06 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2bea:	48 8b 05 d7 b8 7e 01 	mov    0x17eb8d7(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6a2bf1:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6a2bf8:	8b 55 88             	mov    -0x78(%rbp),%edx
  6a2bfb:	89 d6                	mov    %edx,%esi
  6a2bfd:	48 89 c7             	mov    %rax,%rdi
  6a2c00:	e8 29 88 e1 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  6a2c05:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  6a2c09:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  6a2c0e:	75 0a                	jne    6a2c1a <KMissleSet::~KMissleSet()@@Base+0xd928>
  6a2c10:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2c15:	e9 3c 06 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2c1a:	48 8b 05 df b3 7e 01 	mov    0x17eb3df(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2c21:	48 89 c7             	mov    %rax,%rdi
  6a2c24:	e8 a9 4c f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2c29:	48 89 c1             	mov    %rax,%rcx
  6a2c2c:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2c2f:	48 63 d0             	movslq %eax,%rdx
  6a2c32:	48 89 d0             	mov    %rdx,%rax
  6a2c35:	48 c1 e0 03          	shl    $0x3,%rax
  6a2c39:	48 01 d0             	add    %rdx,%rax
  6a2c3c:	48 c1 e0 05          	shl    $0x5,%rax
  6a2c40:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2c44:	8b 50 3c             	mov    0x3c(%rax),%edx
  6a2c47:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a2c4b:	8b 40 74             	mov    0x74(%rax),%eax
  6a2c4e:	39 c2                	cmp    %eax,%edx
  6a2c50:	0f 95 c0             	setne  %al
  6a2c53:	84 c0                	test   %al,%al
  6a2c55:	0f 84 c8 00 00 00    	je     6a2d23 <KMissleSet::~KMissleSet()@@Base+0xda31>
  6a2c5b:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2c60:	e9 f1 05 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2c65:	83 7d 8c fe          	cmpl   $0xfffffffe,-0x74(%rbp)
  6a2c69:	0f 85 b7 00 00 00    	jne    6a2d26 <KMissleSet::~KMissleSet()@@Base+0xda34>
  6a2c6f:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2c73:	7f 0a                	jg     6a2c7f <KMissleSet::~KMissleSet()@@Base+0xd98d>
  6a2c75:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2c7a:	e9 d7 05 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2c7f:	8b 45 88             	mov    -0x78(%rbp),%eax
  6a2c82:	89 c6                	mov    %eax,%esi
  6a2c84:	48 8b 05 75 b3 7e 01 	mov    0x17eb375(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2c8b:	48 89 c7             	mov    %rax,%rdi
  6a2c8e:	e8 15 4c f3 ff       	call   5d78a8 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa5fda>
  6a2c93:	89 45 88             	mov    %eax,-0x78(%rbp)
  6a2c96:	83 7d 88 00          	cmpl   $0x0,-0x78(%rbp)
  6a2c9a:	7f 0a                	jg     6a2ca6 <KMissleSet::~KMissleSet()@@Base+0xd9b4>
  6a2c9c:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2ca1:	e9 b0 05 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2ca6:	48 8b 05 53 b3 7e 01 	mov    0x17eb353(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2cad:	48 89 c7             	mov    %rax,%rdi
  6a2cb0:	e8 1d 4c f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2cb5:	48 89 c1             	mov    %rax,%rcx
  6a2cb8:	8b 45 94             	mov    -0x6c(%rbp),%eax
  6a2cbb:	48 63 d0             	movslq %eax,%rdx
  6a2cbe:	48 89 d0             	mov    %rdx,%rax
  6a2cc1:	48 c1 e0 03          	shl    $0x3,%rax
  6a2cc5:	48 01 d0             	add    %rdx,%rax
  6a2cc8:	48 c1 e0 05          	shl    $0x5,%rax
  6a2ccc:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2cd0:	8b 58 3c             	mov    0x3c(%rax),%ebx
  6a2cd3:	48 8b 05 26 b3 7e 01 	mov    0x17eb326(%rip),%rax        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6a2cda:	48 89 c7             	mov    %rax,%rdi
  6a2cdd:	e8 f0 4b f3 ff       	call   5d78d2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa6004>
  6a2ce2:	48 89 c1             	mov    %rax,%rcx
  6a2ce5:	8b 45 88             	mov    -0x78(%rbp),%eax
  6a2ce8:	48 63 d0             	movslq %eax,%rdx
  6a2ceb:	48 89 d0             	mov    %rdx,%rax
  6a2cee:	48 c1 e0 03          	shl    $0x3,%rax
  6a2cf2:	48 01 d0             	add    %rdx,%rax
  6a2cf5:	48 c1 e0 05          	shl    $0x5,%rax
  6a2cf9:	48 8d 04 01          	lea    (%rcx,%rax,1),%rax
  6a2cfd:	8b 40 3c             	mov    0x3c(%rax),%eax
  6a2d00:	39 c3                	cmp    %eax,%ebx
  6a2d02:	0f 95 c0             	setne  %al
  6a2d05:	84 c0                	test   %al,%al
  6a2d07:	74 20                	je     6a2d29 <KMissleSet::~KMissleSet()@@Base+0xda37>
  6a2d09:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2d0e:	e9 43 05 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2d13:	b8 00 00 00 00       	mov    $0x0,%eax
  6a2d18:	e9 39 05 00 00       	jmp    6a3256 <KMissleSet::~KMissleSet()@@Base+0xdf64>
  6a2d1d:	90                   	nop
  6a2d1e:	eb 0a                	jmp    6a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>
  6a2d20:	90                   	nop
  6a2d21:	eb 07                	jmp    6a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>
  6a2d23:	90                   	nop
  6a2d24:	eb 04                	jmp    6a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>
  6a2d26:	90                   	nop
  6a2d27:	eb 01                	jmp    6a2d2a <KMissleSet::~KMissleSet()@@Base+0xda38>
  6a2d29:	90                   	nop
  6a2d2a:	48 83 7d b8 00       	cmpq   $0x0,-0x48(%rbp)
  6a2d2f:	75 0e                	jne    6a2d3f <KMissleSet::~KMissleSet()@@Base+0xda4d>
  6a2d31:	48 8b 45 c0          	mov    -0x40(%rbp),%rax
  6a2d35:	48 89 c7             	mov    %rax,%rdi
  6a2d38:	e8 bf b9 f2 ff       	call   5ce6fc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9ce2e>
  6a2d3d:	eb 04                	jmp    6a2d43 <KMissleSet::~KMissleSet()@@Base+0xda51>
  6a2d3f:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  6a2d43:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  6a2d47:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  6a2d4c:	74 5c                	je     6a2daa <KMissleSet::~KMissleSet()@@Base+0xdab8>
  6a2d4e:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2d52:	8b 48 08             	mov    0x8(%rax),%ecx
  6a2d55:	48 8b 55 b0          	mov    -0x50(%rbp),%rdx
  6a2d59:	48 8b 5d c0          	mov    -0x40(%rbp),%rbx
  6a2d5d:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6a2d61:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  6a2d67:	48 89 de             	mov    %rbx,%rsi
  6a2d6a:	48 89 c7             	mov    %rax,%rdi
  6a2d6d:	e8 e4 d6 e3 ff       	call   4e0456 <KNpcTemplate::~KNpcTemplate()@@Base+0x7cac>
  6a2d72:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2d76:	8b 58 08             	mov    0x8(%rax),%ebx
  6a2d79:	48 8b 75 b0          	mov    -0x50(%rbp),%rsi
  6a2d7d:	48 8b 4d c0          	mov    -0x40(%rbp),%rcx
  6a2d81:	8b 55 90             	mov    -0x70(%rbp),%edx
  6a2d84:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6a2d88:	c7 44 24 08 ff ff ff 	movl   $0xffffffff,0x8(%rsp)
  6a2d8f:	ff 
  6a2d90:	c7 04 24 ff ff ff ff 	movl   $0xffffffff,(%rsp)
  6a2d97:	41 b9 00 00 00 00    	mov    $0x0,%r9d
  6a2d9d:	49 89 f0             	mov    %rsi,%r8
  6a2da0:	89 de                	mov    %ebx,%esi
  6a2da2:	48 89 c7             	mov    %rax,%rdi
  6a2da5:	e8 08 d6 e3 ff       	call   4e03b2 <KNpcTemplate::~KNpcTemplate()@@Base+0x7c08>
  6a2daa:	c7 45 d4 00 00 00 00 	movl   $0x0,-0x2c(%rbp)
  6a2db1:	48 8b 45 98          	mov    -0x68(%rbp),%rax
  6a2db5:	8b 40 18             	mov    0x18(%rax),%eax
  6a2db8:	83 f8 32             	cmp    $0x32,%eax
  6a2dbb:	0f 87 69 03 00 00    	ja     6a312a <KMissleSet::~KMissleSet()@@Base+0xde38>
  6a2dc1:	89 c0                	mov    %eax,%eax
  6a2dc3:	48 8d 14 85 00 00 00 	lea    0x0(,%rax,4),%rdx
  6a2dca:	00 
  6a2dcb:	48 8d 05 a6 12 d1 00 	lea    0xd112a6(%rip),%rax        # 13b4078 <KPlayer::ms_nDailyTaskGroup@@Base+0x50b78>
  6a2dd2:	8b 04 02             	mov    (%rdx,%rax,1),%eax
  6a2dd5:	48 63 d0             	movslq %eax,%rdx
  6a2dd8:	48 8d 05 99 12 d1 00 	lea    0xd11299(%rip),%rax        # 13b4078 <KPlayer::ms_nDailyTaskGroup@@Base+0x50b78>
  6a2ddf:	48 8d 04 02          	lea    (%rdx,%rax,1),%rax
  6a2de3:	ff e0                	jmp    *%rax
