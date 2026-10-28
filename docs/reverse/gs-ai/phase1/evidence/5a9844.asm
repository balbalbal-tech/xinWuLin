
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a9844:
  5a9844:	55                   	push   rbp
  5a9845:	48 89 e5             	mov    rbp,rsp
  5a9848:	48 83 ec 10          	sub    rsp,0x10
  5a984c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a9850:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9854:	c7 80 60 01 00 00 00 	mov    DWORD PTR [rax+0x160],0x0
  5a985b:	00 00 00 
  5a985e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9862:	c6 80 25 19 00 00 00 	mov    BYTE PTR [rax+0x1925],0x0
  5a9869:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a986d:	48 8d 90 c0 01 00 00 	lea    rdx,[rax+0x1c0]
  5a9874:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9878:	48 89 c6             	mov    rsi,rax
  5a987b:	48 89 d7             	mov    rdi,rdx
  5a987e:	e8 f1 d4 05 00       	call   606d74
  5a9883:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9887:	c7 80 20 12 00 00 02 	mov    DWORD PTR [rax+0x1220],0x2
  5a988e:	00 00 00 
  5a9891:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9895:	c6 80 84 13 00 00 00 	mov    BYTE PTR [rax+0x1384],0x0
  5a989c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98a0:	c7 80 40 18 00 00 ff 	mov    DWORD PTR [rax+0x1840],0xffffffff
  5a98a7:	ff ff ff 
  5a98aa:	48 8b 05 17 4c 8e 01 	mov    rax,QWORD PTR [rip+0x18e4c17]        # 1e8e4c8
  5a98b1:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5a98b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98b8:	89 90 d8 18 00 00    	mov    DWORD PTR [rax+0x18d8],edx
  5a98be:	48 8b 05 03 4c 8e 01 	mov    rax,QWORD PTR [rip+0x18e4c03]        # 1e8e4c8
  5a98c5:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5a98c8:	89 c2                	mov    edx,eax
  5a98ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98ce:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5a98d4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98d8:	c7 80 48 18 00 00 64 	mov    DWORD PTR [rax+0x1848],0x64
  5a98df:	00 00 00 
  5a98e2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98e6:	be 00 00 00 00       	mov    esi,0x0
  5a98eb:	48 89 c7             	mov    rdi,rax
  5a98ee:	e8 bb 6c 05 00       	call   6005ae
  5a98f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a98f7:	48 8d 90 f8 0e 00 00 	lea    rdx,[rax+0xef8]
  5a98fe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9902:	48 89 c6             	mov    rsi,rax
  5a9905:	48 89 d7             	mov    rdi,rdx
  5a9908:	e8 33 17 fe ff       	call   58b040
  5a990d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9911:	48 8d 90 28 19 00 00 	lea    rdx,[rax+0x1928]
  5a9918:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a991c:	48 89 c6             	mov    rsi,rax
  5a991f:	48 89 d7             	mov    rdi,rdx
  5a9922:	e8 cd 86 71 00       	call   cc1ff4
  5a9927:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a992b:	c7 80 6c 01 00 00 00 	mov    DWORD PTR [rax+0x16c],0x0
  5a9932:	00 00 00 
  5a9935:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9939:	c7 80 dc 19 00 00 00 	mov    DWORD PTR [rax+0x19dc],0x0
  5a9940:	00 00 00 
  5a9943:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9947:	c7 80 e0 19 00 00 00 	mov    DWORD PTR [rax+0x19e0],0x0
  5a994e:	00 00 00 
  5a9951:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9955:	48 05 e4 19 00 00    	add    rax,0x19e4
  5a995b:	ba 40 00 00 00       	mov    edx,0x40
  5a9960:	be 00 00 00 00       	mov    esi,0x0
  5a9965:	48 89 c7             	mov    rdi,rax
  5a9968:	e8 fb 18 ea ff       	call   44b268
  5a996d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a9971:	c7 80 24 1a 00 00 00 	mov    DWORD PTR [rax+0x1a24],0x0
  5a9978:	00 00 00 
  5a997b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a997f:	48 c7 80 28 1a 00 00 	mov    QWORD PTR [rax+0x1a28],0x0
  5a9986:	00 00 00 00 
  5a998a:	c9                   	leave
  5a998b:	c3                   	ret
