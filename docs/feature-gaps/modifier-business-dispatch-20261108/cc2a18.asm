  cc2a18:	55                   	push   rbp
  cc2a19:	48 89 e5             	mov    rbp,rsp
  cc2a1c:	48 83 ec 20          	sub    rsp,0x20
  cc2a20:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  cc2a24:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  cc2a27:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  cc2a2a:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  cc2a31:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  cc2a38:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  cc2a3b:	89 c6                	mov    esi,eax
  cc2a3d:	48 8b 05 dc ae 1c 01 	mov    rax,QWORD PTR [rip+0x11caedc]        # 1e8d920
  cc2a44:	48 8d 78 68          	lea    rdi,[rax+0x68]
  cc2a48:	e8 4f 97 00 00       	call   ccc19c
  cc2a4d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  cc2a51:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  cc2a56:	74 41                	je     cc2a99
  cc2a58:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  cc2a5c:	74 18                	je     cc2a76
  cc2a5e:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  cc2a62:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  cc2a66:	48 89 d6             	mov    rsi,rdx
  cc2a69:	48 89 c7             	mov    rdi,rax
  cc2a6c:	e8 9b f8 ff ff       	call   cc230c
  cc2a71:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  cc2a74:	eb 16                	jmp    cc2a8c
  cc2a76:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  cc2a7a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  cc2a7e:	48 89 d6             	mov    rsi,rdx
  cc2a81:	48 89 c7             	mov    rdi,rax
  cc2a84:	e8 45 f7 ff ff       	call   cc21ce
  cc2a89:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  cc2a8c:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  cc2a90:	74 07                	je     cc2a99
  cc2a92:	c7 45 f0 01 00 00 00 	mov    DWORD PTR [rbp-0x10],0x1
  cc2a99:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  cc2a9c:	c9                   	leave
  cc2a9d:	c3                   	ret
