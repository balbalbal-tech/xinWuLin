  61bf82:	55                   	push   rbp
  61bf83:	48 89 e5             	mov    rbp,rsp
  61bf86:	48 83 ec 20          	sub    rsp,0x20
  61bf8a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61bf8e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bf92:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  61bf96:	48 89 c2             	mov    rdx,rax
  61bf99:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  61bf9d:	48 89 d6             	mov    rsi,rdx
  61bfa0:	48 89 c7             	mov    rdi,rax
  61bfa3:	e8 6a e6 ff ff       	call   61a612
  61bfa8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61bfac:	c9                   	leave
  61bfad:	c3                   	ret
