  94f5b7:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f5bb:	ba ff ff ff ff       	mov    edx,0xffffffff
  94f5c0:	48 89 c6             	mov    rsi,rax
  94f5c3:	48 8b 05 1e d4 53 01 	mov    rax,QWORD PTR [rip+0x153d41e]        # 1e8c9e8
  94f5ca:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  94f5d1:	e8 d8 ab cf ff       	call   64a1ae
  94f5d6:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f5dd:	8b 80 e0 68 00 00    	mov    eax,DWORD PTR [rax+0x68e0]
  94f5e3:	89 c2                	mov    edx,eax
  94f5e5:	2b 55 8c             	sub    edx,DWORD PTR [rbp-0x74]
  94f5e8:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f5ef:	89 90 e0 68 00 00    	mov    DWORD PTR [rax+0x68e0],edx
  94f5f5:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  94f5fc:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  94f603:	48 89 d6             	mov    rsi,rdx
  94f606:	48 89 c7             	mov    rdi,rax
  94f609:	e8 0c 04 00 00       	call   94fa1a
