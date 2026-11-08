
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5bdd8 <.data+0xb5bdd8>:
  f5bdd8:	55                   	push   rbp
  f5bdd9:	48 89 e5             	mov    rbp,rsp
  f5bddc:	41 55                	push   r13
  f5bdde:	41 54                	push   r12
  f5bde0:	53                   	push   rbx
  f5bde1:	48 83 ec 28          	sub    rsp,0x28
  f5bde5:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f5bde9:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  f5bdf0:	00
  f5bdf1:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f5bdf8:	eb 3c                	jmp    0xf5be36
  f5bdfa:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f5bdfd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f5be01:	48 63 d2             	movsxd rdx,edx
  f5be04:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f5be08:	48 85 c0             	test   rax,rax
  f5be0b:	74 25                	je     0xf5be32
  f5be0d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5be10:	48 98                	cdqe
  f5be12:	48 c1 e0 03          	shl    rax,0x3
  f5be16:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  f5be1a:	be 00 00 00 00       	mov    esi,0x0
  f5be1f:	48 89 c7             	mov    rdi,rax
  f5be22:	e8 14 7b c7 ff       	call   0xbd393b
  f5be27:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f5be2b:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f5be30:	75 11                	jne    0xf5be43
  f5be32:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5be36:	83 7d dc 01          	cmp    DWORD PTR [rbp-0x24],0x1
  f5be3a:	0f 9e c0             	setle  al
  f5be3d:	84 c0                	test   al,al
  f5be3f:	75 b9                	jne    0xf5bdfa
  f5be41:	eb 01                	jmp    0xf5be44
  f5be43:	90                   	nop
  f5be44:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f5be49:	75 55                	jne    0xf5bea0
  f5be4b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f5be4f:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f5be52:	85 c0                	test   eax,eax
  f5be54:	75 10                	jne    0xf5be66
  f5be56:	bf 28 00 00 00       	mov    edi,0x28
  f5be5b:	e8 a0 8c 3f 00       	call   0x1354b00
  f5be60:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f5be64:	eb 3a                	jmp    0xf5bea0
  f5be66:	bf 28 00 00 00       	mov    edi,0x28
  f5be6b:	e8 90 91 3f 00       	call   0x1355000
  f5be70:	48 89 c3             	mov    rbx,rax
  f5be73:	48 89 d8             	mov    rax,rbx
  f5be76:	48 89 c7             	mov    rdi,rax
  f5be79:	e8 fc e3 ff ff       	call   0xf5a27a
  f5be7e:	eb 1c                	jmp    0xf5be9c
  f5be80:	41 89 d4             	mov    r12d,edx
  f5be83:	49 89 c5             	mov    r13,rax
  f5be86:	48 89 df             	mov    rdi,rbx
  f5be89:	e8 32 85 3f 00       	call   0x13543c0
  f5be8e:	4c 89 e8             	mov    rax,r13
  f5be91:	49 63 d4             	movsxd rdx,r12d
  f5be94:	48 89 c7             	mov    rdi,rax
  f5be97:	e8 8c f9 4e ff       	call   0x44b828
  f5be9c:	48 89 5d d0          	mov    QWORD PTR [rbp-0x30],rbx
  f5bea0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5bea4:	48 83 c4 28          	add    rsp,0x28
  f5bea8:	5b                   	pop    rbx
  f5bea9:	41 5c                	pop    r12
  f5beab:	41 5d                	pop    r13
  f5bead:	c9                   	leave
  f5beae:	c3                   	ret
