  619ee6:	55                   	push   rbp
  619ee7:	48 89 e5             	mov    rbp,rsp
  619eea:	53                   	push   rbx
  619eeb:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  619ef2:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  619ef9:	48 89 b5 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rsi
  619f00:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  619f07:	48 89 c7             	mov    rdi,rax
  619f0a:	e8 85 dd ff ff       	call   617c94
  619f0f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  619f13:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  619f1a:	48 89 c7             	mov    rdi,rax
  619f1d:	e8 20 06 00 00       	call   61a542
  619f22:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  619f26:	e9 44 01 00 00       	jmp    61a06f
  619f2b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619f2f:	48 89 c7             	mov    rdi,rax
  619f32:	e8 5f 1f 00 00       	call   61be96
  619f37:	48 89 c1             	mov    rcx,rax
  619f3a:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  619f41:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  619f48:	48 89 ce             	mov    rsi,rcx
  619f4b:	48 89 c7             	mov    rdi,rax
  619f4e:	e8 55 34 e4 ff       	call   45d3a8
  619f53:	84 c0                	test   al,al
  619f55:	74 15                	je     619f6c
  619f57:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619f5b:	48 89 c7             	mov    rdi,rax
  619f5e:	e8 13 fa ff ff       	call   619976
  619f63:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  619f67:	e9 03 01 00 00       	jmp    61a06f
  619f6c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619f70:	48 89 c7             	mov    rdi,rax
  619f73:	e8 1e 1f 00 00       	call   61be96
  619f78:	48 89 c2             	mov    rdx,rax
  619f7b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  619f82:	48 8b 8d 50 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb0]
  619f89:	48 89 ce             	mov    rsi,rcx
  619f8c:	48 89 c7             	mov    rdi,rax
  619f8f:	e8 14 34 e4 ff       	call   45d3a8
  619f94:	84 c0                	test   al,al
  619f96:	74 1d                	je     619fb5
  619f98:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619f9c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  619fa0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619fa4:	48 89 c7             	mov    rdi,rax
  619fa7:	e8 dc f9 ff ff       	call   619988
  619fac:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  619fb0:	e9 ba 00 00 00       	jmp    61a06f
  619fb5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619fb9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  619fbd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  619fc1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  619fc5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619fc9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  619fcd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619fd1:	48 89 c7             	mov    rdi,rax
  619fd4:	e8 af f9 ff ff       	call   619988
  619fd9:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  619fdd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  619fe1:	48 89 c7             	mov    rdi,rax
  619fe4:	e8 8d f9 ff ff       	call   619976
  619fe9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  619fed:	48 8b 8d 50 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb0]
  619ff4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  619ff8:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  619ffc:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  61a003:	48 89 de             	mov    rsi,rbx
  61a006:	48 89 c7             	mov    rdi,rax
  61a009:	e8 b4 1e 00 00       	call   61bec2
  61a00e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  61a012:	48 8b 8d 50 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb0]
  61a019:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  61a01d:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  61a021:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  61a028:	48 89 de             	mov    rsi,rbx
  61a02b:	48 89 c7             	mov    rdi,rax
  61a02e:	e8 21 05 00 00       	call   61a554
  61a033:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  61a037:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  61a03b:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
  61a03f:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  61a046:	48 89 ce             	mov    rsi,rcx
  61a049:	48 89 c7             	mov    rdi,rax
  61a04c:	e8 01 1f 00 00       	call   61bf52
  61a051:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  61a058:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  61a05f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  61a066:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  61a06d:	eb 63                	jmp    61a0d2
  61a06f:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  61a074:	0f 95 c0             	setne  al
  61a077:	84 c0                	test   al,al
  61a079:	0f 85 ac fe ff ff    	jne    619f2b
  61a07f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  61a083:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  61a087:	48 89 d6             	mov    rsi,rdx
  61a08a:	48 89 c7             	mov    rdi,rax
  61a08d:	e8 80 05 00 00       	call   61a612
  61a092:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  61a096:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  61a09a:	48 89 d6             	mov    rsi,rdx
  61a09d:	48 89 c7             	mov    rdi,rax
  61a0a0:	e8 6d 05 00 00       	call   61a612
  61a0a5:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  61a0a9:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
  61a0ad:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  61a0b1:	48 89 ce             	mov    rsi,rcx
  61a0b4:	48 89 c7             	mov    rdi,rax
  61a0b7:	e8 96 1e 00 00       	call   61bf52
  61a0bc:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  61a0c0:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  61a0c7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  61a0cb:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  61a0d2:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61a0d9:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  61a0e0:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  61a0e7:	5b                   	pop    rbx
  61a0e8:	c9                   	leave
  61a0e9:	c3                   	ret
