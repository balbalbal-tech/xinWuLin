
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d6f566 <_ZN12KEventCenterD1Ev@@Base+0x1ffe>:
  d6f566:	55                   	push   rbp
  d6f567:	48 89 e5             	mov    rbp,rsp
  d6f56a:	53                   	push   rbx
  d6f56b:	48 81 ec 08 01 00 00 	sub    rsp,0x108
  d6f572:	48 89 bd 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rdi
  d6f579:	89 b5 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],esi
  d6f57f:	48 89 95 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdx
  d6f586:	89 8d 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],ecx
  d6f58c:	4c 89 8d 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r9
  d6f593:	0f b6 c0             	movzx  eax,al
  d6f596:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  d6f59d:	00 
  d6f59e:	48 8d 05 29 00 00 00 	lea    rax,[rip+0x29]        # d6f5ce <_ZN12KEventCenterD1Ev@@Base+0x2066>
  d6f5a5:	48 29 d0             	sub    rax,rdx
  d6f5a8:	48 8d 55 ef          	lea    rdx,[rbp-0x11]
  d6f5ac:	ff e0                	jmp    rax
  d6f5ae:	0f 29 7a f1          	movaps XMMWORD PTR [rdx-0xf],xmm7
  d6f5b2:	0f 29 72 e1          	movaps XMMWORD PTR [rdx-0x1f],xmm6
  d6f5b6:	0f 29 6a d1          	movaps XMMWORD PTR [rdx-0x2f],xmm5
  d6f5ba:	0f 29 62 c1          	movaps XMMWORD PTR [rdx-0x3f],xmm4
  d6f5be:	0f 29 5a b1          	movaps XMMWORD PTR [rdx-0x4f],xmm3
  d6f5c2:	0f 29 52 a1          	movaps XMMWORD PTR [rdx-0x5f],xmm2
  d6f5c6:	0f 29 4a 91          	movaps XMMWORD PTR [rdx-0x6f],xmm1
  d6f5ca:	0f 29 42 81          	movaps XMMWORD PTR [rdx-0x7f],xmm0
  d6f5ce:	4c 89 85 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],r8
  d6f5d5:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  d6f5dc:	c7 00 28 00 00 00    	mov    DWORD PTR [rax],0x28
  d6f5e2:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  d6f5e9:	c7 40 04 30 00 00 00 	mov    DWORD PTR [rax+0x4],0x30
  d6f5f0:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  d6f5f7:	48 8d 55 10          	lea    rdx,[rbp+0x10]
  d6f5fb:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  d6f5ff:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  d6f606:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  d6f60d:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  d6f611:	48 8d bd 20 ff ff ff 	lea    rdi,[rbp-0xe0]
  d6f618:	48 8b b5 f8 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x108]
  d6f61f:	8b 8d 04 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xfc]
  d6f625:	48 8b 95 08 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf8]
  d6f62c:	8b 9d 14 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xec]
  d6f632:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  d6f639:	49 89 f9             	mov    r9,rdi
  d6f63c:	49 89 f0             	mov    r8,rsi
  d6f63f:	89 de                	mov    esi,ebx
  d6f641:	48 89 c7             	mov    rdi,rax
  d6f644:	e8 d1 00 00 00       	call   d6f71a <_ZN12KEventCenterD1Ev@@Base+0x21b2>
  d6f649:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  d6f64f:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  d6f655:	48 81 c4 08 01 00 00 	add    rsp,0x108
  d6f65c:	5b                   	pop    rbx
  d6f65d:	c9                   	leave
  d6f65e:	c3                   	ret
