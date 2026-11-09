  61bfae:	55                   	push   rbp
  61bfaf:	48 89 e5             	mov    rbp,rsp
  61bfb2:	53                   	push   rbx
  61bfb3:	48 83 ec 18          	sub    rsp,0x18
  61bfb7:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61bfbb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bfbf:	48 89 c7             	mov    rdi,rax
  61bfc2:	e8 cd bc ff ff       	call   617c94
  61bfc7:	48 89 c2             	mov    rdx,rax
  61bfca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bfce:	48 89 d6             	mov    rsi,rdx
  61bfd1:	48 89 c7             	mov    rdi,rax
  61bfd4:	e8 51 bc ff ff       	call   617c2a
  61bfd9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bfdd:	48 89 c7             	mov    rdi,rax
  61bfe0:	e8 cf 05 00 00       	call   61c5b4
  61bfe5:	48 89 c3             	mov    rbx,rax
  61bfe8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bfec:	48 89 c7             	mov    rdi,rax
  61bfef:	e8 4e e5 ff ff       	call   61a542
  61bff4:	48 89 03             	mov    QWORD PTR [rbx],rax
  61bff7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bffb:	48 89 c7             	mov    rdi,rax
  61bffe:	e8 9d 0f 00 00       	call   61cfa0
  61c003:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  61c00a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c00e:	48 89 c7             	mov    rdi,rax
  61c011:	e8 36 02 00 00       	call   61c24c
  61c016:	48 89 c3             	mov    rbx,rax
  61c019:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c01d:	48 89 c7             	mov    rdi,rax
  61c020:	e8 1d e5 ff ff       	call   61a542
  61c025:	48 89 03             	mov    QWORD PTR [rbx],rax
  61c028:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c02c:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  61c033:	00
  61c034:	48 83 c4 18          	add    rsp,0x18
  61c038:	5b                   	pop    rbx
  61c039:	c9                   	leave
  61c03a:	c3                   	ret
