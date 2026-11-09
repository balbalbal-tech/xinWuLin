  71f02c:	55                   	push   rbp
  71f02d:	48 89 e5             	mov    rbp,rsp
  71f030:	53                   	push   rbx
  71f031:	48 83 ec 28          	sub    rsp,0x28
  71f035:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71f039:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71f03c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71f040:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71f043:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71f047:	74 25                	je     71f06e
  71f049:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f04c:	89 c2                	mov    edx,eax
  71f04e:	f7 da                	neg    edx
  71f050:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f054:	48 05 c0 01 00 00    	add    rax,0x1c0
  71f05a:	b9 01 00 00 00       	mov    ecx,0x1
  71f05f:	be 8c 00 00 00       	mov    esi,0x8c
  71f064:	48 89 c7             	mov    rdi,rax
  71f067:	e8 74 bb ee ff       	call   60abe0
  71f06c:	eb 22                	jmp    71f090
  71f06e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71f072:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71f079:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71f07c:	b9 01 00 00 00       	mov    ecx,0x1
  71f081:	89 c2                	mov    edx,eax
  71f083:	be 8c 00 00 00       	mov    esi,0x8c
  71f088:	48 89 df             	mov    rdi,rbx
  71f08b:	e8 50 bb ee ff       	call   60abe0
  71f090:	48 83 c4 28          	add    rsp,0x28
  71f094:	5b                   	pop    rbx
  71f095:	c9                   	leave
  71f096:	c3                   	ret
