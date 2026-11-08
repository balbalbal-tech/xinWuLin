
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000729644 <.data+0x329644>:
  729644:	55                   	push   rbp
  729645:	48 89 e5             	mov    rbp,rsp
  729648:	53                   	push   rbx
  729649:	48 83 ec 28          	sub    rsp,0x28
  72964d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  729651:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  729654:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  729658:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72965b:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  72965f:	0f 8e 8e 00 00 00    	jle    0x7296f3
  729665:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  729669:	74 64                	je     0x7296cf
  72966b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72966e:	89 c2                	mov    edx,eax
  729670:	f7 da                	neg    edx
  729672:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  729676:	48 05 c0 01 00 00    	add    rax,0x1c0
  72967c:	b9 01 00 00 00       	mov    ecx,0x1
  729681:	be 72 01 00 00       	mov    esi,0x172
  729686:	48 89 c7             	mov    rdi,rax
  729689:	e8 52 15 ee ff       	call   0x60abe0
  72968e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  729692:	48 05 c0 01 00 00    	add    rax,0x1c0
  729698:	be 72 01 00 00       	mov    esi,0x172
  72969d:	48 89 c7             	mov    rdi,rax
  7296a0:	e8 95 b1 da ff       	call   0x4d483a
  7296a5:	c1 e8 1f             	shr    eax,0x1f
  7296a8:	84 c0                	test   al,al
  7296aa:	74 48                	je     0x7296f4
  7296ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7296b0:	48 05 c0 01 00 00    	add    rax,0x1c0
  7296b6:	b9 00 00 00 00       	mov    ecx,0x0
  7296bb:	ba 00 00 00 00       	mov    edx,0x0
  7296c0:	be 72 01 00 00       	mov    esi,0x172
  7296c5:	48 89 c7             	mov    rdi,rax
  7296c8:	e8 13 15 ee ff       	call   0x60abe0
  7296cd:	eb 25                	jmp    0x7296f4
  7296cf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7296d3:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7296da:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7296dd:	b9 01 00 00 00       	mov    ecx,0x1
  7296e2:	89 c2                	mov    edx,eax
  7296e4:	be 72 01 00 00       	mov    esi,0x172
  7296e9:	48 89 df             	mov    rdi,rbx
  7296ec:	e8 ef 14 ee ff       	call   0x60abe0
  7296f1:	eb 01                	jmp    0x7296f4
  7296f3:	90                   	nop
  7296f4:	48 83 c4 28          	add    rsp,0x28
  7296f8:	5b                   	pop    rbx
  7296f9:	c9                   	leave
  7296fa:	c3                   	ret
