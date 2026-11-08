  5b9fb8:	55                   	push   rbp
  5b9fb9:	48 89 e5             	mov    rbp,rsp
  5b9fbc:	53                   	push   rbx
  5b9fbd:	48 83 ec 28          	sub    rsp,0x28
  5b9fc1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5b9fc5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9fc9:	48 89 c7             	mov    rdi,rax
  5b9fcc:	e8 27 d5 01 00       	call   5d74f8
  5b9fd1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5b9fd5:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5b9fda:	75 0a                	jne    5b9fe6
  5b9fdc:	b8 00 00 00 00       	mov    eax,0x0
  5b9fe1:	e9 f2 00 00 00       	jmp    5ba0d8
  5b9fe6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9fea:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5b9ff1:	0f be d0             	movsx  edx,al
  5b9ff4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b9ff8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5b9fff:	98                   	cwde
  5ba000:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  5ba004:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5ba00b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ba011:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ba017:	b9 00 00 00 00       	mov    ecx,0x0
  5ba01c:	89 c6                	mov    esi,eax
  5ba01e:	48 89 df             	mov    rdi,rbx
  5ba021:	e8 f8 a1 0f 00       	call   6b421e
  5ba026:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba02a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba030:	be c2 00 00 00       	mov    esi,0xc2
  5ba035:	48 89 c7             	mov    rdi,rax
  5ba038:	e8 fd a7 f1 ff       	call   4d483a
  5ba03d:	83 e0 01             	and    eax,0x1
  5ba040:	84 c0                	test   al,al
  5ba042:	74 38                	je     5ba07c
  5ba044:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba048:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba04e:	be c2 00 00 00       	mov    esi,0xc2
  5ba053:	48 89 c7             	mov    rdi,rax
  5ba056:	e8 df a7 f1 ff       	call   4d483a
  5ba05b:	89 c2                	mov    edx,eax
  5ba05d:	83 e2 fe             	and    edx,0xfffffffe
  5ba060:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba064:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ba06a:	b9 00 00 00 00       	mov    ecx,0x0
  5ba06f:	be c2 00 00 00       	mov    esi,0xc2
  5ba074:	48 89 c7             	mov    rdi,rax
  5ba077:	e8 64 0b 05 00       	call   60abe0
  5ba07c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba080:	be 08 00 00 00       	mov    esi,0x8
  5ba085:	48 89 c7             	mov    rdi,rax
  5ba088:	e8 39 0e ff ff       	call   5aaec6
  5ba08d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba091:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ba098:	0f be c8             	movsx  ecx,al
  5ba09b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba09f:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ba0a6:	0f bf d0             	movsx  edx,ax
  5ba0a9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba0ad:	41 b9 02 00 00 00    	mov    r9d,0x2
  5ba0b3:	f3 0f 10 05 e9 98 dd 	movss  xmm0,DWORD PTR [rip+0xdd98e9]        # 13939a4
  5ba0ba:	00
  5ba0bb:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ba0c1:	48 89 c6             	mov    rsi,rax
  5ba0c4:	48 8b 05 55 38 8d 01 	mov    rax,QWORD PTR [rip+0x18d3855]        # 1e8d920
  5ba0cb:	48 89 c7             	mov    rdi,rax
  5ba0ce:	e8 77 71 10 00       	call   6c124a
  5ba0d3:	b8 01 00 00 00       	mov    eax,0x1
  5ba0d8:	48 83 c4 28          	add    rsp,0x28
  5ba0dc:	5b                   	pop    rbx
  5ba0dd:	c9                   	leave
  5ba0de:	c3                   	ret
