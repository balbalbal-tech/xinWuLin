  61c072:	55                   	push   rbp
  61c073:	48 89 e5             	mov    rbp,rsp
  61c076:	48 83 ec 20          	sub    rsp,0x20
  61c07a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61c07e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  61c082:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c086:	48 8d 50 08          	lea    rdx,[rax+0x8]
  61c08a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61c08e:	48 89 d6             	mov    rsi,rdx
  61c091:	48 89 c7             	mov    rdi,rax
  61c094:	e8 4f fc e2 ff       	call   44bce8
  61c099:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  61c09d:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  61c0a1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c0a5:	48 89 d6             	mov    rsi,rdx
  61c0a8:	48 89 c7             	mov    rdi,rax
  61c0ab:	e8 ea d8 ff ff       	call   61999a
  61c0b0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c0b4:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  61c0b8:	48 8d 50 ff          	lea    rdx,[rax-0x1]
  61c0bc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61c0c0:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  61c0c4:	c9                   	leave
  61c0c5:	c3                   	ret
