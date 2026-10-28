
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006cf16c:
  6cf16c:	55                   	push   rbp
  6cf16d:	48 89 e5             	mov    rbp,rsp
  6cf170:	48 83 ec 10          	sub    rsp,0x10
  6cf174:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cf178:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6cf17b:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  6cf17f:	0f 8e ca 00 00 00    	jle    6cf24f
  6cf185:	48 8b 05 c4 c0 7b 01 	mov    rax,QWORD PTR [rip+0x17bc0c4]        # 1e8b250
  6cf18c:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6cf18f:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  6cf192:	0f 8e b7 00 00 00    	jle    6cf24f
  6cf198:	48 8b 05 61 ee 7b 01 	mov    rax,QWORD PTR [rip+0x17bee61]        # 1e8e000
  6cf19f:	48 89 c7             	mov    rdi,rax
  6cf1a2:	e8 2b 87 f0 ff       	call   5d78d2
  6cf1a7:	48 89 c1             	mov    rcx,rax
  6cf1aa:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf1ad:	48 63 d0             	movsxd rdx,eax
  6cf1b0:	48 89 d0             	mov    rax,rdx
  6cf1b3:	48 c1 e0 03          	shl    rax,0x3
  6cf1b7:	48 01 d0             	add    rax,rdx
  6cf1ba:	48 c1 e0 05          	shl    rax,0x5
  6cf1be:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf1c2:	8b 80 14 01 00 00    	mov    eax,DWORD PTR [rax+0x114]
  6cf1c8:	85 c0                	test   eax,eax
  6cf1ca:	0f 94 c0             	sete   al
  6cf1cd:	84 c0                	test   al,al
  6cf1cf:	74 7e                	je     6cf24f
  6cf1d1:	48 8b 05 28 ee 7b 01 	mov    rax,QWORD PTR [rip+0x17bee28]        # 1e8e000
  6cf1d8:	48 89 c7             	mov    rdi,rax
  6cf1db:	e8 f2 86 f0 ff       	call   5d78d2
  6cf1e0:	48 89 c1             	mov    rcx,rax
  6cf1e3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf1e6:	48 63 d0             	movsxd rdx,eax
  6cf1e9:	48 89 d0             	mov    rax,rdx
  6cf1ec:	48 c1 e0 03          	shl    rax,0x3
  6cf1f0:	48 01 d0             	add    rax,rdx
  6cf1f3:	48 c1 e0 05          	shl    rax,0x5
  6cf1f7:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf1fb:	48 8d 90 f8 00 00 00 	lea    rdx,[rax+0xf8]
  6cf202:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cf206:	48 05 98 00 00 00    	add    rax,0x98
  6cf20c:	48 89 d6             	mov    rsi,rdx
  6cf20f:	48 89 c7             	mov    rdi,rax
  6cf212:	e8 f9 55 e0 ff       	call   4d4810
  6cf217:	48 8b 05 e2 ed 7b 01 	mov    rax,QWORD PTR [rip+0x17bede2]        # 1e8e000
  6cf21e:	48 89 c7             	mov    rdi,rax
  6cf221:	e8 ac 86 f0 ff       	call   5d78d2
  6cf226:	48 89 c1             	mov    rcx,rax
  6cf229:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf22c:	48 63 d0             	movsxd rdx,eax
  6cf22f:	48 89 d0             	mov    rax,rdx
  6cf232:	48 c1 e0 03          	shl    rax,0x3
  6cf236:	48 01 d0             	add    rax,rdx
  6cf239:	48 c1 e0 05          	shl    rax,0x5
  6cf23d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf241:	48 05 f8 00 00 00    	add    rax,0xf8
  6cf247:	48 89 c7             	mov    rdi,rax
  6cf24a:	e8 41 93 00 00       	call   6d8590
  6cf24f:	c9                   	leave
  6cf250:	c3                   	ret
