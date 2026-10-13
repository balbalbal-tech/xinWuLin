Disassembly of section .text:

00000000004abcb2:
  4abcb2:	55                   	push   rbp
  4abcb3:	48 89 e5             	mov    rbp,rsp
  4abcb6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4abcba:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4abcbd:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4abcc1:	74 13                	je     4abcd6
  4abcc3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4abcc7:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4abccb:	48 85 c0             	test   rax,rax
  4abcce:	0f 95 c0             	setne  al
  4abcd1:	0f b6 c0             	movzx  eax,al
  4abcd4:	eb 11                	jmp    4abce7
  4abcd6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4abcda:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4abcde:	48 85 c0             	test   rax,rax
  4abce1:	0f 95 c0             	setne  al
  4abce4:	0f b6 c0             	movzx  eax,al
  4abce7:	c9                   	leave
  4abce8:	c3                   	ret
