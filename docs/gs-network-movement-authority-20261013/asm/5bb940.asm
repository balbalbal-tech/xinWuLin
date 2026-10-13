SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005bb940:
  5bb940:	55                   	push   rbp
  5bb941:	48 89 e5             	mov    rbp,rsp
  5bb944:	53                   	push   rbx
  5bb945:	48 83 ec 28          	sub    rsp,0x28
  5bb949:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5bb94d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bb951:	be 17 00 00 00       	mov    esi,0x17
  5bb956:	48 89 c7             	mov    rdi,rax
  5bb959:	e8 a8 8f f1 ff       	call   4d4906
  5bb95e:	83 f8 01             	cmp    eax,0x1
  5bb961:	0f 94 c0             	sete   al
  5bb964:	84 c0                	test   al,al
  5bb966:	0f 84 91 00 00 00    	je     5bb9fd
  5bb96c:	48 8d 3d 6d bf dc 00 	lea    rdi,[rip+0xdcbf6d]        # 13878e0
  5bb973:	e8 93 ae 99 00       	call   f5680b
  5bb978:	89 c3                	mov    ebx,eax
  5bb97a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bb97e:	48 89 c7             	mov    rdi,rax
  5bb981:	e8 0e 42 04 00       	call   5ffb94
  5bb986:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bb98c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bb992:	48 8d 0d 66 bf dc 00 	lea    rcx,[rip+0xdcbf66]        # 13878ff
  5bb999:	89 da                	mov    edx,ebx
  5bb99b:	48 89 c6             	mov    rsi,rax
  5bb99e:	48 8b 05 43 10 8d 01 	mov    rax,QWORD PTR [rip+0x18d1043]        # 1e8c9e8
  5bb9a5:	48 89 c7             	mov    rdi,rax
  5bb9a8:	e8 01 64 ef ff       	call   4b1dae
  5bb9ad:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bb9b1:	be 18 00 00 00       	mov    esi,0x18
  5bb9b6:	48 89 c7             	mov    rdi,rax
  5bb9b9:	e8 08 f5 fe ff       	call   5aaec6
  5bb9be:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bb9c2:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bb9c9:	00 
  5bb9ca:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bb9d1:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bb9d7:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bb9dd:	b9 00 00 00 00       	mov    ecx,0x0
  5bb9e2:	ba 17 00 00 00       	mov    edx,0x17
  5bb9e7:	48 89 c6             	mov    rsi,rax
  5bb9ea:	48 8b 05 f7 0f 8d 01 	mov    rax,QWORD PTR [rip+0x18d0ff7]        # 1e8c9e8
  5bb9f1:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bb9f8:	e8 5d d9 08 00       	call   64935a
  5bb9fd:	b8 01 00 00 00       	mov    eax,0x1
  5bba02:	48 83 c4 28          	add    rsp,0x28
  5bba06:	5b                   	pop    rbx
  5bba07:	c9                   	leave
  5bba08:	c3                   	ret
