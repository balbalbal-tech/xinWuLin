
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000071f6b2:
  71f6b2:	55                   	push   rbp
  71f6b3:	48 89 e5             	mov    rbp,rsp
  71f6b6:	53                   	push   rbx
  71f6b7:	48 83 ec 28          	sub    rsp,0x28
  71f6bb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71f6bf:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71f6c2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71f6c6:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71f6c9:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  71f6cd:	0f 8e 90 00 00 00    	jle    71f763
  71f6d3:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71f6d7:	74 66                	je     71f73f
  71f6d9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f6dc:	89 c2                	mov    edx,eax
  71f6de:	f7 da                	neg    edx
  71f6e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f6e4:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f6ea:	b9 01 00 00 00       	mov    ecx,0x1
  71f6ef:	be 7e 00 00 00       	mov    esi,0x7e
  71f6f4:	48 89 c7             	mov    rdi,rax
  71f6f7:	e8 e4 b4 ee ff       	call   60abe0
  71f6fc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f700:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f706:	be 7e 00 00 00       	mov    esi,0x7e
  71f70b:	48 89 c7             	mov    rdi,rax
  71f70e:	e8 27 51 db ff       	call   4d483a
  71f713:	85 c0                	test   eax,eax
  71f715:	0f 9e c0             	setle  al
  71f718:	84 c0                	test   al,al
  71f71a:	74 48                	je     71f764
  71f71c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f720:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f726:	b9 00 00 00 00       	mov    ecx,0x0
  71f72b:	ba 00 00 00 00       	mov    edx,0x0
  71f730:	be 7e 00 00 00       	mov    esi,0x7e
  71f735:	48 89 c7             	mov    rdi,rax
  71f738:	e8 a3 b4 ee ff       	call   60abe0
  71f73d:	eb 25                	jmp    71f764
  71f73f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f743:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71f74a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f74d:	b9 01 00 00 00       	mov    ecx,0x1
  71f752:	89 c2                	mov    edx,eax
  71f754:	be 7e 00 00 00       	mov    esi,0x7e
  71f759:	48 89 df             	mov    rdi,rbx
  71f75c:	e8 7f b4 ee ff       	call   60abe0
  71f761:	eb 01                	jmp    71f764
  71f763:	90                   	nop
  71f764:	48 83 c4 28          	add    rsp,0x28
  71f768:	5b                   	pop    rbx
  71f769:	c9                   	leave
  71f76a:	c3                   	ret
