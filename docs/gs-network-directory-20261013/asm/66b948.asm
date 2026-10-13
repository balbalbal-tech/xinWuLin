
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b948:
  66b948:	55                   	push   rbp
  66b949:	48 89 e5             	mov    rbp,rsp
  66b94c:	48 83 ec 30          	sub    rsp,0x30
  66b950:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b954:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b957:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b95b:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b95e:	48 8b 05 63 2b 82 01 	mov    rax,QWORD PTR [rip+0x1822b63]        # 1e8e4c8
  66b965:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b96c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b96f:	89 d6                	mov    esi,edx
  66b971:	48 89 c7             	mov    rdi,rax
  66b974:	e8 c3 95 e6 ff       	call   4d4f3c
  66b979:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66b97d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  66b982:	74 1d                	je     66b9a1
  66b984:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66b988:	48 05 e0 71 08 00    	add    rax,0x871e0
  66b98e:	48 89 c7             	mov    rdi,rax
  66b991:	e8 28 87 fb ff       	call   6240be
  66b996:	85 c0                	test   eax,eax
  66b998:	74 07                	je     66b9a1
  66b99a:	b8 01 00 00 00       	mov    eax,0x1
  66b99f:	eb 05                	jmp    66b9a6
  66b9a1:	b8 00 00 00 00       	mov    eax,0x0
  66b9a6:	84 c0                	test   al,al
  66b9a8:	74 25                	je     66b9cf
  66b9aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66b9ae:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b9b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66b9b6:	48 8d 50 01          	lea    rdx,[rax+0x1]
  66b9ba:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66b9be:	48 05 e0 71 08 00    	add    rax,0x871e0
  66b9c4:	48 89 d6             	mov    rsi,rdx
  66b9c7:	48 89 c7             	mov    rdi,rax
  66b9ca:	e8 9b 87 fb ff       	call   62416a
  66b9cf:	c9                   	leave
  66b9d0:	c3                   	ret
