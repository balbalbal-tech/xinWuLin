Disassembly of section .text:

00000000004a7086:
  4a7086:	55                   	push   rbp
  4a7087:	48 89 e5             	mov    rbp,rsp
  4a708a:	48 83 ec 20          	sub    rsp,0x20
  4a708e:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  4a7091:	c7 45 f0 01 00 00 00 	mov    DWORD PTR [rbp-0x10],0x1
  4a7098:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4a709f:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  4a70a3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a70a6:	41 b8 08 00 00 00    	mov    r8d,0x8
  4a70ac:	48 89 d1             	mov    rcx,rdx
  4a70af:	ba 0d 00 00 00       	mov    edx,0xd
  4a70b4:	be 01 00 00 00       	mov    esi,0x1
  4a70b9:	89 c7                	mov    edi,eax
  4a70bb:	e8 08 3f fa ff       	call   44afc8
  4a70c0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4a70c3:	89 c7                	mov    edi,eax
  4a70c5:	e8 4e 40 fa ff       	call   44b118
  4a70ca:	c9                   	leave
  4a70cb:	c3                   	ret
