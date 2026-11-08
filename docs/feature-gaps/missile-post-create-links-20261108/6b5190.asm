  6b5190:	55                   	push   rbp
  6b5191:	48 89 e5             	mov    rbp,rsp
  6b5194:	48 83 ec 30          	sub    rsp,0x30
  6b5198:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6b519c:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6b519f:	48 8b 05 5a 8e 7d 01 	mov    rax,QWORD PTR [rip+0x17d8e5a]        # 1e8e000
  6b51a6:	48 89 c7             	mov    rdi,rax
  6b51a9:	e8 24 27 f2 ff       	call   5d78d2
  6b51ae:	48 89 c1             	mov    rcx,rax
  6b51b1:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6b51b4:	48 63 d0             	movsxd rdx,eax
  6b51b7:	48 89 d0             	mov    rax,rdx
  6b51ba:	48 c1 e0 03          	shl    rax,0x3
  6b51be:	48 01 d0             	add    rax,rdx
  6b51c1:	48 c1 e0 05          	shl    rax,0x5
  6b51c5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6b51c9:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6b51cd:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6b51d1:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  6b51d5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6b51d9:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6b51de:	74 4a                	je     6b522a
  6b51e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b51e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b51e7:	48 83 c0 10          	add    rax,0x10
  6b51eb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b51ee:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6b51f2:	be 00 00 00 00       	mov    esi,0x0
  6b51f7:	48 89 d7             	mov    rdi,rdx
  6b51fa:	ff d0                	call   rax
  6b51fc:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6b51ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b5203:	48 8d 90 e0 02 00 00 	lea    rdx,[rax+0x2e0]
  6b520a:	48 8d 45 ec          	lea    rax,[rbp-0x14]
  6b520e:	48 89 c6             	mov    rsi,rax
  6b5211:	48 89 d7             	mov    rdi,rdx
  6b5214:	e8 b9 fe e3 ff       	call   4f50d2
  6b5219:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  6b521d:	48 89 d6             	mov    rsi,rdx
  6b5220:	48 89 c7             	mov    rdi,rax
  6b5223:	e8 30 fe e3 ff       	call   4f5058
  6b5228:	eb 01                	jmp    6b522b
  6b522a:	90                   	nop
  6b522b:	c9                   	leave
  6b522c:	c3                   	ret
