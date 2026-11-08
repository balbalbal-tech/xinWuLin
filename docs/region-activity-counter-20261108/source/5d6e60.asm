Static verified ELF disassembly; nearest-symbol annotations removed.

  5d6e60:	55                   	push   rbp
  5d6e61:	48 89 e5             	mov    rbp,rsp
  5d6e64:	48 83 ec 10          	sub    rsp,0x10
  5d6e68:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6e6c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e70:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  5d6e76:	83 f8 12             	cmp    eax,0x12
  5d6e79:	7e 19                	jle    5d6e94
  5d6e7b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e7f:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  5d6e85:	8d 50 ff             	lea    edx,[rax-0x1]
  5d6e88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e8c:	89 90 80 1f 00 00    	mov    DWORD PTR [rax+0x1f80],edx
  5d6e92:	eb 27                	jmp    5d6ebb
  5d6e94:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e98:	8b 10                	mov    edx,DWORD PTR [rax]
  5d6e9a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6e9e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5d6ea1:	89 d1                	mov    ecx,edx
  5d6ea3:	89 c2                	mov    edx,eax
  5d6ea5:	48 8d 35 d4 06 db 00 	lea    rsi,[rip+0xdb06d4]        # 1387580
  5d6eac:	bf 03 00 00 00       	mov    edi,0x3
  5d6eb1:	b8 00 00 00 00       	mov    eax,0x0
  5d6eb6:	e8 e1 93 98 00       	call   f6029c
  5d6ebb:	c9                   	leave
  5d6ebc:	c3                   	ret
