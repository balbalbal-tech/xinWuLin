  728ad2:	55                   	push   rbp
  728ad3:	48 89 e5             	mov    rbp,rsp
  728ad6:	53                   	push   rbx
  728ad7:	48 83 ec 28          	sub    rsp,0x28
  728adb:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  728adf:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  728ae2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  728ae6:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  728ae9:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  728aed:	74 23                	je     728b12
  728aef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728af3:	48 05 c0 01 00 00    	add    rax,0x1c0
  728af9:	b9 00 00 00 00       	mov    ecx,0x0
  728afe:	ba 00 00 00 00       	mov    edx,0x0
  728b03:	be 68 01 00 00       	mov    esi,0x168
  728b08:	48 89 c7             	mov    rdi,rax
  728b0b:	e8 d0 20 ee ff       	call   60abe0
  728b10:	eb 22                	jmp    728b34
  728b12:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728b16:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  728b1d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  728b20:	b9 00 00 00 00       	mov    ecx,0x0
  728b25:	89 c2                	mov    edx,eax
  728b27:	be 68 01 00 00       	mov    esi,0x168
  728b2c:	48 89 df             	mov    rdi,rbx
  728b2f:	e8 ac 20 ee ff       	call   60abe0
  728b34:	48 83 c4 28          	add    rsp,0x28
  728b38:	5b                   	pop    rbx
  728b39:	c9                   	leave
  728b3a:	c3                   	ret
