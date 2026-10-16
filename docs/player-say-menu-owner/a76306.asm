
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000a76306 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x1ec50>:
  a76306:	55                   	push   rbp
  a76307:	48 89 e5             	mov    rbp,rsp
  a7630a:	48 83 ec 10          	sub    rsp,0x10
  a7630e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  a76312:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  a76316:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  a7631a:	8b 80 98 70 00 00    	mov    eax,DWORD PTR [rax+0x7098]
  a76320:	8d 50 01             	lea    edx,[rax+0x1]
  a76323:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  a76327:	89 90 98 70 00 00    	mov    DWORD PTR [rax+0x7098],edx
  a7632d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  a76331:	8b 80 98 70 00 00    	mov    eax,DWORD PTR [rax+0x7098]
  a76337:	83 f8 03             	cmp    eax,0x3
  a7633a:	75 0e                	jne    a7634a <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x1ec94>
  a7633c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  a76340:	c7 80 98 70 00 00 00 	mov    DWORD PTR [rax+0x7098],0x0
  a76347:	00 00 00 
  a7634a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  a7634e:	8b 80 98 70 00 00    	mov    eax,DWORD PTR [rax+0x7098]
  a76354:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  a76358:	48 98                	cdqe
  a7635a:	48 69 d0 88 25 00 00 	imul   rdx,rax,0x2588
  a76361:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  a76365:	48 01 d1             	add    rcx,rdx
  a76368:	ba 88 25 00 00       	mov    edx,0x2588
  a7636d:	48 89 c6             	mov    rsi,rax
  a76370:	48 89 cf             	mov    rdi,rcx
  a76373:	e8 50 5c 9d ff       	call   44bfc8 <memcpy@plt>
  a76378:	c9                   	leave
  a76379:	c3                   	ret
