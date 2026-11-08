
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

0000000000f64d1c <.data+0xb64d1c>:
  f64d1c:	55                   	push   rbp
  f64d1d:	48 89 e5             	mov    rbp,rsp
  f64d20:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f64d24:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f64d29:	74 47                	je     0xf64d72
  f64d2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d2f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f64d33:	eb 2d                	jmp    0xf64d62
  f64d35:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d39:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d3c:	3c 40                	cmp    al,0x40
  f64d3e:	7e 1d                	jle    0xf64d5d
  f64d40:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d44:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d47:	3c 5a                	cmp    al,0x5a
  f64d49:	7f 12                	jg     0xf64d5d
  f64d4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d4f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d52:	83 c0 20             	add    eax,0x20
  f64d55:	89 c2                	mov    edx,eax
  f64d57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d5b:	88 10                	mov    BYTE PTR [rax],dl
  f64d5d:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f64d62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d66:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d69:	84 c0                	test   al,al
  f64d6b:	0f 95 c0             	setne  al
  f64d6e:	84 c0                	test   al,al
  f64d70:	75 c3                	jne    0xf64d35
  f64d72:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d76:	c9                   	leave
  f64d77:	c3                   	ret
