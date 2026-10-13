
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a186:
  66a186:	55                   	push   rbp
  66a187:	48 89 e5             	mov    rbp,rsp
  66a18a:	48 83 ec 30          	sub    rsp,0x30
  66a18e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66a192:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66a195:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66a199:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66a19c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a1a0:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66a1a4:	48 8b 05 1d 43 82 01 	mov    rax,QWORD PTR [rip+0x182431d]        # 1e8e4c8
  66a1ab:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a1b2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66a1b5:	89 d6                	mov    esi,edx
  66a1b7:	48 89 c7             	mov    rdi,rax
  66a1ba:	e8 7d ad e6 ff       	call   4d4f3c
  66a1bf:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66a1c3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66a1c8:	74 1d                	je     66a1e7
  66a1ca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66a1ce:	48 8d 50 05          	lea    rdx,[rax+0x5]
  66a1d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a1d6:	48 05 c0 00 00 00    	add    rax,0xc0
  66a1dc:	48 89 d6             	mov    rsi,rdx
  66a1df:	48 89 c7             	mov    rdi,rax
  66a1e2:	e8 8b 6f fc ff       	call   631172
  66a1e7:	c9                   	leave
  66a1e8:	c3                   	ret
