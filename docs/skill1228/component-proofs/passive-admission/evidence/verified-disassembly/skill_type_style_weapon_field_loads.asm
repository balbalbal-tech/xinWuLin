
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a5ac0 <KMissleSet::~KMissleSet()@@Base+0x107ce>:
  6a5ac0:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5ac4:	48 8b 00             	mov    (%rax),%rax
  6a5ac7:	48 83 c0 48          	add    $0x48,%rax
  6a5acb:	48 8b 00             	mov    (%rax),%rax
  6a5ace:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5ad2:	48 83 c2 18          	add    $0x18,%rdx
  6a5ad6:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5ad9:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5add:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5ae3:	49 89 d0             	mov    %rdx,%r8
  6a5ae6:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5aeb:	48 8d 15 7e e6 d0 00 	lea    0xd0e67e(%rip),%rdx        # 13b4170 <KPlayer::ms_nDailyTaskGroup@@Base+0x50c70>
  6a5af2:	48 89 df             	mov    %rbx,%rdi
  6a5af5:	ff d0                	call   *%rax
  6a5af7:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a5afb:	8b 40 18             	mov    0x18(%rax),%eax
  6a5afe:	83 f8 ff             	cmp    $0xffffffff,%eax
  6a5b01:	75 0b                	jne    6a5b0e <KMissleSet::~KMissleSet()@@Base+0x1081c>
  6a5b03:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a5b07:	c7 40 18 00 00 00 00 	movl   $0x0,0x18(%rax)
  6a5b0e:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a5b12:	8b 48 18             	mov    0x18(%rax),%ecx
  6a5b15:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  6a5b1a:	89 c8                	mov    %ecx,%eax
  6a5b1c:	f7 ea                	imul   %edx
  6a5b1e:	c1 fa 05             	sar    $0x5,%edx
  6a5b21:	89 c8                	mov    %ecx,%eax
  6a5b23:	c1 f8 1f             	sar    $0x1f,%eax
  6a5b26:	29 c2                	sub    %eax,%edx
  6a5b28:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a5b2c:	89 50 1c             	mov    %edx,0x1c(%rax)
  6a5b2f:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  6a5b33:	8b 48 18             	mov    0x18(%rax),%ecx
  6a5b36:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  6a5b3b:	89 c8                	mov    %ecx,%eax
  6a5b3d:	f7 ea                	imul   %edx
  6a5b3f:	c1 fa 05             	sar    $0x5,%edx
  6a5b42:	89 c8                	mov    %ecx,%eax
  6a5b44:	c1 f8 1f             	sar    $0x1f,%eax
  6a5b47:	89 d3                	mov    %edx,%ebx
  6a5b49:	29 c3                	sub    %eax,%ebx
  6a5b4b:	89 d8                	mov    %ebx,%eax
  6a5b4d:	6b c0 64             	imul   $0x64,%eax,%eax
  6a5b50:	89 ca                	mov    %ecx,%edx
  6a5b52:	29 c2                	sub    %eax,%edx
  6a5b54:	89 d0                	mov    %edx,%eax
  6a5b56:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5b5a:	89 42 18             	mov    %eax,0x18(%rdx)
  6a5b5d:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5b61:	48 8b 00             	mov    (%rax),%rax
  6a5b64:	48 83 c0 48          	add    $0x48,%rax
  6a5b68:	48 8b 00             	mov    (%rax),%rax
  6a5b6b:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5b6f:	48 83 c2 20          	add    $0x20,%rdx
  6a5b73:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5b76:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5b7a:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5b80:	49 89 d0             	mov    %rdx,%r8
  6a5b83:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5b88:	48 8d 15 e6 e5 d0 00 	lea    0xd0e5e6(%rip),%rdx        # 13b4175 <KPlayer::ms_nDailyTaskGroup@@Base+0x50c75>
  6a5b8f:	48 89 df             	mov    %rbx,%rdi
  6a5b92:	ff d0                	call   *%rax
  6a5b94:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5b98:	48 8b 00             	mov    (%rax),%rax
  6a5b9b:	48 83 c0 48          	add    $0x48,%rax
  6a5b9f:	48 8b 00             	mov    (%rax),%rax
  6a5ba2:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5ba6:	48 83 c2 24          	add    $0x24,%rdx
  6a5baa:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5bad:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5bb1:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5bb7:	49 89 d0             	mov    %rdx,%r8
  6a5bba:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5bbf:	48 8d 15 b6 e5 d0 00 	lea    0xd0e5b6(%rip),%rdx        # 13b417c <KPlayer::ms_nDailyTaskGroup@@Base+0x50c7c>
  6a5bc6:	48 89 df             	mov    %rbx,%rdi
  6a5bc9:	ff d0                	call   *%rax
  6a5bcb:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5bcf:	48 8b 00             	mov    (%rax),%rax
  6a5bd2:	48 83 c0 48          	add    $0x48,%rax
  6a5bd6:	48 8b 00             	mov    (%rax),%rax
  6a5bd9:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5bdd:	48 83 c2 28          	add    $0x28,%rdx
  6a5be1:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5be4:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5be8:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5bee:	49 89 d0             	mov    %rdx,%r8
  6a5bf1:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5bf6:	48 8d 15 86 e5 d0 00 	lea    0xd0e586(%rip),%rdx        # 13b4183 <KPlayer::ms_nDailyTaskGroup@@Base+0x50c83>
  6a5bfd:	48 89 df             	mov    %rbx,%rdi
  6a5c00:	ff d0                	call   *%rax
  6a5c02:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5c06:	48 8b 00             	mov    (%rax),%rax
  6a5c09:	48 83 c0 48          	add    $0x48,%rax
  6a5c0d:	48 8b 00             	mov    (%rax),%rax
  6a5c10:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5c14:	48 83 c2 2c          	add    $0x2c,%rdx
  6a5c18:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5c1b:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5c1f:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5c25:	49 89 d0             	mov    %rdx,%r8
  6a5c28:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5c2d:	48 8d 15 5a e5 d0 00 	lea    0xd0e55a(%rip),%rdx        # 13b418e <KPlayer::ms_nDailyTaskGroup@@Base+0x50c8e>
  6a5c34:	48 89 df             	mov    %rbx,%rdi
  6a5c37:	ff d0                	call   *%rax
  6a5c39:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5c3d:	48 8b 00             	mov    (%rax),%rax
  6a5c40:	48 83 c0 48          	add    $0x48,%rax
  6a5c44:	48 8b 00             	mov    (%rax),%rax
  6a5c47:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5c4b:	48 83 c2 30          	add    $0x30,%rdx
  6a5c4f:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5c52:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5c56:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5c5c:	49 89 d0             	mov    %rdx,%r8
  6a5c5f:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5c64:	48 8d 15 2c e5 d0 00 	lea    0xd0e52c(%rip),%rdx        # 13b4197 <KPlayer::ms_nDailyTaskGroup@@Base+0x50c97>
  6a5c6b:	48 89 df             	mov    %rbx,%rdi
  6a5c6e:	ff d0                	call   *%rax
  6a5c70:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5c74:	48 8b 00             	mov    (%rax),%rax
  6a5c77:	48 83 c0 48          	add    $0x48,%rax
  6a5c7b:	48 8b 00             	mov    (%rax),%rax
  6a5c7e:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5c82:	48 83 c2 34          	add    $0x34,%rdx
  6a5c86:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5c89:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5c8d:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5c93:	49 89 d0             	mov    %rdx,%r8
  6a5c96:	b9 ff ff ff ff       	mov    $0xffffffff,%ecx
  6a5c9b:	48 8d 15 00 e5 d0 00 	lea    0xd0e500(%rip),%rdx        # 13b41a2 <KPlayer::ms_nDailyTaskGroup@@Base+0x50ca2>
  6a5ca2:	48 89 df             	mov    %rbx,%rdi
  6a5ca5:	ff d0                	call   *%rax
  6a5ca7:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6a5cab:	48 8b 00             	mov    (%rax),%rax
  6a5cae:	48 83 c0 48          	add    $0x48,%rax
  6a5cb2:	48 8b 00             	mov    (%rax),%rax
  6a5cb5:	48 8b 55 e8          	mov    -0x18(%rbp),%rdx
  6a5cb9:	48 83 c2 38          	add    $0x38,%rdx
  6a5cbd:	8b 75 dc             	mov    -0x24(%rbp),%esi
  6a5cc0:	48 8b 5d e0          	mov    -0x20(%rbp),%rbx
  6a5cc4:	41 b9 01 00 00 00    	mov    $0x1,%r9d
  6a5cca:	49 89 d0             	mov    %rdx,%r8
  6a5ccd:	b9 00 00 00 00       	mov    $0x0,%ecx
  6a5cd2:	48 8d 15 d5 e4 d0 00 	lea    0xd0e4d5(%rip),%rdx        # 13b41ae <KPlayer::ms_nDailyTaskGroup@@Base+0x50cae>
  6a5cd9:	48 89 df             	mov    %rbx,%rdi
  6a5cdc:	ff d0                	call   *%rax
