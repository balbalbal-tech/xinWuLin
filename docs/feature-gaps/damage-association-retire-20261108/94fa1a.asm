  94fa1a:	55                   	push   rbp
  94fa1b:	48 89 e5             	mov    rbp,rsp
  94fa1e:	48 83 ec 30          	sub    rsp,0x30
  94fa22:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  94fa26:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  94fa2a:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  94fa2f:	0f 84 c3 00 00 00    	je     94faf8
  94fa35:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94fa39:	48 89 c7             	mov    rdi,rax
  94fa3c:	e8 11 3a b9 ff       	call   4e3452
  94fa41:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  94fa45:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  94fa4a:	0f 84 ab 00 00 00    	je     94fafb
  94fa50:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  94fa54:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  94fa5b:	3c 14                	cmp    al,0x14
  94fa5d:	0f 85 9b 00 00 00    	jne    94fafe
  94fa63:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  94fa6a:	00
  94fa6b:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  94fa72:	00
  94fa73:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94fa77:	8b 80 e4 68 00 00    	mov    eax,DWORD PTR [rax+0x68e4]
  94fa7d:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94fa81:	f3 0f 10 0d 77 e5 af 	movss  xmm1,DWORD PTR [rip+0xafe577]        # 144e000
  94fa88:	00
  94fa89:	f3 0f 5e c1          	divss  xmm0,xmm1
  94fa8d:	0f 14 c0             	unpcklps xmm0,xmm0
  94fa90:	0f 5a c8             	cvtps2pd xmm1,xmm0
  94fa93:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94fa97:	8b 80 e0 68 00 00    	mov    eax,DWORD PTR [rax+0x68e0]
  94fa9d:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94faa1:	f3 0f 10 15 57 e5 af 	movss  xmm2,DWORD PTR [rip+0xafe557]        # 144e000
  94faa8:	00
  94faa9:	f3 0f 5e c2          	divss  xmm0,xmm2
  94faad:	0f 14 c0             	unpcklps xmm0,xmm0
  94fab0:	0f 5a c0             	cvtps2pd xmm0,xmm0
  94fab3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  94fab7:	48 8d 35 56 cd af 00 	lea    rsi,[rip+0xafcd56]        # 144c814
  94fabe:	48 89 c7             	mov    rdi,rax
  94fac1:	b8 02 00 00 00       	mov    eax,0x2
  94fac6:	e8 ed c4 af ff       	call   44bfb8
  94facb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  94facf:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  94fad5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94fad9:	48 89 d1             	mov    rcx,rdx
  94fadc:	ba 32 00 00 00       	mov    edx,0x32
  94fae1:	89 c6                	mov    esi,eax
  94fae3:	48 8b 05 fe ce 53 01 	mov    rax,QWORD PTR [rip+0x153cefe]        # 1e8c9e8
  94faea:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  94faf1:	e8 64 e7 cf ff       	call   64e25a
  94faf6:	eb 07                	jmp    94faff
  94faf8:	90                   	nop
  94faf9:	eb 04                	jmp    94faff
  94fafb:	90                   	nop
  94fafc:	eb 01                	jmp    94faff
  94fafe:	90                   	nop
  94faff:	c9                   	leave
  94fb00:	c3                   	ret
