  61a0fc:	55                   	push   rbp
  61a0fd:	48 89 e5             	mov    rbp,rsp
  61a100:	48 83 ec 40          	sub    rsp,0x40
  61a104:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  61a108:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  61a10c:	48 89 55 c0          	mov    QWORD PTR [rbp-0x40],rdx
  61a110:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61a114:	48 89 c7             	mov    rdi,rax
  61a117:	e8 66 1e 00 00       	call   61bf82
  61a11c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61a120:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  61a124:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  61a128:	48 89 d6             	mov    rsi,rdx
  61a12b:	48 89 c7             	mov    rdi,rax
  61a12e:	e8 75 e8 ff ff       	call   6189a8
  61a133:	84 c0                	test   al,al
  61a135:	74 2e                	je     61a165
  61a137:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61a13b:	48 89 c7             	mov    rdi,rax
  61a13e:	e8 e3 e7 ff ff       	call   618926
  61a143:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  61a147:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  61a14b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  61a14f:	48 89 d6             	mov    rsi,rdx
  61a152:	48 89 c7             	mov    rdi,rax
  61a155:	e8 4e e8 ff ff       	call   6189a8
  61a15a:	84 c0                	test   al,al
  61a15c:	74 07                	je     61a165
  61a15e:	b8 01 00 00 00       	mov    eax,0x1
  61a163:	eb 05                	jmp    61a16a
  61a165:	b8 00 00 00 00       	mov    eax,0x0
  61a16a:	84 c0                	test   al,al
  61a16c:	74 31                	je     61a19f
  61a16e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61a172:	48 89 c7             	mov    rdi,rax
  61a175:	e8 34 1e 00 00       	call   61bfae
  61a17a:	eb 3a                	jmp    61a1b6
  61a17c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  61a180:	be 00 00 00 00       	mov    esi,0x0
  61a185:	48 89 c7             	mov    rdi,rax
  61a188:	e8 af 1e 00 00       	call   61c03c
  61a18d:	48 89 c2             	mov    rdx,rax
  61a190:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61a194:	48 89 d6             	mov    rsi,rdx
  61a197:	48 89 c7             	mov    rdi,rax
  61a19a:	e8 d3 1e 00 00       	call   61c072
  61a19f:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  61a1a3:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  61a1a7:	48 89 d6             	mov    rsi,rdx
  61a1aa:	48 89 c7             	mov    rdi,rax
  61a1ad:	e8 92 d0 ff ff       	call   617244
  61a1b2:	84 c0                	test   al,al
  61a1b4:	75 c6                	jne    61a17c
  61a1b6:	c9                   	leave
  61a1b7:	c3                   	ret
