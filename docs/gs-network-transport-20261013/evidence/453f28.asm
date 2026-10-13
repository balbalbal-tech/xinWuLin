Disassembly of section .text:

0000000000453f28:
  453f28:	55                   	push   rbp
  453f29:	48 89 e5             	mov    rbp,rsp
  453f2c:	53                   	push   rbx
  453f2d:	48 83 ec 68          	sub    rsp,0x68
  453f31:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  453f35:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  453f39:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  453f3c:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  453f40:	8b 4a 08             	mov    ecx,DWORD PTR [rdx+0x8]
  453f43:	89 c2                	mov    edx,eax
  453f45:	c1 fa 1f             	sar    edx,0x1f
  453f48:	f7 f9                	idiv   ecx
  453f4a:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  453f4d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  453f50:	89 c6                	mov    esi,eax
  453f52:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453f57:	e8 2c 78 00 00       	call   45b788
  453f5c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  453f5f:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  453f63:	7e 24                	jle    453f89
  453f65:	81 7d ec 07 07 00 00 	cmp    DWORD PTR [rbp-0x14],0x707
  453f6c:	7f 1b                	jg     453f89
  453f6e:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  453f71:	89 c6                	mov    esi,eax
  453f73:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453f78:	e8 1f 7c 04 00       	call   49bb9c
  453f7d:	83 f8 03             	cmp    eax,0x3
  453f80:	75 07                	jne    453f89
  453f82:	b8 01 00 00 00       	mov    eax,0x1
  453f87:	eb 05                	jmp    453f8e
  453f89:	b8 00 00 00 00       	mov    eax,0x0
  453f8e:	84 c0                	test   al,al
  453f90:	0f 84 90 01 00 00    	je     454126
  453f96:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  453f9a:	8b 58 10             	mov    ebx,DWORD PTR [rax+0x10]
  453f9d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  453fa0:	89 c6                	mov    esi,eax
  453fa2:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453fa7:	e8 66 7b 04 00       	call   49bb12
  453fac:	89 da                	mov    edx,ebx
  453fae:	29 c2                	sub    edx,eax
  453fb0:	89 d0                	mov    eax,edx
  453fb2:	3d 70 08 00 00       	cmp    eax,0x870
  453fb7:	0f 9f c0             	setg   al
  453fba:	84 c0                	test   al,al
  453fbc:	0f 84 64 01 00 00    	je     454126
  453fc2:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  453fc5:	89 c6                	mov    esi,eax
  453fc7:	bf 00 58 f6 01       	mov    edi,0x1f65800
  453fcc:	e8 41 7b 04 00       	call   49bb12
  453fd1:	89 c1                	mov    ecx,eax
  453fd3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  453fd7:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  453fda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  453fde:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  453fe5:	41 89 c8             	mov    r8d,ecx
  453fe8:	89 d1                	mov    ecx,edx
  453fea:	ba d0 73 35 01       	mov    edx,0x13573d0
  453fef:	be 00 00 00 00       	mov    esi,0x0
  453ff4:	48 89 c7             	mov    rdi,rax
  453ff7:	b8 00 00 00 00       	mov    eax,0x0
  453ffc:	e8 db 98 22 00       	call   67d8dc
  454001:	c6 45 c0 00          	mov    BYTE PTR [rbp-0x40],0x0
  454005:	c6 45 a0 00          	mov    BYTE PTR [rbp-0x60],0x0
  454009:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  45400c:	48 63 c8             	movsxd rcx,eax
  45400f:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  454013:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  454017:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  45401e:	be 02 00 00 00       	mov    esi,0x2
  454023:	48 89 c7             	mov    rdi,rax
  454026:	e8 2b 15 22 00       	call   675556
  45402b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  45402e:	48 63 c8             	movsxd rcx,eax
  454031:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  454035:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  454039:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  454040:	be 00 00 00 00       	mov    esi,0x0
  454045:	48 89 c7             	mov    rdi,rax
  454048:	e8 09 15 22 00       	call   675556
  45404d:	c6 45 df 00          	mov    BYTE PTR [rbp-0x21],0x0
  454051:	c6 45 bf 00          	mov    BYTE PTR [rbp-0x41],0x0
  454055:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  454058:	89 c6                	mov    esi,eax
  45405a:	bf 00 58 f6 01       	mov    edi,0x1f65800
  45405f:	e8 dc 7a 04 00       	call   49bb40
  454064:	85 c0                	test   eax,eax
  454066:	0f 9e c0             	setle  al
  454069:	84 c0                	test   al,al
  45406b:	74 7e                	je     4540eb
  45406d:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  454071:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
  454075:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  454078:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  45407b:	49 89 d9             	mov    r9,rbx
  45407e:	49 89 c8             	mov    r8,rcx
  454081:	89 d1                	mov    ecx,edx
  454083:	89 c2                	mov    edx,eax
  454085:	be 00 74 35 01       	mov    esi,0x1357400
  45408a:	bf 03 00 00 00       	mov    edi,0x3
  45408f:	b8 00 00 00 00       	mov    eax,0x0
  454094:	e8 03 c2 b0 00       	call   f6029c
  454099:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  45409c:	ba 01 00 00 00       	mov    edx,0x1
  4540a1:	89 c6                	mov    esi,eax
  4540a3:	bf 00 58 f6 01       	mov    edi,0x1f65800
  4540a8:	e8 33 7c 04 00       	call   49bce0
  4540ad:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4540b0:	89 c6                	mov    esi,eax
  4540b2:	bf 00 58 f6 01       	mov    edi,0x1f65800
  4540b7:	e8 c6 7d 04 00       	call   49be82
  4540bc:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4540bf:	89 c1                	mov    ecx,eax
  4540c1:	ba 80 7c 35 01       	mov    edx,0x1357c80
  4540c6:	be 00 73 35 01       	mov    esi,0x1357300
  4540cb:	bf 07 00 00 00       	mov    edi,0x7
  4540d0:	b8 00 00 00 00       	mov    eax,0x0
  4540d5:	e8 c2 c1 b0 00       	call   f6029c
  4540da:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4540dd:	89 c6                	mov    esi,eax
  4540df:	bf 00 58 f6 01       	mov    edi,0x1f65800
  4540e4:	e8 fb 22 03 00       	call   4863e4
  4540e9:	eb 3b                	jmp    454126
  4540eb:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  4540ef:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
  4540f3:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4540f6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4540f9:	49 89 d9             	mov    r9,rbx
  4540fc:	49 89 c8             	mov    r8,rcx
  4540ff:	89 d1                	mov    ecx,edx
  454101:	89 c2                	mov    edx,eax
  454103:	be 40 74 35 01       	mov    esi,0x1357440
  454108:	bf 06 00 00 00       	mov    edi,0x6
  45410d:	b8 00 00 00 00       	mov    eax,0x0
  454112:	e8 85 c1 b0 00       	call   f6029c
  454117:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  45411a:	89 c6                	mov    esi,eax
  45411c:	bf 00 58 f6 01       	mov    edi,0x1f65800
  454121:	e8 90 7d 04 00       	call   49beb6
  454126:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  45412a:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  45412d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  454131:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  454138:	89 d6                	mov    esi,edx
  45413a:	48 89 c7             	mov    rdi,rax
  45413d:	e8 50 9b 22 00       	call   67dc92
  454142:	48 83 c4 68          	add    rsp,0x68
  454146:	5b                   	pop    rbx
  454147:	c9                   	leave
  454148:	c3                   	ret
