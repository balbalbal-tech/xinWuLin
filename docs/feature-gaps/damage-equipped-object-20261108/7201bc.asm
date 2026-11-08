  7201bc:	55                   	push   rbp
  7201bd:	48 89 e5             	mov    rbp,rsp
  7201c0:	53                   	push   rbx
  7201c1:	48 83 ec 28          	sub    rsp,0x28
  7201c5:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  7201c9:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  7201cc:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  7201d0:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  7201d3:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  7201d7:	74 25                	je     7201fe
  7201d9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  7201dc:	89 c2                	mov    edx,eax
  7201de:	f7 da                	neg    edx
  7201e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7201e4:	48 05 c0 01 00 00    	add    rax,0x1c0
  7201ea:	b9 01 00 00 00       	mov    ecx,0x1
  7201ef:	be 91 00 00 00       	mov    esi,0x91
  7201f4:	48 89 c7             	mov    rdi,rax
  7201f7:	e8 e4 a9 ee ff       	call   60abe0
  7201fc:	eb 22                	jmp    720220
  7201fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  720202:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  720209:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72020c:	b9 01 00 00 00       	mov    ecx,0x1
  720211:	89 c2                	mov    edx,eax
  720213:	be 91 00 00 00       	mov    esi,0x91
  720218:	48 89 df             	mov    rdi,rbx
  72021b:	e8 c0 a9 ee ff       	call   60abe0
  720220:	48 83 c4 28          	add    rsp,0x28
  720224:	5b                   	pop    rbx
  720225:	c9                   	leave
  720226:	c3                   	ret
