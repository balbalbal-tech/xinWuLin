
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e58b6b:
  e58b6b:	55                   	push   %rbp
  e58b6c:	48 89 e5             	mov    %rsp,%rbp
  e58b6f:	53                   	push   %rbx
  e58b70:	48 83 ec 48          	sub    $0x48,%rsp
  e58b74:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  e58b78:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58b7c:	48 89 c7             	mov    %rax,%rdi
  e58b7f:	e8 e6 c6 fd ff       	call   e3526a
  e58b84:	89 45 cc             	mov    %eax,-0x34(%rbp)
  e58b87:	83 7d cc 00          	cmpl   $0x0,-0x34(%rbp)
  e58b8b:	7f 16                	jg     e58ba3
  e58b8d:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58b91:	48 89 c7             	mov    %rax,%rdi
  e58b94:	e8 19 ce 12 00       	call   f859b2
  e58b99:	b8 01 00 00 00       	mov    $0x1,%eax
  e58b9e:	e9 95 01 00 00       	jmp    e58d38
  e58ba3:	48 8b 05 1e 59 03 01 	mov    0x103591e(%rip),%rax        # 1e8e4c8
  e58baa:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e58bb1:	8b 55 cc             	mov    -0x34(%rbp),%edx
  e58bb4:	89 d6                	mov    %edx,%esi
  e58bb6:	48 89 c7             	mov    %rax,%rdi
  e58bb9:	e8 7e c3 67 ff       	call   4d4f3c
  e58bbe:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  e58bc2:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  e58bc7:	75 16                	jne    e58bdf
  e58bc9:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58bcd:	48 89 c7             	mov    %rax,%rdi
  e58bd0:	e8 dd cd 12 00       	call   f859b2
  e58bd5:	b8 01 00 00 00       	mov    $0x1,%eax
  e58bda:	e9 59 01 00 00       	jmp    e58d38
  e58bdf:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e58be3:	8b 90 78 01 00 00    	mov    0x178(%rax),%edx
  e58be9:	48 8b 05 d8 58 03 01 	mov    0x10358d8(%rip),%rax        # 1e8e4c8
  e58bf0:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  e58bf7:	89 d6                	mov    %edx,%esi
  e58bf9:	48 89 c7             	mov    %rax,%rdi
  e58bfc:	e8 2d 28 66 ff       	call   4bb42e
  e58c01:	48 89 45 d8          	mov    %rax,-0x28(%rbp)
  e58c05:	48 83 7d d8 00       	cmpq   $0x0,-0x28(%rbp)
  e58c0a:	75 16                	jne    e58c22
  e58c0c:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c10:	48 89 c7             	mov    %rax,%rdi
  e58c13:	e8 9a cd 12 00       	call   f859b2
  e58c18:	b8 01 00 00 00       	mov    $0x1,%eax
  e58c1d:	e9 16 01 00 00       	jmp    e58d38
  e58c22:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c26:	48 89 c7             	mov    %rax,%rdi
  e58c29:	e8 c9 c0 12 00       	call   f84cf7
  e58c2e:	83 e8 01             	sub    $0x1,%eax
  e58c31:	89 45 e0             	mov    %eax,-0x20(%rbp)
  e58c34:	83 7d e0 01          	cmpl   $0x1,-0x20(%rbp)
  e58c38:	74 16                	je     e58c50
  e58c3a:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c3e:	48 89 c7             	mov    %rax,%rdi
  e58c41:	e8 6c cd 12 00       	call   f859b2
  e58c46:	b8 01 00 00 00       	mov    $0x1,%eax
  e58c4b:	e9 e8 00 00 00       	jmp    e58d38
  e58c50:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  e58c57:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c5b:	be 01 00 00 00       	mov    $0x1,%esi
  e58c60:	48 89 c7             	mov    %rax,%rdi
  e58c63:	e8 2d c8 12 00       	call   f85495
  e58c68:	85 c0                	test   %eax,%eax
  e58c6a:	0f 95 c0             	setne  %al
  e58c6d:	84 c0                	test   %al,%al
  e58c6f:	74 1a                	je     e58c8b
  e58c71:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c75:	be 01 00 00 00       	mov    $0x1,%esi
  e58c7a:	48 89 c7             	mov    %rax,%rdi
  e58c7d:	e8 18 ca 12 00       	call   f8569a
  e58c82:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e58c86:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e58c89:	eb 2e                	jmp    e58cb9
  e58c8b:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58c8f:	be 01 00 00 00       	mov    $0x1,%esi
  e58c94:	48 89 c7             	mov    %rax,%rdi
  e58c97:	e8 5e ca 12 00       	call   f856fa
  e58c9c:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  e58ca0:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  e58ca4:	48 89 c6             	mov    %rax,%rsi
  e58ca7:	48 8b 05 72 4c 03 01 	mov    0x1034c72(%rip),%rax        # 1e8d920
  e58cae:	48 89 c7             	mov    %rax,%rdi
  e58cb1:	e8 a6 c5 b8 ff       	call   9e525c
  e58cb6:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e58cb9:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  e58cbd:	48 8d 98 d8 14 00 00 	lea    0x14d8(%rax),%rbx
  e58cc4:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  e58cc7:	41 b8 00 00 00 00    	mov    $0x0,%r8d
  e58ccd:	b9 01 00 00 00       	mov    $0x1,%ecx
  e58cd2:	ba 01 00 00 00       	mov    $0x1,%edx
  e58cd7:	89 c6                	mov    %eax,%esi
  e58cd9:	48 89 df             	mov    %rbx,%rdi
  e58cdc:	e8 6b a1 85 ff       	call   6b2e4c
  e58ce1:	84 c0                	test   %al,%al
  e58ce3:	74 42                	je     e58d27
  e58ce5:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e58ce9:	8b 80 fc 02 00 00    	mov    0x2fc(%rax),%eax
  e58cef:	8b 55 e4             	mov    -0x1c(%rbp),%edx
  e58cf2:	b9 01 00 00 00       	mov    $0x1,%ecx
  e58cf7:	89 c6                	mov    %eax,%esi
  e58cf9:	48 8b 05 e8 3c 03 01 	mov    0x1033ce8(%rip),%rax        # 1e8c9e8
  e58d00:	48 8d b8 50 29 00 00 	lea    0x2950(%rax),%rdi
  e58d07:	e8 de 39 7f ff       	call   64c6ea
  e58d0c:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58d10:	f2 0f 10 05 30 83 6f 	movsd  0x6f8330(%rip),%xmm0        # 1551048
  e58d17:	00 
  e58d18:	48 89 c7             	mov    %rax,%rdi
  e58d1b:	e8 e4 cc 12 00       	call   f85a04
  e58d20:	b8 01 00 00 00       	mov    $0x1,%eax
  e58d25:	eb 11                	jmp    e58d38
  e58d27:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e58d2b:	48 89 c7             	mov    %rax,%rdi
  e58d2e:	e8 7f cc 12 00       	call   f859b2
  e58d33:	b8 01 00 00 00       	mov    $0x1,%eax
  e58d38:	48 83 c4 48          	add    $0x48,%rsp
  e58d3c:	5b                   	pop    %rbx
  e58d3d:	c9                   	leave
  e58d3e:	c3                   	ret
