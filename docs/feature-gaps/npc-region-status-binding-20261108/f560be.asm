  f560be:	55                   	push   rbp
  f560bf:	48 89 e5             	mov    rbp,rsp
  f560c2:	48 83 ec 10          	sub    rsp,0x10
  f560c6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f560ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f560ce:	48 8d 35 6b 6b f4 00 	lea    rsi,[rip+0xf46b6b]        # 1e9cc40
  f560d5:	48 89 c7             	mov    rdi,rax
  f560d8:	e8 0b 53 4f ff       	call   44b3e8
  f560dd:	c9                   	leave
  f560de:	c3                   	ret
