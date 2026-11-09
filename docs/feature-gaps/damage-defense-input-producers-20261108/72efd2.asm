  72efd2:	55                   	push   rbp
  72efd3:	48 89 e5             	mov    rbp,rsp
  72efd6:	53                   	push   rbx
  72efd7:	48 83 ec 28          	sub    rsp,0x28
  72efdb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72efdf:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72efe2:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  72efe5:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  72efe9:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  72efed:	44 89 4d d0          	mov    DWORD PTR [rbp-0x30],r9d
  72eff1:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  72eff5:	0f 8e db 00 00 00    	jle    72f0d6
  72effb:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  72efff:	74 6b                	je     72f06c
  72f001:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  72f004:	89 c2                	mov    edx,eax
  72f006:	f7 da                	neg    edx
  72f008:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f00c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72f013:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f016:	b9 01 00 00 00       	mov    ecx,0x1
  72f01b:	89 c6                	mov    esi,eax
  72f01d:	48 89 df             	mov    rdi,rbx
  72f020:	e8 bb bb ed ff       	call   60abe0
  72f025:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f029:	48 8d 90 c0 01 00 00 	lea    rdx,[rax+0x1c0]
  72f030:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f033:	89 c6                	mov    esi,eax
  72f035:	48 89 d7             	mov    rdi,rdx
  72f038:	e8 fd 57 da ff       	call   4d483a
  72f03d:	c1 e8 1f             	shr    eax,0x1f
  72f040:	84 c0                	test   al,al
  72f042:	0f 84 8f 00 00 00    	je     72f0d7
  72f048:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f04c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72f053:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f056:	b9 00 00 00 00       	mov    ecx,0x0
  72f05b:	ba 00 00 00 00       	mov    edx,0x0
  72f060:	89 c6                	mov    esi,eax
  72f062:	48 89 df             	mov    rdi,rbx
  72f065:	e8 76 bb ed ff       	call   60abe0
  72f06a:	eb 6b                	jmp    72f0d7
  72f06c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f070:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72f077:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  72f07a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f07d:	b9 01 00 00 00       	mov    ecx,0x1
  72f082:	89 c6                	mov    esi,eax
  72f084:	48 89 df             	mov    rdi,rbx
  72f087:	e8 54 bb ed ff       	call   60abe0
  72f08c:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  72f090:	7e 45                	jle    72f0d7
  72f092:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f096:	48 8d 90 c0 01 00 00 	lea    rdx,[rax+0x1c0]
  72f09d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f0a0:	89 c6                	mov    esi,eax
  72f0a2:	48 89 d7             	mov    rdi,rdx
  72f0a5:	e8 90 57 da ff       	call   4d483a
  72f0aa:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  72f0ad:	0f 9f c0             	setg   al
  72f0b0:	84 c0                	test   al,al
  72f0b2:	74 23                	je     72f0d7
  72f0b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72f0b8:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  72f0bf:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  72f0c2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  72f0c5:	b9 00 00 00 00       	mov    ecx,0x0
  72f0ca:	89 c6                	mov    esi,eax
  72f0cc:	48 89 df             	mov    rdi,rbx
  72f0cf:	e8 0c bb ed ff       	call   60abe0
  72f0d4:	eb 01                	jmp    72f0d7
  72f0d6:	90                   	nop
  72f0d7:	48 83 c4 28          	add    rsp,0x28
  72f0db:	5b                   	pop    rbx
  72f0dc:	c9                   	leave
  72f0dd:	c3                   	ret
