  5ce1e2:	55                   	push   rbp
  5ce1e3:	48 89 e5             	mov    rbp,rsp
  5ce1e6:	53                   	push   rbx
  5ce1e7:	48 83 ec 28          	sub    rsp,0x28
  5ce1eb:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ce1ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce1f3:	48 83 c0 70          	add    rax,0x70
  5ce1f7:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ce1fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce1ff:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ce205:	83 f8 04             	cmp    eax,0x4
  5ce208:	75 07                	jne    5ce211
  5ce20a:	b8 02 00 00 00       	mov    eax,0x2
  5ce20f:	eb 05                	jmp    5ce216
  5ce211:	b8 00 00 00 00       	mov    eax,0x0
  5ce216:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5ce21a:	8b 52 14             	mov    edx,DWORD PTR [rdx+0x14]
  5ce21d:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5ce221:	8b 59 10             	mov    ebx,DWORD PTR [rcx+0x10]
  5ce224:	48 8b 0d 3d fd 8b 01 	mov    rcx,QWORD PTR [rip+0x18bfd3d]        # 1e8df68
  5ce22b:	48 8b 31             	mov    rsi,QWORD PTR [rcx]
  5ce22e:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5ce232:	8b 49 04             	mov    ecx,DWORD PTR [rcx+0x4]
  5ce235:	48 63 c9             	movsxd rcx,ecx
  5ce238:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5ce23f:	48 8d 0c 0e          	lea    rcx,[rsi+rcx*1]
  5ce243:	48 8b 71 18          	mov    rsi,QWORD PTR [rcx+0x18]
  5ce247:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5ce24b:	8b 49 0c             	mov    ecx,DWORD PTR [rcx+0xc]
  5ce24e:	48 63 c9             	movsxd rcx,ecx
  5ce251:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5ce258:	48 8d 3c 0e          	lea    rdi,[rsi+rcx*1]
  5ce25c:	89 c1                	mov    ecx,eax
  5ce25e:	89 de                	mov    esi,ebx
  5ce260:	e8 27 22 10 00       	call   6d048c
  5ce265:	48 83 c4 28          	add    rsp,0x28
  5ce269:	5b                   	pop    rbx
  5ce26a:	c9                   	leave
  5ce26b:	c3                   	ret
