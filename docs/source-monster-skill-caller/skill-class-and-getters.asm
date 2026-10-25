
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000069c01c:
  69c01c:	55                   	push   rbp
  69c01d:	48 89 e5             	mov    rbp,rsp
  69c020:	41 54                	push   r12
  69c022:	53                   	push   rbx
  69c023:	48 83 ec 10          	sub    rsp,0x10
  69c027:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  69c02b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c02f:	48 89 c7             	mov    rdi,rax
  69c032:	e8 63 56 01 00       	call   6b169a
  69c037:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c03b:	48 8b 15 86 1f 7f 01 	mov    rdx,QWORD PTR [rip+0x17f1f86]        # 1e8dfc8
  69c042:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  69c046:	48 89 10             	mov    QWORD PTR [rax],rdx


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b13e4:
  6b13e4:	55                   	push   rbp
  6b13e5:	48 89 e5             	mov    rbp,rsp
  6b13e8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b13ec:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6b13ef:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  6b13f2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b13f6:	48 63 d2             	movsxd rdx,edx
  6b13f9:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6b13fd:	c9                   	leave
  6b13fe:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b1400:
  6b1400:	55                   	push   rbp
  6b1401:	48 89 e5             	mov    rbp,rsp
  6b1404:	53                   	push   rbx
  6b1405:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  6b1409:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  6b140c:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  6b140f:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6b1412:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6b1415:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  6b1419:	48 63 da             	movsxd rbx,edx
  6b141c:	48 63 d0             	movsxd rdx,eax
  6b141f:	48 89 d0             	mov    rax,rdx
  6b1422:	48 c1 e0 02          	shl    rax,0x2
  6b1426:	48 01 d0             	add    rax,rdx
  6b1429:	48 01 c0             	add    rax,rax
  6b142c:	48 01 d0             	add    rax,rdx
  6b142f:	48 c1 e0 03          	shl    rax,0x3
  6b1433:	48 01 d8             	add    rax,rbx
  6b1436:	48 83 c0 24          	add    rax,0x24
  6b143a:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6b143e:	5b                   	pop    rbx
  6b143f:	c9                   	leave
  6b1440:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006aa77e:
  6aa77e:	55                   	push   rbp
  6aa77f:	48 89 e5             	mov    rbp,rsp
  6aa782:	53                   	push   rbx
  6aa783:	48 83 ec 28          	sub    rsp,0x28
  6aa787:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6aa78b:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6aa78f:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  6aa792:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  6aa795:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  6aa799:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6aa79d:	75 19                	jne    6aa7b8
  6aa79f:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6aa7a2:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6aa7a5:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa7ad:	48 89 de             	mov    rsi,rbx
  6aa7b0:	48 89 c7             	mov    rdi,rax
  6aa7b3:	e8 fe b1 ff ff       	call   6a59b6
  6aa7b8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6aa7bb:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  6aa7bf:	48 63 d0             	movsxd rdx,eax
  6aa7c2:	48 89 d0             	mov    rax,rdx
  6aa7c5:	48 c1 e0 02          	shl    rax,0x2
  6aa7c9:	48 01 d0             	add    rax,rdx
  6aa7cc:	48 01 c0             	add    rax,rax
  6aa7cf:	48 01 d0             	add    rax,rdx
  6aa7d2:	48 c1 e0 05          	shl    rax,0x5
  6aa7d6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aa7da:	48 05 90 00 00 00    	add    rax,0x90
  6aa7e0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aa7e3:	85 c0                	test   eax,eax
  6aa7e5:	75 48                	jne    6aa82f
  6aa7e7:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  6aa7ea:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  6aa7ed:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6aa7f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6aa7f5:	48 89 de             	mov    rsi,rbx
  6aa7f8:	48 89 c7             	mov    rdi,rax
  6aa7fb:	e8 00 ba ff ff       	call   6a6200
  6aa800:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6aa803:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  6aa807:	48 63 d0             	movsxd rdx,eax
  6aa80a:	48 89 d0             	mov    rax,rdx
  6aa80d:	48 c1 e0 02          	shl    rax,0x2
  6aa811:	48 01 d0             	add    rax,rdx
  6aa814:	48 01 c0             	add    rax,rax
  6aa817:	48 01 d0             	add    rax,rdx
  6aa81a:	48 c1 e0 05          	shl    rax,0x5
  6aa81e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aa822:	48 05 90 00 00 00    	add    rax,0x90
  6aa828:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  6aa82f:	b8 01 00 00 00       	mov    eax,0x1
  6aa834:	48 83 c4 28          	add    rsp,0x28
  6aa838:	5b                   	pop    rbx
  6aa839:	c9                   	leave
  6aa83a:	c3                   	ret
