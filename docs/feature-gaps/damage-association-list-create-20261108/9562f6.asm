  9562f6:	55                   	push   rbp
  9562f7:	48 89 e5             	mov    rbp,rsp
  9562fa:	48 83 ec 20          	sub    rsp,0x20
  9562fe:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  956302:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  956306:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  95630a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  95630e:	48 89 c6             	mov    rsi,rax
  956311:	bf 54 00 00 00       	mov    edi,0x54
  956316:	e8 1b 6e b0 ff       	call   45d136
  95631b:	48 89 c2             	mov    rdx,rax
  95631e:	48 85 d2             	test   rdx,rdx
  956321:	74 58                	je     95637b
  956323:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  956327:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  95632a:	48 89 08             	mov    QWORD PTR [rax],rcx
  95632d:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  956331:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  956335:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  956339:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  95633d:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  956341:	48 89 48 18          	mov    QWORD PTR [rax+0x18],rcx
  956345:	48 8b 4a 20          	mov    rcx,QWORD PTR [rdx+0x20]
  956349:	48 89 48 20          	mov    QWORD PTR [rax+0x20],rcx
  95634d:	48 8b 4a 28          	mov    rcx,QWORD PTR [rdx+0x28]
  956351:	48 89 48 28          	mov    QWORD PTR [rax+0x28],rcx
  956355:	48 8b 4a 30          	mov    rcx,QWORD PTR [rdx+0x30]
  956359:	48 89 48 30          	mov    QWORD PTR [rax+0x30],rcx
  95635d:	48 8b 4a 38          	mov    rcx,QWORD PTR [rdx+0x38]
  956361:	48 89 48 38          	mov    QWORD PTR [rax+0x38],rcx
  956365:	48 8b 4a 40          	mov    rcx,QWORD PTR [rdx+0x40]
  956369:	48 89 48 40          	mov    QWORD PTR [rax+0x40],rcx
  95636d:	48 8b 4a 48          	mov    rcx,QWORD PTR [rdx+0x48]
  956371:	48 89 48 48          	mov    QWORD PTR [rax+0x48],rcx
  956375:	8b 52 50             	mov    edx,DWORD PTR [rdx+0x50]
  956378:	89 50 50             	mov    DWORD PTR [rax+0x50],edx
  95637b:	c9                   	leave
  95637c:	c3                   	ret
