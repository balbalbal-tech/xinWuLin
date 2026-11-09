  d3b14c:	55                   	push   rbp
  d3b14d:	48 89 e5             	mov    rbp,rsp
  d3b150:	48 83 ec 10          	sub    rsp,0x10
  d3b154:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  d3b158:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  d3b15c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  d3b160:	48 05 42 06 00 00    	add    rax,0x642
  d3b166:	ba 10 00 00 00       	mov    edx,0x10
  d3b16b:	be 00 00 00 00       	mov    esi,0x0
  d3b170:	48 89 c7             	mov    rdi,rax
  d3b173:	e8 f0 00 71 ff       	call   44b268
  d3b178:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  d3b17c:	48 05 54 06 00 00    	add    rax,0x654
  d3b182:	ba 90 00 00 00       	mov    edx,0x90
  d3b187:	be 00 00 00 00       	mov    esi,0x0
  d3b18c:	48 89 c7             	mov    rdi,rax
  d3b18f:	e8 d4 00 71 ff       	call   44b268
  d3b194:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  d3b198:	48 05 3c 06 00 00    	add    rax,0x63c
  d3b19e:	ba 06 00 00 00       	mov    edx,0x6
  d3b1a3:	be 00 00 00 00       	mov    esi,0x0
  d3b1a8:	48 89 c7             	mov    rdi,rax
  d3b1ab:	e8 b8 00 71 ff       	call   44b268
  d3b1b0:	c9                   	leave
  d3b1b1:	c3                   	ret
