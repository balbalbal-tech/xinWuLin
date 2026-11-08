  956018:	55                   	push   rbp
  956019:	48 89 e5             	mov    rbp,rsp
  95601c:	48 83 ec 20          	sub    rsp,0x20
  956020:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  956024:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  956027:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  95602b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  95602e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  956032:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  956036:	48 8d 48 54          	lea    rcx,[rax+0x54]
  95603a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  95603e:	48 89 08             	mov    QWORD PTR [rax],rcx
  956041:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  956045:	48 89 d6             	mov    rsi,rdx
  956048:	48 89 c7             	mov    rdi,rax
  95604b:	e8 90 07 00 00       	call   9567e0
  956050:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  956054:	c9                   	leave
  956055:	c3                   	ret
