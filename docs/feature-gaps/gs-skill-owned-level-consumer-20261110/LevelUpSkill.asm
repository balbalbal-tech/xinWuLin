
missile-region-audit-20261108/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e63883:
  e63883:	55                   	push   %rbp
  e63884:	48 89 e5             	mov    %rsp,%rbp
  e63887:	53                   	push   %rbx
  e63888:	48 83 ec 48          	sub    $0x48,%rsp
  e6388c:	48 89 7d b8          	mov    %rdi,-0x48(%rbp)
  e63890:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63894:	48 89 c7             	mov    %rax,%rdi
  e63897:	e8 ce 19 fd ff       	call   e3526a
  e6389c:	89 45 cc             	mov    %eax,-0x34(%rbp)
  e6389f:	83 7d cc 00          	cmpl   $0x0,-0x34(%rbp)
  e638a3:	7f 16                	jg     e638bb
  e638a5:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e638a9:	48 89 c7             	mov    %rax,%rdi
  e638ac:	e8 01 21 12 00       	call   f859b2
  e638b1:	b8 01 00 00 00       	mov    $0x1,%eax
  e638b6:	e9 2c 02 00 00       	jmp    e63ae7
  e638bb:	48 8b 05 06 ac 02 01 	mov    0x102ac06(%rip),%rax        # 1e8e4c8
  e638c2:	48 8b 80 e0 a9 12 00 	mov    0x12a9e0(%rax),%rax
  e638c9:	8b 55 cc             	mov    -0x34(%rbp),%edx
  e638cc:	89 d6                	mov    %edx,%esi
  e638ce:	48 89 c7             	mov    %rax,%rdi
  e638d1:	e8 66 16 67 ff       	call   4d4f3c
  e638d6:	48 89 45 d0          	mov    %rax,-0x30(%rbp)
  e638da:	48 83 7d d0 00       	cmpq   $0x0,-0x30(%rbp)
  e638df:	75 16                	jne    e638f7
  e638e1:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e638e5:	48 89 c7             	mov    %rax,%rdi
  e638e8:	e8 c5 20 12 00       	call   f859b2
  e638ed:	b8 01 00 00 00       	mov    $0x1,%eax
  e638f2:	e9 f0 01 00 00       	jmp    e63ae7
  e638f7:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e638fb:	48 89 c7             	mov    %rax,%rdi
  e638fe:	e8 f4 13 12 00       	call   f84cf7
  e63903:	83 e8 01             	sub    $0x1,%eax
  e63906:	89 45 d8             	mov    %eax,-0x28(%rbp)
  e63909:	83 7d d8 01          	cmpl   $0x1,-0x28(%rbp)
  e6390d:	74 16                	je     e63925
  e6390f:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63913:	48 89 c7             	mov    %rax,%rdi
  e63916:	e8 97 20 12 00       	call   f859b2
  e6391b:	b8 01 00 00 00       	mov    $0x1,%eax
  e63920:	e9 c2 01 00 00       	jmp    e63ae7
  e63925:	c7 45 dc 00 00 00 00 	movl   $0x0,-0x24(%rbp)
  e6392c:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63930:	be 01 00 00 00       	mov    $0x1,%esi
  e63935:	48 89 c7             	mov    %rax,%rdi
  e63938:	e8 58 1b 12 00       	call   f85495
  e6393d:	85 c0                	test   %eax,%eax
  e6393f:	0f 95 c0             	setne  %al
  e63942:	84 c0                	test   %al,%al
  e63944:	74 1a                	je     e63960
  e63946:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e6394a:	be 01 00 00 00       	mov    $0x1,%esi
  e6394f:	48 89 c7             	mov    %rax,%rdi
  e63952:	e8 43 1d 12 00       	call   f8569a
  e63957:	f2 0f 2c c0          	cvttsd2si %xmm0,%eax
  e6395b:	89 45 dc             	mov    %eax,-0x24(%rbp)
  e6395e:	eb 2e                	jmp    e6398e
  e63960:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63964:	be 01 00 00 00       	mov    $0x1,%esi
  e63969:	48 89 c7             	mov    %rax,%rdi
  e6396c:	e8 89 1d 12 00       	call   f856fa
  e63971:	48 89 45 e8          	mov    %rax,-0x18(%rbp)
  e63975:	48 8b 45 e8          	mov    -0x18(%rbp),%rax
  e63979:	48 89 c6             	mov    %rax,%rsi
  e6397c:	48 8b 05 9d 9f 02 01 	mov    0x1029f9d(%rip),%rax        # 1e8d920
  e63983:	48 89 c7             	mov    %rax,%rdi
  e63986:	e8 d1 18 b8 ff       	call   9e525c
  e6398b:	89 45 dc             	mov    %eax,-0x24(%rbp)
  e6398e:	83 7d dc 00          	cmpl   $0x0,-0x24(%rbp)
  e63992:	7e 09                	jle    e6399d
  e63994:	81 7d dc ff ff 00 00 	cmpl   $0xffff,-0x24(%rbp)
  e6399b:	7e 16                	jle    e639b3
  e6399d:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e639a1:	48 89 c7             	mov    %rax,%rdi
  e639a4:	e8 09 20 12 00       	call   f859b2
  e639a9:	b8 01 00 00 00       	mov    $0x1,%eax
  e639ae:	e9 34 01 00 00       	jmp    e63ae7
  e639b3:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e639b7:	8b 90 78 01 00 00    	mov    0x178(%rax),%edx
  e639bd:	48 8b 05 04 ab 02 01 	mov    0x102ab04(%rip),%rax        # 1e8e4c8
  e639c4:	48 8b 80 e8 a9 12 00 	mov    0x12a9e8(%rax),%rax
  e639cb:	89 d6                	mov    %edx,%esi
  e639cd:	48 89 c7             	mov    %rax,%rdi
  e639d0:	e8 59 7a 65 ff       	call   4bb42e
  e639d5:	48 89 45 e0          	mov    %rax,-0x20(%rbp)
  e639d9:	48 83 7d e0 00       	cmpq   $0x0,-0x20(%rbp)
  e639de:	75 16                	jne    e639f6
  e639e0:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e639e4:	48 89 c7             	mov    %rax,%rdi
  e639e7:	e8 c6 1f 12 00       	call   f859b2
  e639ec:	b8 01 00 00 00       	mov    $0x1,%eax
  e639f1:	e9 f1 00 00 00       	jmp    e63ae7
  e639f6:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  e639fa:	48 8d 90 d8 14 00 00 	lea    0x14d8(%rax),%rdx
  e63a01:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e63a04:	89 c6                	mov    %eax,%esi
  e63a06:	48 89 d7             	mov    %rdx,%rdi
  e63a09:	e8 e0 9b 70 ff       	call   56d5ee
  e63a0e:	85 c0                	test   %eax,%eax
  e63a10:	0f 94 c0             	sete   %al
  e63a13:	84 c0                	test   %al,%al
  e63a15:	74 16                	je     e63a2d
  e63a17:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63a1b:	48 89 c7             	mov    %rax,%rdi
  e63a1e:	e8 8f 1f 12 00       	call   f859b2
  e63a23:	b8 01 00 00 00       	mov    $0x1,%eax
  e63a28:	e9 ba 00 00 00       	jmp    e63ae7
  e63a2d:	48 8b 05 b4 72 02 01 	mov    0x10272b4(%rip),%rax        # 1e8ace8
  e63a34:	c7 00 01 00 00 00    	movl   $0x1,(%rax)
  e63a3a:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  e63a3e:	48 8d 98 d8 14 00 00 	lea    0x14d8(%rax),%rbx
  e63a45:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e63a48:	b9 01 00 00 00       	mov    $0x1,%ecx
  e63a4d:	ba 01 00 00 00       	mov    $0x1,%edx
  e63a52:	89 c6                	mov    %eax,%esi
  e63a54:	48 89 df             	mov    %rbx,%rdi
  e63a57:	e8 fe fe 84 ff       	call   6b395a
  e63a5c:	84 c0                	test   %al,%al
  e63a5e:	74 69                	je     e63ac9
  e63a60:	48 8b 45 e0          	mov    -0x20(%rbp),%rax
  e63a64:	48 8d 88 d8 14 00 00 	lea    0x14d8(%rax),%rcx
  e63a6b:	8b 45 dc             	mov    -0x24(%rbp),%eax
  e63a6e:	ba 00 00 00 00       	mov    $0x0,%edx
  e63a73:	89 c6                	mov    %eax,%esi
  e63a75:	48 89 cf             	mov    %rcx,%rdi
  e63a78:	e8 69 ea 68 ff       	call   4f24e6
  e63a7d:	89 c1                	mov    %eax,%ecx
  e63a7f:	48 8b 45 d0          	mov    -0x30(%rbp),%rax
  e63a83:	8b 80 fc 02 00 00    	mov    0x2fc(%rax),%eax
  e63a89:	8b 55 dc             	mov    -0x24(%rbp),%edx
  e63a8c:	89 c6                	mov    %eax,%esi
  e63a8e:	48 8b 05 53 8f 02 01 	mov    0x1028f53(%rip),%rax        # 1e8c9e8
  e63a95:	48 8d b8 50 29 00 00 	lea    0x2950(%rax),%rdi
  e63a9c:	e8 49 8c 7e ff       	call   64c6ea
  e63aa1:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63aa5:	f2 0f 10 05 9b d5 6e 	movsd  0x6ed59b(%rip),%xmm0        # 1551048
  e63aac:	00 
  e63aad:	48 89 c7             	mov    %rax,%rdi
  e63ab0:	e8 4f 1f 12 00       	call   f85a04
  e63ab5:	48 8b 05 2c 72 02 01 	mov    0x102722c(%rip),%rax        # 1e8ace8
  e63abc:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  e63ac2:	b8 01 00 00 00       	mov    $0x1,%eax
  e63ac7:	eb 1e                	jmp    e63ae7
  e63ac9:	48 8b 45 b8          	mov    -0x48(%rbp),%rax
  e63acd:	48 89 c7             	mov    %rax,%rdi
  e63ad0:	e8 dd 1e 12 00       	call   f859b2
  e63ad5:	48 8b 05 0c 72 02 01 	mov    0x102720c(%rip),%rax        # 1e8ace8
  e63adc:	c7 00 00 00 00 00    	movl   $0x0,(%rax)
  e63ae2:	b8 01 00 00 00       	mov    $0x1,%eax
  e63ae7:	48 83 c4 48          	add    $0x48,%rsp
  e63aeb:	5b                   	pop    %rbx
  e63aec:	c9                   	leave
  e63aed:	c3                   	ret
