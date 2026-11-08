
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

00000000007296fc <.data+0x3296fc>:
  7296fc:	55                   	push   rbp
  7296fd:	48 89 e5             	mov    rbp,rsp
  729700:	53                   	push   rbx
  729701:	48 83 ec 28          	sub    rsp,0x28
  729705:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  729709:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72970c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  729710:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  729713:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  729717:	0f 8e 8e 00 00 00    	jle    0x7297ab
  72971d:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  729721:	74 64                	je     0x729787
  729723:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  729726:	89 c2                	mov    edx,eax
  729728:	f7 da                	neg    edx
  72972a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72972e:	48 05 c0 01 00 00    	add    rax,0x1c0
  729734:	b9 01 00 00 00       	mov    ecx,0x1
  729739:	be 73 01 00 00       	mov    esi,0x173
  72973e:	48 89 c7             	mov    rdi,rax
  729741:	e8 9a 14 ee ff       	call   0x60abe0
  729746:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72974a:	48 05 c0 01 00 00    	add    rax,0x1c0
  729750:	be 73 01 00 00       	mov    esi,0x173
  729755:	48 89 c7             	mov    rdi,rax
  729758:	e8 dd b0 da ff       	call   0x4d483a
  72975d:	c1 e8 1f             	shr    eax,0x1f
  729760:	84 c0                	test   al,al
  729762:	74 48                	je     0x7297ac
  729764:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  729768:	48 05 c0 01 00 00    	add    rax,0x1c0
  72976e:	b9 00 00 00 00       	mov    ecx,0x0
  729773:	ba 00 00 00 00       	mov    edx,0x0
  729778:	be 73 01 00 00       	mov    esi,0x173
  72977d:	48 89 c7             	mov    rdi,rax
  729780:	e8 5b 14 ee ff       	call   0x60abe0
  729785:	eb 25                	jmp    0x7297ac
  729787:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72978b:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  729792:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  729795:	b9 01 00 00 00       	mov    ecx,0x1
  72979a:	89 c2                	mov    edx,eax
  72979c:	be 73 01 00 00       	mov    esi,0x173
  7297a1:	48 89 df             	mov    rdi,rbx
  7297a4:	e8 37 14 ee ff       	call   0x60abe0
  7297a9:	eb 01                	jmp    0x7297ac
  7297ab:	90                   	nop
  7297ac:	48 83 c4 28          	add    rsp,0x28
  7297b0:	5b                   	pop    rbx
  7297b1:	c9                   	leave
  7297b2:	c3                   	ret
