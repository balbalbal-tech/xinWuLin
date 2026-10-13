SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005bb898:
  5bb898:	55                   	push   rbp
  5bb899:	48 89 e5             	mov    rbp,rsp
  5bb89c:	48 83 ec 20          	sub    rsp,0x20
  5bb8a0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5bb8a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb8a8:	be 02 00 00 00       	mov    esi,0x2
  5bb8ad:	48 89 c7             	mov    rdi,rax
  5bb8b0:	e8 2d 90 f1 ff       	call   4d48e2
  5bb8b5:	83 f8 01             	cmp    eax,0x1
  5bb8b8:	0f 95 c0             	setne  al
  5bb8bb:	84 c0                	test   al,al
  5bb8bd:	74 79                	je     5bb938
  5bb8bf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb8c3:	be 17 00 00 00       	mov    esi,0x17
  5bb8c8:	48 89 c7             	mov    rdi,rax
  5bb8cb:	e8 36 90 f1 ff       	call   4d4906
  5bb8d0:	83 f8 01             	cmp    eax,0x1
  5bb8d3:	0f 95 c0             	setne  al
  5bb8d6:	84 c0                	test   al,al
  5bb8d8:	74 5e                	je     5bb938
  5bb8da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb8de:	be 17 00 00 00       	mov    esi,0x17
  5bb8e3:	48 89 c7             	mov    rdi,rax
  5bb8e6:	e8 db f5 fe ff       	call   5aaec6
  5bb8eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb8ef:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5bb8f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb8f9:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5bb8ff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5bb903:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bb90a:	00 
  5bb90b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bb912:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bb918:	41 89 c8             	mov    r8d,ecx
  5bb91b:	89 d1                	mov    ecx,edx
  5bb91d:	ba 16 00 00 00       	mov    edx,0x16
  5bb922:	48 89 c6             	mov    rsi,rax
  5bb925:	48 8b 05 bc 10 8d 01 	mov    rax,QWORD PTR [rip+0x18d10bc]        # 1e8c9e8
  5bb92c:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bb933:	e8 22 da 08 00       	call   64935a
  5bb938:	b8 01 00 00 00       	mov    eax,0x1
  5bb93d:	c9                   	leave
  5bb93e:	c3                   	ret
