  60eaf8:	55                   	push   rbp
  60eaf9:	48 89 e5             	mov    rbp,rsp
  60eafc:	48 83 ec 10          	sub    rsp,0x10
  60eb00:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  60eb04:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  60eb07:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  60eb0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  60eb0e:	48 8d 90 e8 0b 00 00 	lea    rdx,[rax+0xbe8]
  60eb15:	48 8d 45 f4          	lea    rax,[rbp-0xc]
  60eb19:	48 89 c6             	mov    rsi,rax
  60eb1c:	48 89 d7             	mov    rdi,rdx
  60eb1f:	e8 ae 65 ee ff       	call   4f50d2
  60eb24:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  60eb28:	48 89 d6             	mov    rsi,rdx
  60eb2b:	48 89 c7             	mov    rdi,rax
  60eb2e:	e8 25 65 ee ff       	call   4f5058
  60eb33:	c9                   	leave
  60eb34:	c3                   	ret
