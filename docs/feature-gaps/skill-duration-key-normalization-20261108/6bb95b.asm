  6bb95b:	55                   	push   rbp
  6bb95c:	48 89 e5             	mov    rbp,rsp
  6bb95f:	53                   	push   rbx
  6bb960:	48 83 ec 48          	sub    rsp,0x48
  6bb964:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  6bb968:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6bb96c:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  6bb970:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6bb974:	48 89 c7             	mov    rdi,rax
  6bb977:	e8 8a c9 e3 ff       	call   4f8306
  6bb97c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  6bb980:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6bb984:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6bb988:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6bb98b:	48 89 ce             	mov    rsi,rcx
  6bb98e:	48 89 c7             	mov    rdi,rax
  6bb991:	e8 84 07 00 00       	call   6bc11a
  6bb996:	48 83 c4 48          	add    rsp,0x48
  6bb99a:	5b                   	pop    rbx
  6bb99b:	c9                   	leave
  6bb99c:	c3                   	ret
