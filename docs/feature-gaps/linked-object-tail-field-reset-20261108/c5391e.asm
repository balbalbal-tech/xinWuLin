  c5391e:	55                   	push   rbp
  c5391f:	48 89 e5             	mov    rbp,rsp
  c53922:	48 83 ec 20          	sub    rsp,0x20
  c53926:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  c5392a:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  c5392e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  c53932:	48 05 dc 00 00 00    	add    rax,0xdc
  c53938:	ba 6c 00 00 00       	mov    edx,0x6c
  c5393d:	be 00 00 00 00       	mov    esi,0x0
  c53942:	48 89 c7             	mov    rdi,rax
  c53945:	e8 1e 79 7f ff       	call   44b268
  c5394a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  c5394e:	48 05 48 01 00 00    	add    rax,0x148
  c53954:	ba 6c 00 00 00       	mov    edx,0x6c
  c53959:	be 00 00 00 00       	mov    esi,0x0
  c5395e:	48 89 c7             	mov    rdi,rax
  c53961:	e8 02 79 7f ff       	call   44b268
  c53966:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  c5396d:	eb 1a                	jmp    c53989
  c5396f:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  c53972:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  c53976:	48 63 d2             	movsxd rdx,edx
  c53979:	48 83 c2 30          	add    rdx,0x30
  c5397d:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  c53984:	00
  c53985:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  c53989:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  c5398c:	83 f8 02             	cmp    eax,0x2
  c5398f:	0f 96 c0             	setbe  al
  c53992:	84 c0                	test   al,al
  c53994:	75 d9                	jne    c5396f
  c53996:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  c5399d:	eb 19                	jmp    c539b8
  c5399f:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  c539a2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  c539a6:	48 63 d2             	movsxd rdx,edx
  c539a9:	48 83 c2 34          	add    rdx,0x34
  c539ad:	c7 04 90 00 00 00 00 	mov    DWORD PTR [rax+rdx*4],0x0
  c539b4:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  c539b8:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  c539bb:	83 f8 02             	cmp    eax,0x2
  c539be:	0f 96 c0             	setbe  al
  c539c1:	84 c0                	test   al,al
  c539c3:	75 da                	jne    c5399f
  c539c5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  c539c9:	c7 80 c0 00 00 00 00 	mov    DWORD PTR [rax+0xc0],0x0
  c539d0:	00 00 00
  c539d3:	b8 01 00 00 00       	mov    eax,0x1
  c539d8:	c9                   	leave
  c539d9:	c3                   	ret
