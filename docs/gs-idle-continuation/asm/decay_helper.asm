
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005cdd8a:
  5cdd8a:	55                   	push   %rbp
  5cdd8b:	48 89 e5             	mov    %rsp,%rbp
  5cdd8e:	53                   	push   %rbx
  5cdd8f:	48 83 ec 28          	sub    $0x28,%rsp
  5cdd93:	48 89 7d d8          	mov    %rdi,-0x28(%rbp)
  5cdd97:	89 75 d4             	mov    %esi,-0x2c(%rbp)
  5cdd9a:	89 55 d0             	mov    %edx,-0x30(%rbp)
  5cdd9d:	83 7d d4 01          	cmpl   $0x1,-0x2c(%rbp)
  5cdda1:	0f 85 d4 00 00 00    	jne    5cde7b
  5cdda7:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cddab:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cddb1:	be 03 00 00 00       	mov    $0x3,%esi
  5cddb6:	48 89 c7             	mov    %rax,%rdi
  5cddb9:	e8 7c 6a f0 ff       	call   4d483a
  5cddbe:	89 45 e8             	mov    %eax,-0x18(%rbp)
  5cddc1:	8b 45 e8             	mov    -0x18(%rbp),%eax
  5cddc4:	3b 45 d0             	cmp    -0x30(%rbp),%eax
  5cddc7:	7e 25                	jle    5cddee
  5cddc9:	8b 45 d0             	mov    -0x30(%rbp),%eax
  5cddcc:	89 c2                	mov    %eax,%edx
  5cddce:	f7 da                	neg    %edx
  5cddd0:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cddd4:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cddda:	b9 01 00 00 00       	mov    $0x1,%ecx
  5cdddf:	be 03 00 00 00       	mov    $0x3,%esi
  5cdde4:	48 89 c7             	mov    %rax,%rdi
  5cdde7:	e8 f4 cd 03 00       	call   60abe0
  5cddec:	eb 21                	jmp    5cde0f
  5cddee:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cddf2:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cddf8:	b9 00 00 00 00       	mov    $0x0,%ecx
  5cddfd:	ba 00 00 00 00       	mov    $0x0,%edx
  5cde02:	be 03 00 00 00       	mov    $0x3,%esi
  5cde07:	48 89 c7             	mov    %rax,%rdi
  5cde0a:	e8 d1 cd 03 00       	call   60abe0
  5cde0f:	8b 4d e8             	mov    -0x18(%rbp),%ecx
  5cde12:	ba f1 19 76 05       	mov    $0x57619f1,%edx
  5cde17:	89 c8                	mov    %ecx,%eax
  5cde19:	f7 ea                	imul   %edx
  5cde1b:	c1 fa 08             	sar    $0x8,%edx
  5cde1e:	89 c8                	mov    %ecx,%eax
  5cde20:	c1 f8 1f             	sar    $0x1f,%eax
  5cde23:	89 d3                	mov    %edx,%ebx
  5cde25:	29 c3                	sub    %eax,%ebx
  5cde27:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cde2b:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cde31:	be 03 00 00 00       	mov    $0x3,%esi
  5cde36:	48 89 c7             	mov    %rax,%rdi
  5cde39:	e8 fc 69 f0 ff       	call   4d483a
  5cde3e:	89 c1                	mov    %eax,%ecx
  5cde40:	ba f1 19 76 05       	mov    $0x57619f1,%edx
  5cde45:	89 c8                	mov    %ecx,%eax
  5cde47:	f7 ea                	imul   %edx
  5cde49:	c1 fa 08             	sar    $0x8,%edx
  5cde4c:	89 c8                	mov    %ecx,%eax
  5cde4e:	c1 f8 1f             	sar    $0x1f,%eax
  5cde51:	89 d1                	mov    %edx,%ecx
  5cde53:	29 c1                	sub    %eax,%ecx
  5cde55:	89 c8                	mov    %ecx,%eax
  5cde57:	39 c3                	cmp    %eax,%ebx
  5cde59:	0f 95 c0             	setne  %al
  5cde5c:	84 c0                	test   %al,%al
  5cde5e:	0f 84 e2 00 00 00    	je     5cdf46
  5cde64:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cde68:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cde6e:	48 89 c7             	mov    %rax,%rdi
  5cde71:	e8 a6 94 03 00       	call   60731c
  5cde76:	e9 cb 00 00 00       	jmp    5cdf46
  5cde7b:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cde7f:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cde85:	be 04 00 00 00       	mov    $0x4,%esi
  5cde8a:	48 89 c7             	mov    %rax,%rdi
  5cde8d:	e8 a8 69 f0 ff       	call   4d483a
  5cde92:	89 45 ec             	mov    %eax,-0x14(%rbp)
  5cde95:	8b 45 ec             	mov    -0x14(%rbp),%eax
  5cde98:	3b 45 d0             	cmp    -0x30(%rbp),%eax
  5cde9b:	7e 25                	jle    5cdec2
  5cde9d:	8b 45 d0             	mov    -0x30(%rbp),%eax
  5cdea0:	89 c2                	mov    %eax,%edx
  5cdea2:	f7 da                	neg    %edx
  5cdea4:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cdea8:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cdeae:	b9 01 00 00 00       	mov    $0x1,%ecx
  5cdeb3:	be 04 00 00 00       	mov    $0x4,%esi
  5cdeb8:	48 89 c7             	mov    %rax,%rdi
  5cdebb:	e8 20 cd 03 00       	call   60abe0
  5cdec0:	eb 21                	jmp    5cdee3
  5cdec2:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cdec6:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cdecc:	b9 00 00 00 00       	mov    $0x0,%ecx
  5cded1:	ba 00 00 00 00       	mov    $0x0,%edx
  5cded6:	be 04 00 00 00       	mov    $0x4,%esi
  5cdedb:	48 89 c7             	mov    %rax,%rdi
  5cdede:	e8 fd cc 03 00       	call   60abe0
  5cdee3:	8b 4d ec             	mov    -0x14(%rbp),%ecx
  5cdee6:	ba f1 19 76 05       	mov    $0x57619f1,%edx
  5cdeeb:	89 c8                	mov    %ecx,%eax
  5cdeed:	f7 ea                	imul   %edx
  5cdeef:	c1 fa 08             	sar    $0x8,%edx
  5cdef2:	89 c8                	mov    %ecx,%eax
  5cdef4:	c1 f8 1f             	sar    $0x1f,%eax
  5cdef7:	89 d3                	mov    %edx,%ebx
  5cdef9:	29 c3                	sub    %eax,%ebx
  5cdefb:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cdeff:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cdf05:	be 04 00 00 00       	mov    $0x4,%esi
  5cdf0a:	48 89 c7             	mov    %rax,%rdi
  5cdf0d:	e8 28 69 f0 ff       	call   4d483a
  5cdf12:	89 c1                	mov    %eax,%ecx
  5cdf14:	ba f1 19 76 05       	mov    $0x57619f1,%edx
  5cdf19:	89 c8                	mov    %ecx,%eax
  5cdf1b:	f7 ea                	imul   %edx
  5cdf1d:	c1 fa 08             	sar    $0x8,%edx
  5cdf20:	89 c8                	mov    %ecx,%eax
  5cdf22:	c1 f8 1f             	sar    $0x1f,%eax
  5cdf25:	89 d1                	mov    %edx,%ecx
  5cdf27:	29 c1                	sub    %eax,%ecx
  5cdf29:	89 c8                	mov    %ecx,%eax
  5cdf2b:	39 c3                	cmp    %eax,%ebx
  5cdf2d:	0f 95 c0             	setne  %al
  5cdf30:	84 c0                	test   %al,%al
  5cdf32:	74 12                	je     5cdf46
  5cdf34:	48 8b 45 d8          	mov    -0x28(%rbp),%rax
  5cdf38:	48 05 c0 01 00 00    	add    $0x1c0,%rax
  5cdf3e:	48 89 c7             	mov    %rax,%rdi
  5cdf41:	e8 d6 93 03 00       	call   60731c
  5cdf46:	48 83 c4 28          	add    $0x28,%rsp
  5cdf4a:	5b                   	pop    %rbx
  5cdf4b:	c9                   	leave
  5cdf4c:	c3                   	ret
