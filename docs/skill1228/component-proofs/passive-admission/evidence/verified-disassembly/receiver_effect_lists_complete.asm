
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005b5dfc <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8452e>:
  5b5dfc:	55                   	push   %rbp
  5b5dfd:	48 89 e5             	mov    %rsp,%rbp
  5b5e00:	53                   	push   %rbx
  5b5e01:	48 81 ec 98 00 00 00 	sub    $0x98,%rsp
  5b5e08:	48 89 7d a8          	mov    %rdi,-0x58(%rbp)
  5b5e0c:	89 75 a4             	mov    %esi,-0x5c(%rbp)
  5b5e0f:	89 55 a0             	mov    %edx,-0x60(%rbp)
  5b5e12:	89 4d 9c             	mov    %ecx,-0x64(%rbp)
  5b5e15:	44 89 45 98          	mov    %r8d,-0x68(%rbp)
  5b5e19:	44 89 c8             	mov    %r9d,%eax
  5b5e1c:	88 45 94             	mov    %al,-0x6c(%rbp)
  5b5e1f:	48 8b 05 a2 86 8d 01 	mov    0x18d86a2(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b5e26:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  5b5e2d:	8b 55 a4             	mov    -0x5c(%rbp),%edx
  5b5e30:	89 d6                	mov    %edx,%esi
  5b5e32:	48 89 c7             	mov    %rax,%rdi
  5b5e35:	e8 f4 55 f0 ff       	call   4bb42e <KSmartReleasePtr<ITabFile>::~KSmartReleasePtr()@@Base+0x91a>
  5b5e3a:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  5b5e3e:	8b 55 9c             	mov    -0x64(%rbp),%edx
  5b5e41:	8b 45 a0             	mov    -0x60(%rbp),%eax
  5b5e44:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  5b5e4a:	b9 00 00 00 00       	mov    $0x0,%ecx
  5b5e4f:	89 c6                	mov    %eax,%esi
  5b5e51:	48 8b 05 c8 7a 8d 01 	mov    0x18d7ac8(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b5e58:	48 89 c7             	mov    %rax,%rdi
  5b5e5b:	e8 e0 a2 10 00       	call   6c0140 <KSkillManager::~KSkillManager()@@Base+0x1e44>
  5b5e60:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  5b5e64:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  5b5e69:	74 07                	je     5b5e72 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x845a4>
  5b5e6b:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  5b5e70:	75 0a                	jne    5b5e7c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x845ae>
  5b5e72:	b8 00 00 00 00       	mov    $0x0,%eax
  5b5e77:	e9 f0 03 00 00       	jmp    5b626c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8499e>
  5b5e7c:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  5b5e80:	48 89 c7             	mov    %rax,%rdi
  5b5e83:	e8 54 40 f0 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5b5e88:	48 8b 55 a8          	mov    -0x58(%rbp),%rdx
  5b5e8c:	89 82 40 12 00 00    	mov    %eax,0x1240(%rdx)
  5b5e92:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5e96:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b5e9c:	be 5f 01 00 00       	mov    $0x15f,%esi
  5b5ea1:	48 89 c7             	mov    %rax,%rdi
  5b5ea4:	e8 91 e9 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b5ea9:	85 c0                	test   %eax,%eax
  5b5eab:	7e 10                	jle    5b5ebd <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x845ef>
  5b5ead:	81 7d a0 6e 01 00 00 	cmpl   $0x16e,-0x60(%rbp)
  5b5eb4:	74 07                	je     5b5ebd <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x845ef>
  5b5eb6:	b8 01 00 00 00       	mov    $0x1,%eax
  5b5ebb:	eb 05                	jmp    5b5ec2 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x845f4>
  5b5ebd:	b8 00 00 00 00       	mov    $0x0,%eax
  5b5ec2:	84 c0                	test   %al,%al
  5b5ec4:	0f 84 9f 00 00 00    	je     5b5f69 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8469b>
  5b5eca:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b5ece:	48 8b 00             	mov    (%rax),%rax
  5b5ed1:	48 83 c0 10          	add    $0x10,%rax
  5b5ed5:	48 8b 00             	mov    (%rax),%rax
  5b5ed8:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b5edc:	be 06 00 00 00       	mov    $0x6,%esi
  5b5ee1:	48 89 d7             	mov    %rdx,%rdi
  5b5ee4:	ff d0                	call   *%rax
  5b5ee6:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5b5ee9:	83 7d ec 09          	cmpl   $0x9,-0x14(%rbp)
  5b5eed:	74 18                	je     5b5f07 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84639>
  5b5eef:	83 7d ec 0b          	cmpl   $0xb,-0x14(%rbp)
  5b5ef3:	74 12                	je     5b5f07 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84639>
  5b5ef5:	83 7d ec 0d          	cmpl   $0xd,-0x14(%rbp)
  5b5ef9:	74 0c                	je     5b5f07 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84639>
  5b5efb:	83 7d ec 10          	cmpl   $0x10,-0x14(%rbp)
  5b5eff:	74 06                	je     5b5f07 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84639>
  5b5f01:	83 7d ec 12          	cmpl   $0x12,-0x14(%rbp)
  5b5f05:	75 62                	jne    5b5f69 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8469b>
  5b5f07:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5f0b:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b5f11:	b9 01 00 00 00       	mov    $0x1,%ecx
  5b5f16:	ba ff ff ff ff       	mov    $0xffffffff,%edx
  5b5f1b:	be 5f 01 00 00       	mov    $0x15f,%esi
  5b5f20:	48 89 c7             	mov    %rax,%rdi
  5b5f23:	e8 b8 4c 05 00       	call   60abe0 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0xb64c>
  5b5f28:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5f2c:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b5f32:	be 5f 01 00 00       	mov    $0x15f,%esi
  5b5f37:	48 89 c7             	mov    %rax,%rdi
  5b5f3a:	e8 fb e8 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b5f3f:	85 c0                	test   %eax,%eax
  5b5f41:	0f 9e c0             	setle  %al
  5b5f44:	84 c0                	test   %al,%al
  5b5f46:	74 17                	je     5b5f5f <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84691>
  5b5f48:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b5f4c:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b5f52:	be 57 01 00 00       	mov    $0x157,%esi
  5b5f57:	48 89 c7             	mov    %rax,%rdi
  5b5f5a:	e8 35 88 05 00       	call   60e794 <BinSTree<KItemDropRateNode>::~BinSTree()@@Base+0xf200>
  5b5f5f:	b8 00 00 00 00       	mov    $0x0,%eax
  5b5f64:	e9 03 03 00 00       	jmp    5b626c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x8499e>
  5b5f69:	c6 45 c7 00          	movb   $0x0,-0x39(%rbp)
  5b5f6d:	c7 45 c0 00 00 00 00 	movl   $0x0,-0x40(%rbp)
  5b5f74:	c7 45 bc 00 00 00 00 	movl   $0x0,-0x44(%rbp)
  5b5f7b:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b5f7f:	48 8b 00             	mov    (%rax),%rax
  5b5f82:	48 83 c0 10          	add    $0x10,%rax
  5b5f86:	48 8b 00             	mov    (%rax),%rax
  5b5f89:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b5f8d:	be 06 00 00 00       	mov    $0x6,%esi
  5b5f92:	48 89 d7             	mov    %rdx,%rdi
  5b5f95:	ff d0                	call   *%rax
  5b5f97:	89 45 d8             	mov    %eax,-0x28(%rbp)
  5b5f9a:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b5f9e:	48 8b 00             	mov    (%rax),%rax
  5b5fa1:	48 83 c0 10          	add    $0x10,%rax
  5b5fa5:	48 8b 00             	mov    (%rax),%rax
  5b5fa8:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b5fac:	be 08 00 00 00       	mov    $0x8,%esi
  5b5fb1:	48 89 d7             	mov    %rdx,%rdi
  5b5fb4:	ff d0                	call   *%rax
  5b5fb6:	89 45 dc             	mov    %eax,-0x24(%rbp)
  5b5fb9:	48 8d 4d bc          	lea    -0x44(%rbp),%rcx
  5b5fbd:	48 8d 55 c0          	lea    -0x40(%rbp),%rdx
  5b5fc1:	8b 5d dc             	mov    -0x24(%rbp),%ebx
  5b5fc4:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  5b5fc8:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  5b5fce:	89 de                	mov    %ebx,%esi
  5b5fd0:	48 89 c7             	mov    %rax,%rdi
  5b5fd3:	e8 52 d7 00 00       	call   5c372a <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x91e5c>
  5b5fd8:	83 7d d8 12          	cmpl   $0x12,-0x28(%rbp)
  5b5fdc:	77 47                	ja     5b6025 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84757>
  5b5fde:	8b 45 d8             	mov    -0x28(%rbp),%eax
  5b5fe1:	48 98                	cltq
  5b5fe3:	ba 01 00 00 00       	mov    $0x1,%edx
  5b5fe8:	48 89 d3             	mov    %rdx,%rbx
  5b5feb:	89 c1                	mov    %eax,%ecx
  5b5fed:	48 d3 e3             	shl    %cl,%rbx
  5b5ff0:	48 89 d8             	mov    %rbx,%rax
  5b5ff3:	25 ff 0a 05 00       	and    $0x50aff,%eax
  5b5ff8:	48 85 c0             	test   %rax,%rax
  5b5ffb:	74 28                	je     5b6025 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84757>
  5b5ffd:	48 8b 05 c4 84 8d 01 	mov    0x18d84c4(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6004:	8b 50 1c             	mov    0x1c(%rax),%edx
  5b6007:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b600b:	89 90 dc 18 00 00    	mov    %edx,0x18dc(%rax)
  5b6011:	48 8b 05 b0 84 8d 01 	mov    0x18d84b0(%rip),%rax        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6018:	8b 50 1c             	mov    0x1c(%rax),%edx
  5b601b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  5b601f:	89 90 dc 18 00 00    	mov    %edx,0x18dc(%rax)
  5b6025:	8b 55 9c             	mov    -0x64(%rbp),%edx
  5b6028:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b602c:	be 00 00 00 00       	mov    $0x0,%esi
  5b6031:	48 89 c7             	mov    %rax,%rdi
  5b6034:	e8 13 0f 02 00       	call   5d6f4c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa567e>
  5b6039:	89 45 e0             	mov    %eax,-0x20(%rbp)
  5b603c:	83 7d e0 00          	cmpl   $0x0,-0x20(%rbp)
  5b6040:	7e 46                	jle    5b6088 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x847ba>
  5b6042:	0f b6 75 94          	movzbl -0x6c(%rbp),%esi
  5b6046:	44 8b 4d bc          	mov    -0x44(%rbp),%r9d
  5b604a:	44 8b 45 c0          	mov    -0x40(%rbp),%r8d
  5b604e:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  5b6052:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b6056:	8b 5d e0             	mov    -0x20(%rbp),%ebx
  5b6059:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b605d:	8b 7d 10             	mov    0x10(%rbp),%edi
  5b6060:	89 7c 24 20          	mov    %edi,0x20(%rsp)
  5b6064:	48 8d 7d c7          	lea    -0x39(%rbp),%rdi
  5b6068:	48 89 7c 24 18       	mov    %rdi,0x18(%rsp)
  5b606d:	89 74 24 10          	mov    %esi,0x10(%rsp)
  5b6071:	8b 75 98             	mov    -0x68(%rbp),%esi
  5b6074:	89 74 24 08          	mov    %esi,0x8(%rsp)
  5b6078:	8b 75 9c             	mov    -0x64(%rbp),%esi
  5b607b:	89 34 24             	mov    %esi,(%rsp)
  5b607e:	89 de                	mov    %ebx,%esi
  5b6080:	48 89 c7             	mov    %rax,%rdi
  5b6083:	e8 ca fc 00 00       	call   5c5d52 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x94484>
  5b6088:	8b 55 9c             	mov    -0x64(%rbp),%edx
  5b608b:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b608f:	be 01 00 00 00       	mov    $0x1,%esi
  5b6094:	48 89 c7             	mov    %rax,%rdi
  5b6097:	e8 b0 0e 02 00       	call   5d6f4c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa567e>
  5b609c:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  5b609f:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b60a3:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b60a9:	83 f8 04             	cmp    $0x4,%eax
  5b60ac:	74 58                	je     5b6106 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84838>
  5b60ae:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b60b2:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b60b8:	83 f8 0e             	cmp    $0xe,%eax
  5b60bb:	74 49                	je     5b6106 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84838>
  5b60bd:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  5b60c1:	7e 43                	jle    5b6106 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84838>
  5b60c3:	44 8b 45 bc          	mov    -0x44(%rbp),%r8d
  5b60c7:	8b 7d c0             	mov    -0x40(%rbp),%edi
  5b60ca:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  5b60ce:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b60d2:	8b 5d e4             	mov    -0x1c(%rbp),%ebx
  5b60d5:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b60d9:	8b 75 10             	mov    0x10(%rbp),%esi
  5b60dc:	89 74 24 18          	mov    %esi,0x18(%rsp)
  5b60e0:	48 8d 75 c7          	lea    -0x39(%rbp),%rsi
  5b60e4:	48 89 74 24 10       	mov    %rsi,0x10(%rsp)
  5b60e9:	8b 75 98             	mov    -0x68(%rbp),%esi
  5b60ec:	89 74 24 08          	mov    %esi,0x8(%rsp)
  5b60f0:	8b 75 9c             	mov    -0x64(%rbp),%esi
  5b60f3:	89 34 24             	mov    %esi,(%rsp)
  5b60f6:	45 89 c1             	mov    %r8d,%r9d
  5b60f9:	41 89 f8             	mov    %edi,%r8d
  5b60fc:	89 de                	mov    %ebx,%esi
  5b60fe:	48 89 c7             	mov    %rax,%rdi
  5b6101:	e8 fe e7 00 00       	call   5c4904 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x93036>
  5b6106:	8b 55 9c             	mov    -0x64(%rbp),%edx
  5b6109:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  5b610d:	be 02 00 00 00       	mov    $0x2,%esi
  5b6112:	48 89 c7             	mov    %rax,%rdi
  5b6115:	e8 32 0e 02 00       	call   5d6f4c <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0xa567e>
  5b611a:	89 45 e8             	mov    %eax,-0x18(%rbp)
  5b611d:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b6121:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b6127:	83 f8 04             	cmp    $0x4,%eax
  5b612a:	74 58                	je     5b6184 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x848b6>
  5b612c:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b6130:	8b 80 5c 01 00 00    	mov    0x15c(%rax),%eax
  5b6136:	83 f8 0e             	cmp    $0xe,%eax
  5b6139:	74 49                	je     5b6184 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x848b6>
  5b613b:	83 7d e8 00          	cmpl   $0x0,-0x18(%rbp)
  5b613f:	7e 43                	jle    5b6184 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x848b6>
  5b6141:	44 8b 45 bc          	mov    -0x44(%rbp),%r8d
  5b6145:	8b 7d c0             	mov    -0x40(%rbp),%edi
  5b6148:	48 8b 4d c8          	mov    -0x38(%rbp),%rcx
  5b614c:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  5b6150:	8b 5d e8             	mov    -0x18(%rbp),%ebx
  5b6153:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b6157:	8b 75 10             	mov    0x10(%rbp),%esi
  5b615a:	89 74 24 18          	mov    %esi,0x18(%rsp)
  5b615e:	48 8d 75 c7          	lea    -0x39(%rbp),%rsi
  5b6162:	48 89 74 24 10       	mov    %rsi,0x10(%rsp)
  5b6167:	8b 75 98             	mov    -0x68(%rbp),%esi
  5b616a:	89 74 24 08          	mov    %esi,0x8(%rsp)
  5b616e:	8b 75 9c             	mov    -0x64(%rbp),%esi
  5b6171:	89 34 24             	mov    %esi,(%rsp)
  5b6174:	45 89 c1             	mov    %r8d,%r9d
  5b6177:	41 89 f8             	mov    %edi,%r8d
  5b617a:	89 de                	mov    %ebx,%esi
  5b617c:	48 89 c7             	mov    %rax,%rdi
  5b617f:	e8 84 de 00 00       	call   5c4008 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x9273a>
  5b6184:	8b 5d 9c             	mov    -0x64(%rbp),%ebx
  5b6187:	8b 4d a0             	mov    -0x60(%rbp),%ecx
  5b618a:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  5b618e:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b6192:	41 89 d8             	mov    %ebx,%r8d
  5b6195:	48 89 c6             	mov    %rax,%rsi
  5b6198:	48 8b 05 81 77 8d 01 	mov    0x18d7781(%rip),%rax        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b619f:	48 89 c7             	mov    %rax,%rdi
  5b61a2:	e8 3f c9 10 00       	call   6c2ae6 <KSkillManager::~KSkillManager()@@Base+0x47ea>
  5b61a7:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b61ab:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b61b1:	be 02 00 00 00       	mov    $0x2,%esi
  5b61b6:	48 89 c7             	mov    %rax,%rdi
  5b61b9:	e8 7c e6 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b61be:	85 c0                	test   %eax,%eax
  5b61c0:	0f 9e c0             	setle  %al
  5b61c3:	84 c0                	test   %al,%al
  5b61c5:	74 40                	je     5b6207 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84939>
  5b61c7:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  5b61cb:	48 89 c7             	mov    %rax,%rdi
  5b61ce:	e8 1b 3d f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b61d3:	85 c0                	test   %eax,%eax
  5b61d5:	74 07                	je     5b61de <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84910>
  5b61d7:	b8 05 00 00 00       	mov    $0x5,%eax
  5b61dc:	eb 05                	jmp    5b61e3 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84915>
  5b61de:	b8 04 00 00 00       	mov    $0x4,%eax
  5b61e3:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  5b61e7:	48 8d 9a 30 0c 00 00 	lea    0xc30(%rdx),%rbx
  5b61ee:	48 8b 55 a8          	mov    -0x58(%rbp),%rdx
  5b61f2:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  5b61f8:	b9 00 00 00 00       	mov    $0x0,%ecx
  5b61fd:	89 c6                	mov    %eax,%esi
  5b61ff:	48 89 df             	mov    %rbx,%rdi
  5b6202:	e8 5d 1c 56 00       	call   b17e64 <KEventObserveable::~KEventObserveable()@@Base+0x7fd0>
  5b6207:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  5b620b:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5b6211:	be 02 00 00 00       	mov    $0x2,%esi
  5b6216:	48 89 c7             	mov    %rax,%rdi
  5b6219:	e8 1c e6 f1 ff       	call   4d483a <tagGLOBAL_FUNCTIONS::~tagGLOBAL_FUNCTIONS()@@Base+0x157c0>
  5b621e:	85 c0                	test   %eax,%eax
  5b6220:	0f 9e c0             	setle  %al
  5b6223:	84 c0                	test   %al,%al
  5b6225:	74 40                	je     5b6267 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84999>
  5b6227:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  5b622b:	48 89 c7             	mov    %rax,%rdi
  5b622e:	e8 bb 3c f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b6233:	85 c0                	test   %eax,%eax
  5b6235:	74 07                	je     5b623e <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84970>
  5b6237:	b8 05 00 00 00       	mov    $0x5,%eax
  5b623c:	eb 05                	jmp    5b6243 <KPlayerSyncCheck::CheckBoardCastElem(KNpc*)@@Base+0x84975>
  5b623e:	b8 04 00 00 00       	mov    $0x4,%eax
  5b6243:	48 8b 55 a8          	mov    -0x58(%rbp),%rdx
  5b6247:	48 8d 9a 30 0c 00 00 	lea    0xc30(%rdx),%rbx
  5b624e:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  5b6252:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  5b6258:	b9 00 00 00 00       	mov    $0x0,%ecx
  5b625d:	89 c6                	mov    %eax,%esi
  5b625f:	48 89 df             	mov    %rbx,%rdi
  5b6262:	e8 fd 1b 56 00       	call   b17e64 <KEventObserveable::~KEventObserveable()@@Base+0x7fd0>
  5b6267:	b8 01 00 00 00       	mov    $0x1,%eax
  5b626c:	48 81 c4 98 00 00 00 	add    $0x98,%rsp
  5b6273:	5b                   	pop    %rbx
  5b6274:	c9                   	leave
  5b6275:	c3                   	ret
