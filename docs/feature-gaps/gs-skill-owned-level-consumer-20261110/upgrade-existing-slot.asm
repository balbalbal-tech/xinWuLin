
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006b395a:
  6b395a:	55                   	push   %rbp
  6b395b:	48 89 e5             	mov    %rsp,%rbp
  6b395e:	53                   	push   %rbx
  6b395f:	48 83 ec 68          	sub    $0x68,%rsp
  6b3963:	48 89 7d a8          	mov    %rdi,-0x58(%rbp)
  6b3967:	89 75 a4             	mov    %esi,-0x5c(%rbp)
  6b396a:	89 55 a0             	mov    %edx,-0x60(%rbp)
  6b396d:	89 c8                	mov    %ecx,%eax
  6b396f:	88 45 9c             	mov    %al,-0x64(%rbp)
  6b3972:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3976:	8b 10                	mov    (%rax),%edx
  6b3978:	48 8b 05 49 ab 7d 01 	mov    0x17dab49(%rip),%rax        # 1e8e4c8
  6b397f:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  6b3986:	89 d6                	mov    %edx,%esi
  6b3988:	48 89 c7             	mov    %rax,%rdi
  6b398b:	e8 9e 7a e0 ff       	call   4bb42e
  6b3990:	48 89 45 c8          	mov    %rax,-0x38(%rbp)
  6b3994:	48 83 7d c8 00       	cmpq   $0x0,-0x38(%rbp)
  6b3999:	75 0a                	jne    6b39a5
  6b399b:	b8 00 00 00 00       	mov    $0x0,%eax
  6b39a0:	e9 68 02 00 00       	jmp    6b3c0d
  6b39a5:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b39a9:	48 89 c7             	mov    %rax,%rdi
  6b39ac:	e8 e3 c1 f4 ff       	call   5ffb94
  6b39b1:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  6b39b5:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b39b9:	48 8d 90 48 02 00 00 	lea    0x248(%rax),%rdx
  6b39c0:	48 8d 45 a4          	lea    -0x5c(%rbp),%rax
  6b39c4:	48 89 c6             	mov    %rax,%rsi
  6b39c7:	48 89 d7             	mov    %rdx,%rdi
  6b39ca:	e8 a1 fd e3 ff       	call   4f3770
  6b39cf:	8b 00                	mov    (%rax),%eax
  6b39d1:	89 45 d8             	mov    %eax,-0x28(%rbp)
  6b39d4:	83 7d d8 00          	cmpl   $0x0,-0x28(%rbp)
  6b39d8:	7f 24                	jg     6b39fe
  6b39da:	8b 5d a4             	mov    -0x5c(%rbp),%ebx
  6b39dd:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6b39e0:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b39e4:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  6b39ea:	b9 01 00 00 00       	mov    $0x1,%ecx
  6b39ef:	89 de                	mov    %ebx,%esi
  6b39f1:	48 89 c7             	mov    %rax,%rdi
  6b39f4:	e8 53 f4 ff ff       	call   6b2e4c
  6b39f9:	e9 0f 02 00 00       	jmp    6b3c0d
  6b39fe:	8b 4d d8             	mov    -0x28(%rbp),%ecx
  6b3a01:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3a05:	ba 00 00 00 00       	mov    $0x0,%edx
  6b3a0a:	89 ce                	mov    %ecx,%esi
  6b3a0c:	48 89 c7             	mov    %rax,%rdi
  6b3a0f:	e8 0a 8c e7 ff       	call   52c61e
  6b3a14:	89 45 dc             	mov    %eax,-0x24(%rbp)
  6b3a17:	80 7d 9c 00          	cmpb   $0x0,-0x64(%rbp)
  6b3a1b:	74 06                	je     6b3a23
  6b3a1d:	8b 45 dc             	mov    -0x24(%rbp),%eax
  6b3a20:	01 45 a0             	add    %eax,-0x60(%rbp)
  6b3a23:	8b 45 a0             	mov    -0x60(%rbp),%eax
  6b3a26:	3b 45 dc             	cmp    -0x24(%rbp),%eax
  6b3a29:	75 0a                	jne    6b3a35
  6b3a2b:	b8 01 00 00 00       	mov    $0x1,%eax
  6b3a30:	e9 d8 01 00 00       	jmp    6b3c0d
  6b3a35:	83 7d a0 00          	cmpl   $0x0,-0x60(%rbp)
  6b3a39:	7f 16                	jg     6b3a51
  6b3a3b:	8b 55 a4             	mov    -0x5c(%rbp),%edx
  6b3a3e:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3a42:	89 d6                	mov    %edx,%esi
  6b3a44:	48 89 c7             	mov    %rax,%rdi
  6b3a47:	e8 12 fe ff ff       	call   6b385e
  6b3a4c:	e9 bc 01 00 00       	jmp    6b3c0d
  6b3a51:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  6b3a56:	74 20                	je     6b3a78
  6b3a58:	8b 45 a4             	mov    -0x5c(%rbp),%eax
  6b3a5b:	48 8b 55 d0          	mov    -0x30(%rbp),%rdx
  6b3a5f:	89 c6                	mov    %eax,%esi
  6b3a61:	48 8b 05 b8 9e 7d 01 	mov    0x17d9eb8(%rip),%rax        # 1e8d920
  6b3a68:	48 89 c7             	mov    %rax,%rdi
  6b3a6b:	e8 4c 05 01 00       	call   6c3fbc
  6b3a70:	3b 45 a0             	cmp    -0x60(%rbp),%eax
  6b3a73:	0f 9c c0             	setl   %al
  6b3a76:	eb 1f                	jmp    6b3a97
  6b3a78:	8b 45 a4             	mov    -0x5c(%rbp),%eax
  6b3a7b:	ba 00 00 00 00       	mov    $0x0,%edx
  6b3a80:	89 c6                	mov    %eax,%esi
  6b3a82:	48 8b 05 97 9e 7d 01 	mov    0x17d9e97(%rip),%rax        # 1e8d920
  6b3a89:	48 89 c7             	mov    %rax,%rdi
  6b3a8c:	e8 27 37 f2 ff       	call   5d71b8
  6b3a91:	3b 45 a0             	cmp    -0x60(%rbp),%eax
  6b3a94:	0f 9c c0             	setl   %al
  6b3a97:	84 c0                	test   %al,%al
  6b3a99:	74 2a                	je     6b3ac5
  6b3a9b:	8b 45 a4             	mov    -0x5c(%rbp),%eax
  6b3a9e:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6b3aa1:	89 d1                	mov    %edx,%ecx
  6b3aa3:	89 c2                	mov    %eax,%edx
  6b3aa5:	48 8d 35 54 c9 d0 00 	lea    0xd0c954(%rip),%rsi        # 13c0400
  6b3aac:	bf 03 00 00 00       	mov    $0x3,%edi
  6b3ab1:	b8 00 00 00 00       	mov    $0x0,%eax
  6b3ab6:	e8 e1 c7 8a 00       	call   f6029c
  6b3abb:	b8 00 00 00 00       	mov    $0x0,%eax
  6b3ac0:	e9 48 01 00 00       	jmp    6b3c0d
  6b3ac5:	8b 4d d8             	mov    -0x28(%rbp),%ecx
  6b3ac8:	8b 45 a0             	mov    -0x60(%rbp),%eax
  6b3acb:	89 c2                	mov    %eax,%edx
  6b3acd:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3ad1:	48 63 c9             	movslq %ecx,%rcx
  6b3ad4:	48 83 c1 06          	add    $0x6,%rcx
  6b3ad8:	88 54 c8 08          	mov    %dl,0x8(%rax,%rcx,8)
  6b3adc:	8b 55 a4             	mov    -0x5c(%rbp),%edx
  6b3adf:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3ae3:	89 d6                	mov    %edx,%esi
  6b3ae5:	48 89 c7             	mov    %rax,%rdi
  6b3ae8:	e8 01 1d 00 00       	call   6b57ee
  6b3aed:	8b 4d d8             	mov    -0x28(%rbp),%ecx
  6b3af0:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3af4:	ba 01 00 00 00       	mov    $0x1,%edx
  6b3af9:	89 ce                	mov    %ecx,%esi
  6b3afb:	48 89 c7             	mov    %rax,%rdi
  6b3afe:	e8 1b 8b e7 ff       	call   52c61e
  6b3b03:	89 45 a0             	mov    %eax,-0x60(%rbp)
  6b3b06:	8b 45 a4             	mov    -0x5c(%rbp),%eax
  6b3b09:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6b3b0c:	41 b8 ff ff ff ff    	mov    $0xffffffff,%r8d
  6b3b12:	b9 00 00 00 00       	mov    $0x0,%ecx
  6b3b17:	89 c6                	mov    %eax,%esi
  6b3b19:	48 8b 05 00 9e 7d 01 	mov    0x17d9e00(%rip),%rax        # 1e8d920
  6b3b20:	48 89 c7             	mov    %rax,%rdi
  6b3b23:	e8 18 c6 00 00       	call   6c0140
  6b3b28:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  6b3b2c:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  6b3b31:	74 70                	je     6b3ba3
  6b3b33:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6b3b37:	48 8b 00             	mov    (%rax),%rax
  6b3b3a:	48 83 c0 10          	add    $0x10,%rax
  6b3b3e:	48 8b 00             	mov    (%rax),%rax
  6b3b41:	48 8b 55 e0          	mov    -0x20(%rbp),%rdx
  6b3b45:	be 04 00 00 00       	mov    $0x4,%esi
  6b3b4a:	48 89 d7             	mov    %rdx,%rdi
  6b3b4d:	ff d0                	call   *%rax
  6b3b4f:	89 45 ec             	mov    %eax,-0x14(%rbp)
  6b3b52:	83 7d ec 03          	cmpl   $0x3,-0x14(%rbp)
  6b3b56:	75 4b                	jne    6b3ba3
  6b3b58:	8b 45 a4             	mov    -0x5c(%rbp),%eax
  6b3b5b:	48 8b 55 c8          	mov    -0x38(%rbp),%rdx
  6b3b5f:	48 81 c2 c0 01 00 00 	add    $0x1c0,%rdx
  6b3b66:	89 c6                	mov    %eax,%esi
  6b3b68:	48 89 d7             	mov    %rdx,%rdi
  6b3b6b:	e8 32 7c f5 ff       	call   60b7a2
  6b3b70:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  6b3b74:	48 89 c7             	mov    %rax,%rdi
  6b3b77:	e8 4e 63 e0 ff       	call   4b9eca
  6b3b7c:	89 c1                	mov    %eax,%ecx
  6b3b7e:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3b82:	8b 18                	mov    (%rax),%ebx
  6b3b84:	8b 55 a0             	mov    -0x60(%rbp),%edx
  6b3b87:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  6b3b8b:	41 b9 00 00 00 00    	mov    $0x0,%r9d
  6b3b91:	41 89 c8             	mov    %ecx,%r8d
  6b3b94:	b9 ff ff ff ff       	mov    $0xffffffff,%ecx
  6b3b99:	89 de                	mov    %ebx,%esi
  6b3b9b:	48 89 c7             	mov    %rax,%rdi
  6b3b9e:	e8 61 ec fe ff       	call   6a2804
  6b3ba3:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3ba7:	48 8d 90 a8 02 00 00 	lea    0x2a8(%rax),%rdx
  6b3bae:	48 8d 45 a4          	lea    -0x5c(%rbp),%rax
  6b3bb2:	48 89 c6             	mov    %rax,%rsi
  6b3bb5:	48 89 d7             	mov    %rdx,%rdi
  6b3bb8:	e8 53 7d 00 00       	call   6bb910
  6b3bbd:	48 89 45 b0          	mov    %rax,-0x50(%rbp)
  6b3bc1:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3bc5:	48 05 a8 02 00 00    	add    $0x2a8,%rax
  6b3bcb:	48 89 c7             	mov    %rax,%rdi
  6b3bce:	e8 4f 94 e7 ff       	call   52d022
  6b3bd3:	48 89 45 c0          	mov    %rax,-0x40(%rbp)
  6b3bd7:	48 8d 55 c0          	lea    -0x40(%rbp),%rdx
  6b3bdb:	48 8d 45 b0          	lea    -0x50(%rbp),%rax
  6b3bdf:	48 89 d6             	mov    %rdx,%rsi
  6b3be2:	48 89 c7             	mov    %rax,%rdi
  6b3be5:	e8 52 94 e7 ff       	call   52d03c
  6b3bea:	84 c0                	test   %al,%al
  6b3bec:	74 1a                	je     6b3c08
  6b3bee:	48 8b 45 a8          	mov    -0x58(%rbp),%rax
  6b3bf2:	48 8d 90 a8 02 00 00 	lea    0x2a8(%rax),%rdx
  6b3bf9:	48 8b 45 b0          	mov    -0x50(%rbp),%rax
  6b3bfd:	48 89 c6             	mov    %rax,%rsi
  6b3c00:	48 89 d7             	mov    %rdx,%rdi
  6b3c03:	e8 2e 7d 00 00       	call   6bb936
  6b3c08:	b8 01 00 00 00       	mov    $0x1,%eax
  6b3c0d:	48 83 c4 68          	add    $0x68,%rsp
  6b3c11:	5b                   	pop    %rbx
  6b3c12:	c9                   	leave
  6b3c13:	c3                   	ret
