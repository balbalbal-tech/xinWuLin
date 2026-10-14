
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bc85e:
  5bc85e:	55                   	push   %rbp
  5bc85f:	48 89 e5             	mov    %rsp,%rbp
  5bc862:	53                   	push   %rbx
  5bc863:	48 83 ec 28          	sub    $0x28,%rsp
  5bc867:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  5bc86b:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc86f:	8b 80 c4 18 00 00    	mov    0x18c4(%rax),%eax
  5bc875:	3d b4 00 00 00       	cmp    $0xb4,%eax
  5bc87a:	0f 8e 7f 02 00 00    	jle    5bcaff
  5bc880:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc884:	0f b7 80 cc 14 00 00 	movzwl 0x14cc(%rax),%eax
  5bc88b:	66 83 f8 32          	cmp    $0x32,%ax
  5bc88f:	7e 0e                	jle    5bc89f
  5bc891:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc895:	0f b7 80 cc 14 00 00 	movzwl 0x14cc(%rax),%eax
  5bc89c:	98                   	cwtl
  5bc89d:	eb 05                	jmp    5bc8a4
  5bc89f:	b8 00 00 00 00       	mov    $0x0,%eax
  5bc8a4:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  5bc8a7:	83 7d e4 64          	cmpl   $0x64,-0x1c(%rbp)
  5bc8ab:	7e 09                	jle    5bc8b6
  5bc8ad:	c7 45 e4 64 00 00 00 	movl   $0x64,-0x1c(%rbp)
  5bc8b4:	eb 0d                	jmp    5bc8c3
  5bc8b6:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  5bc8ba:	79 07                	jns    5bc8c3
  5bc8bc:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  5bc8c3:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc8c7:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc8cd:	be c6 00 00 00       	mov    $0xc6,%esi
  5bc8d2:	48 89 c7             	mov    %rax,%rdi
  5bc8d5:	e8 60 7f f1 ff       	call   4d483a
  5bc8da:	85 c0                	test   %eax,%eax
  5bc8dc:	0f 94 c0             	sete   %al
  5bc8df:	84 c0                	test   %al,%al
  5bc8e1:	0f 84 dc 00 00 00    	je     5bc9c3
  5bc8e7:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc8eb:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc8f1:	be 5e 00 00 00       	mov    $0x5e,%esi
  5bc8f6:	48 89 c7             	mov    %rax,%rdi
  5bc8f9:	e8 3c 7f f1 ff       	call   4d483a
  5bc8fe:	ba 64 00 00 00       	mov    $0x64,%edx
  5bc903:	2b 55 e4             	sub    -0x1c(%rbp),%edx
  5bc906:	89 c1                	mov    %eax,%ecx
  5bc908:	0f af ca             	imul   %edx,%ecx
  5bc90b:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5bc910:	89 c8                	mov    %ecx,%eax
  5bc912:	f7 ea                	imul   %edx
  5bc914:	c1 fa 05             	sar    $0x5,%edx
  5bc917:	89 c8                	mov    %ecx,%eax
  5bc919:	c1 f8 1f             	sar    $0x1f,%eax
  5bc91c:	89 d1                	mov    %edx,%ecx
  5bc91e:	29 c1                	sub    %eax,%ecx
  5bc920:	89 c8                	mov    %ecx,%eax
  5bc922:	89 45 e8             	mov    %eax,-0x18(%rbp)
  5bc925:	83 7d e8 00          	cmpl   $0x0,-0x18(%rbp)
  5bc929:	75 07                	jne    5bc932
  5bc92b:	c7 45 e8 01 00 00 00 	movl   $0x1,-0x18(%rbp)
  5bc932:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc936:	48 8d 98 c0 01 00 00 	lea    0x1c0(%rax),%rbx
  5bc93d:	8b 45 e8             	mov    -0x18(%rbp),%eax
  5bc940:	b9 01 00 00 00       	mov    $0x1,%ecx
  5bc945:	89 c2                	mov    %eax,%edx
  5bc947:	be 02 00 00 00       	mov    $0x2,%esi
  5bc94c:	48 89 df             	mov    %rbx,%rdi
  5bc94f:	e8 8c e2 04 00       	call   60abe0
  5bc954:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc958:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc95e:	be 02 00 00 00       	mov    $0x2,%esi
  5bc963:	48 89 c7             	mov    %rax,%rdi
  5bc966:	e8 cf 7e f1 ff       	call   4d483a
  5bc96b:	89 c3                	mov    %eax,%ebx
  5bc96d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc971:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc977:	be 01 00 00 00       	mov    $0x1,%esi
  5bc97c:	48 89 c7             	mov    %rax,%rdi
  5bc97f:	e8 b6 7e f1 ff       	call   4d483a
  5bc984:	39 c3                	cmp    %eax,%ebx
  5bc986:	0f 9f c0             	setg   %al
  5bc989:	84 c0                	test   %al,%al
  5bc98b:	74 36                	je     5bc9c3
  5bc98d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc991:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc997:	be 01 00 00 00       	mov    $0x1,%esi
  5bc99c:	48 89 c7             	mov    %rax,%rdi
  5bc99f:	e8 96 7e f1 ff       	call   4d483a
  5bc9a4:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  5bc9a8:	48 8d 9a c0 01 00 00 	lea    0x1c0(%rdx),%rbx
  5bc9af:	b9 00 00 00 00       	mov    $0x0,%ecx
  5bc9b4:	89 c2                	mov    %eax,%edx
  5bc9b6:	be 02 00 00 00       	mov    $0x2,%esi
  5bc9bb:	48 89 df             	mov    %rbx,%rdi
  5bc9be:	e8 1d e2 04 00       	call   60abe0
  5bc9c3:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc9c7:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc9cd:	be c7 00 00 00       	mov    $0xc7,%esi
  5bc9d2:	48 89 c7             	mov    %rax,%rdi
  5bc9d5:	e8 60 7e f1 ff       	call   4d483a
  5bc9da:	85 c0                	test   %eax,%eax
  5bc9dc:	0f 94 c0             	sete   %al
  5bc9df:	84 c0                	test   %al,%al
  5bc9e1:	0f 84 dc 00 00 00    	je     5bcac3
  5bc9e7:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bc9eb:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bc9f1:	be 5f 00 00 00       	mov    $0x5f,%esi
  5bc9f6:	48 89 c7             	mov    %rax,%rdi
  5bc9f9:	e8 3c 7e f1 ff       	call   4d483a
  5bc9fe:	ba 64 00 00 00       	mov    $0x64,%edx
  5bca03:	2b 55 e4             	sub    -0x1c(%rbp),%edx
  5bca06:	89 c1                	mov    %eax,%ecx
  5bca08:	0f af ca             	imul   %edx,%ecx
  5bca0b:	ba 1f 85 eb 51       	mov    $0x51eb851f,%edx
  5bca10:	89 c8                	mov    %ecx,%eax
  5bca12:	f7 ea                	imul   %edx
  5bca14:	c1 fa 05             	sar    $0x5,%edx
  5bca17:	89 c8                	mov    %ecx,%eax
  5bca19:	c1 f8 1f             	sar    $0x1f,%eax
  5bca1c:	89 d1                	mov    %edx,%ecx
  5bca1e:	29 c1                	sub    %eax,%ecx
  5bca20:	89 c8                	mov    %ecx,%eax
  5bca22:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5bca25:	83 7d ec 00          	cmpl   $0x0,-0x14(%rbp)
  5bca29:	75 07                	jne    5bca32
  5bca2b:	c7 45 ec 01 00 00 00 	movl   $0x1,-0x14(%rbp)
  5bca32:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bca36:	48 8d 98 c0 01 00 00 	lea    0x1c0(%rax),%rbx
  5bca3d:	8b 45 ec             	mov    -0x14(%rbp),%eax
  5bca40:	b9 01 00 00 00       	mov    $0x1,%ecx
  5bca45:	89 c2                	mov    %eax,%edx
  5bca47:	be 0f 00 00 00       	mov    $0xf,%esi
  5bca4c:	48 89 df             	mov    %rbx,%rdi
  5bca4f:	e8 8c e1 04 00       	call   60abe0
  5bca54:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bca58:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bca5e:	be 0f 00 00 00       	mov    $0xf,%esi
  5bca63:	48 89 c7             	mov    %rax,%rdi
  5bca66:	e8 cf 7d f1 ff       	call   4d483a
  5bca6b:	89 c3                	mov    %eax,%ebx
  5bca6d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bca71:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bca77:	be 0e 00 00 00       	mov    $0xe,%esi
  5bca7c:	48 89 c7             	mov    %rax,%rdi
  5bca7f:	e8 b6 7d f1 ff       	call   4d483a
  5bca84:	39 c3                	cmp    %eax,%ebx
  5bca86:	0f 9f c0             	setg   %al
  5bca89:	84 c0                	test   %al,%al
  5bca8b:	74 36                	je     5bcac3
  5bca8d:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bca91:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5bca97:	be 0e 00 00 00       	mov    $0xe,%esi
  5bca9c:	48 89 c7             	mov    %rax,%rdi
  5bca9f:	e8 96 7d f1 ff       	call   4d483a
  5bcaa4:	48 8b 55 d8          	mov    -0x28(%rbp),%rdx
  5bcaa8:	48 8d 9a c0 01 00 00 	lea    0x1c0(%rdx),%rbx
  5bcaaf:	b9 00 00 00 00       	mov    $0x0,%ecx
  5bcab4:	89 c2                	mov    %eax,%edx
  5bcab6:	be 0f 00 00 00       	mov    $0xf,%esi
  5bcabb:	48 89 df             	mov    %rbx,%rdi
  5bcabe:	e8 1d e1 04 00       	call   60abe0
  5bcac3:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bcac7:	ba 32 00 00 00       	mov    $0x32,%edx
  5bcacc:	be 01 00 00 00       	mov    $0x1,%esi
  5bcad1:	48 89 c7             	mov    %rax,%rdi
  5bcad4:	e8 b1 12 01 00       	call   5cdd8a
  5bcad9:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bcadd:	ba 32 00 00 00       	mov    $0x32,%edx
  5bcae2:	be 02 00 00 00       	mov    $0x2,%esi
  5bcae7:	48 89 c7             	mov    %rax,%rdi
  5bcaea:	e8 9b 12 01 00       	call   5cdd8a
  5bcaef:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bcaf3:	c7 80 c4 18 00 00 00 	movl   $0x0,0x18c4(%rax)
  5bcafa:	00 00 00 
  5bcafd:	eb 17                	jmp    5bcb16
  5bcaff:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bcb03:	8b 80 c4 18 00 00    	mov    0x18c4(%rax),%eax
  5bcb09:	8d 50 01             	lea    0x1(%rax),%edx
  5bcb0c:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5bcb10:	89 90 c4 18 00 00    	mov    %edx,0x18c4(%rax)
  5bcb16:	48 83 c4 28          	add    $0x28,%rsp
  5bcb1a:	5b                   	pop    %rbx
  5bcb1b:	c9                   	leave
  5bcb1c:	c3                   	ret
