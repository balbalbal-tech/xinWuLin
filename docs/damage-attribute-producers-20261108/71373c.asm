
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000071373c <.data+0x31373c>:
  71373c:	55                   	push   rbp
  71373d:	48 89 e5             	mov    rbp,rsp
  713740:	53                   	push   rbx
  713741:	48 83 ec 38          	sub    rsp,0x38
  713745:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  713749:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  71374c:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  713750:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  713753:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  713757:	48 89 c7             	mov    rdi,rax
  71375a:	e8 6f 11 dc ff       	call   0x4d48ce
  71375f:	89 c6                	mov    esi,eax
  713761:	48 8b 05 48 98 77 01 	mov    rax,QWORD PTR [rip+0x1779848]        # 0x1e8cfb0
  713768:	48 89 c7             	mov    rdi,rax
  71376b:	e8 fa 49 ee ff       	call   0x5f816a
  713770:	0f b6 40 4c          	movzx  eax,BYTE PTR [rax+0x4c]
  713774:	0f be c0             	movsx  eax,al
  713777:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  71377a:	83 7d d4 07          	cmp    DWORD PTR [rbp-0x2c],0x7
  71377e:	75 07                	jne    0x713787
  713780:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  713787:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  71378b:	74 24                	je     0x7137b1
  71378d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  713791:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  713798:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  71379b:	b9 00 00 00 00       	mov    ecx,0x0
  7137a0:	89 c2                	mov    edx,eax
  7137a2:	be 9b 00 00 00       	mov    esi,0x9b
  7137a7:	48 89 df             	mov    rdi,rbx
  7137aa:	e8 31 74 ef ff       	call   0x60abe0
  7137af:	eb 56                	jmp    0x713807
  7137b1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7137b5:	48 05 c0 01 00 00    	add    rax,0x1c0
  7137bb:	be 9b 00 00 00       	mov    esi,0x9b
  7137c0:	48 89 c7             	mov    rdi,rax
  7137c3:	e8 72 10 dc ff       	call   0x4d483a
  7137c8:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7137cb:	75 0f                	jne    0x7137dc
  7137cd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7137d0:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7137d3:	74 07                	je     0x7137dc
  7137d5:	b8 01 00 00 00       	mov    eax,0x1
  7137da:	eb 05                	jmp    0x7137e1
  7137dc:	b8 00 00 00 00       	mov    eax,0x0
  7137e1:	84 c0                	test   al,al
  7137e3:	74 22                	je     0x713807
  7137e5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7137e9:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7137f0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7137f3:	b9 00 00 00 00       	mov    ecx,0x0
  7137f8:	89 c2                	mov    edx,eax
  7137fa:	be 9b 00 00 00       	mov    esi,0x9b
  7137ff:	48 89 df             	mov    rdi,rbx
  713802:	e8 d9 73 ef ff       	call   0x60abe0
  713807:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  71380b:	48 05 c0 01 00 00    	add    rax,0x1c0
  713811:	48 89 c7             	mov    rdi,rax
  713814:	e8 65 63 ef ff       	call   0x609b7e
  713819:	48 83 c4 38          	add    rsp,0x38
  71381d:	5b                   	pop    rbx
  71381e:	c9                   	leave
  71381f:	c3                   	ret
