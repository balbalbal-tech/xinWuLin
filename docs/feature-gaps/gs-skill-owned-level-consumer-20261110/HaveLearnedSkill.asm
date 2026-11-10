
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e589c2:
  e589c2:	55                   	push   %rbp
  e589c3:	48 89 e5             	mov    %rsp,%rbp
  e589c6:	48 83 ec 40          	sub    $0x40,%rsp
  e589ca:	48 89 7d c8          	mov    %rdi,-0x38(%rbp)
  e589ce:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e589d2:	48 89 c7             	mov    %rax,%rdi
  e589d5:	e8 90 c8 fd ff       	call   e3526a
  e589da:	89 45 dc             	mov    %eax,-0x24(%rbp)
  e589dd:	83 7d dc 00          	cmpl   $0x0,-0x24(%rbp)
  e589e1:	7f 16                	jg     e589f9
  e589e3:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e589e7:	48 89 c7             	mov    %rax,%rdi
  e589ea:	e8 c3 cf 12 00       	call   f859b2
  e589ef:	b8 01 00 00 00       	mov    $0x1,%eax
  e589f4:	e9 70 01 00 00       	jmp    e58b69
  e589f9:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e589fd:	48 89 c7             	mov    %rax,%rdi
  e58a00:	e8 f2 c2 12 00       	call   f84cf7
  e58a05:	83 e8 01             	sub    $0x1,%eax
  e58a08:	89 45 e0             	mov    %eax,-0x20(%rbp)
  e58a0b:	83 7d e0 01          	cmpl   $0x1,-0x20(%rbp)
  e58a0f:	74 16                	je     e58a27
  e58a11:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58a15:	48 89 c7             	mov    %rax,%rdi
  e58a18:	e8 95 cf 12 00       	call   f859b2
  e58a1d:	b8 01 00 00 00       	mov    $0x1,%eax
  e58a22:	e9 42 01 00 00       	jmp    e58b69
  e58a27:	c7 45 e4 00 00 00 00 	movl   $0x0,-0x1c(%rbp)
  e58a2e:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58a32:	be 01 00 00 00       	mov    $0x1,%esi
  e58a37:	48 89 c7             	mov    %rax,%rdi
  e58a3a:	e8 56 ca 12 00       	call   f85495
  e58a3f:	85 c0                	test   %eax,%eax
  e58a41:	0f 95 c0             	setne  %al
  e58a44:	84 c0                	test   %al,%al
  e58a46:	74 1a                	je     e58a62
  e58a48:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58a4c:	be 01 00 00 00       	mov    $0x1,%esi
  e58a51:	48 89 c7             	mov    %rax,%rdi
  e58a54:	e8 41 cc 12 00       	call   f8569a
  e58a59:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e58a5d:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e58a60:	eb 2e                	jmp    e58a90
  e58a62:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58a66:	be 01 00 00 00       	mov    $0x1,%esi
  e58a6b:	48 89 c7             	mov    %rax,%rdi
  e58a6e:	e8 87 cc 12 00       	call   f856fa
  e58a73:	48 89 45 f8          	mov    %rax,-0x8(%rbp)
  e58a77:	48 8b 45 f8          	mov    -0x8(%rbp),%rax
  e58a7b:	48 89 c6             	mov    %rax,%rsi
  e58a7e:	48 8b 05 9b 4e 03 01 	mov    0x1034e9b(%rip),%rax        # 1e8d920
  e58a85:	48 89 c7             	mov    %rax,%rdi
  e58a88:	e8 cf c7 b8 ff       	call   9e525c
  e58a8d:	89 45 e4             	mov    %eax,-0x1c(%rbp)
  e58a90:	83 7d e4 00          	cmpl   $0x0,-0x1c(%rbp)
  e58a94:	7e 09                	jle    e58a9f
  e58a96:	81 7d e4 ff ff 00 00 	cmpl   $0xffff,-0x1c(%rbp)
  e58a9d:	7e 16                	jle    e58ab5
  e58a9f:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58aa3:	48 89 c7             	mov    %rax,%rdi
  e58aa6:	e8 07 cf 12 00       	call   f859b2
  e58aab:	b8 01 00 00 00       	mov    $0x1,%eax
  e58ab0:	e9 b4 00 00 00       	jmp    e58b69
  e58ab5:	48 8b 05 0c 5a 03 01 	mov    0x1035a0c(%rip),%rax        # 1e8e4c8
  e58abc:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e58ac3:	8b 55 dc             	mov    -0x24(%rbp),%edx
  e58ac6:	89 d6                	mov    %edx,%esi
  e58ac8:	48 89 c7             	mov    %rax,%rdi
  e58acb:	e8 6c c4 67 ff       	call   4d4f3c
  e58ad0:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  e58ad4:	48 83 7d e8 00       	cmpq   $0x0,-0x18(%rbp)
  e58ad9:	75 13                	jne    e58aee
  e58adb:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58adf:	48 89 c7             	mov    %rax,%rdi
  e58ae2:	e8 cb ce 12 00       	call   f859b2
  e58ae7:	b8 01 00 00 00       	mov    $0x1,%eax
  e58aec:	eb 7b                	jmp    e58b69
  e58aee:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  e58af2:	8b 90 78 01 00 00    	mov    0x178(%rax),%edx
  e58af8:	48 8b 05 c9 59 03 01 	mov    0x10359c9(%rip),%rax        # 1e8e4c8
  e58aff:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  e58b06:	89 d6                	mov    %edx,%esi
  e58b08:	48 89 c7             	mov    %rax,%rdi
  e58b0b:	e8 1e 29 66 ff       	call   4bb42e
  e58b10:	48 89 45 f0          	mov    %rax,-0x10(%rbp)
  e58b14:	48 83 7d f0 00       	cmpq   $0x0,-0x10(%rbp)
  e58b19:	75 13                	jne    e58b2e
  e58b1b:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58b1f:	48 89 c7             	mov    %rax,%rdi
  e58b22:	e8 8b ce 12 00       	call   f859b2
  e58b27:	b8 01 00 00 00       	mov    $0x1,%eax
  e58b2c:	eb 3b                	jmp    e58b69
  e58b2e:	48 8b 45 f0          	mov    -0x10(%rbp),%rax
  e58b32:	48 8d 90 d8 14 00 00 	lea    0x14d8(%rax),%rdx
  e58b39:	8b 45 e4             	mov    -0x1c(%rbp),%eax
  e58b3c:	89 c6                	mov    %eax,%esi
  e58b3e:	48 89 d7             	mov    %rdx,%rdi
  e58b41:	e8 a8 4a 71 ff       	call   56d5ee
  e58b46:	85 c0                	test   %eax,%eax
  e58b48:	74 0a                	je     e58b54
  e58b4a:	f2 0f 10 05 f6 84 6f 	movsd  0x6f84f6(%rip),%xmm0        # 1551048
  e58b51:	00 
  e58b52:	eb 04                	jmp    e58b58
  e58b54:	66 0f 57 c0          	xorpd  %xmm0,%xmm0
  e58b58:	48 8b 45 c8          	mov    -0x38(%rbp),%rax
  e58b5c:	48 89 c7             	mov    %rax,%rdi
  e58b5f:	e8 a0 ce 12 00       	call   f85a04
  e58b64:	b8 01 00 00 00       	mov    $0x1,%eax
  e58b69:	c9                   	leave
  e58b6a:	c3                   	ret
