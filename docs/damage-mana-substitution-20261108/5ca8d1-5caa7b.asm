  5ca8d1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca8d8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca8de:	be b4 00 00 00       	mov    esi,0xb4
  5ca8e3:	48 89 c7             	mov    rdi,rax
  5ca8e6:	e8 4f 9f f0 ff       	call   4d483a
  5ca8eb:	89 85 50 fe ff ff    	mov    DWORD PTR [rbp-0x1b0],eax
  5ca8f1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca8f8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca8fe:	be b3 00 00 00       	mov    esi,0xb3
  5ca903:	48 89 c7             	mov    rdi,rax
  5ca906:	e8 2f 9f f0 ff       	call   4d483a
  5ca90b:	89 85 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],eax
  5ca911:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ca918:	0f 8e 5d 01 00 00    	jle    5caa7b
  5ca91e:	83 bd 50 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1b0],0x0
  5ca925:	0f 8e 50 01 00 00    	jle    5caa7b
  5ca92b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca932:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca938:	be e5 01 00 00       	mov    esi,0x1e5
  5ca93d:	48 89 c7             	mov    rdi,rax
  5ca940:	e8 f5 9e f0 ff       	call   4d483a
  5ca945:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5ca949:	f2 0f 10 0d 5f 90 dc 	movsd  xmm1,QWORD PTR [rip+0xdc905f]        # 13939b0
  5ca950:	00
  5ca951:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5ca955:	f2 0f 10 0d 5b 90 dc 	movsd  xmm1,QWORD PTR [rip+0xdc905b]        # 13939b8
  5ca95c:	00
  5ca95d:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5ca961:	66 0f 14 c0          	unpcklpd xmm0,xmm0
  5ca965:	66 0f 5a c0          	cvtpd2ps xmm0,xmm0
  5ca969:	f3 0f 11 85 58 fe ff 	movss  DWORD PTR [rbp-0x1a8],xmm0
  5ca970:	ff
  5ca971:	0f 57 c0             	xorps  xmm0,xmm0
  5ca974:	0f 2e 85 58 fe ff ff 	ucomiss xmm0,DWORD PTR [rbp-0x1a8]
  5ca97b:	0f 97 c0             	seta   al
  5ca97e:	84 c0                	test   al,al
  5ca980:	74 0b                	je     5ca98d
  5ca982:	b8 00 00 00 00       	mov    eax,0x0
  5ca987:	89 85 58 fe ff ff    	mov    DWORD PTR [rbp-0x1a8],eax
  5ca98d:	f3 0f 2a 85 50 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x1b0]
  5ca994:	ff
  5ca995:	f3 0f 59 85 58 fe ff 	mulss  xmm0,DWORD PTR [rbp-0x1a8]
  5ca99c:	ff
  5ca99d:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5ca9a1:	89 85 50 fe ff ff    	mov    DWORD PTR [rbp-0x1b0],eax
  5ca9a7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca9ae:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca9b4:	be 0f 00 00 00       	mov    esi,0xf
  5ca9b9:	48 89 c7             	mov    rdi,rax
  5ca9bc:	e8 79 9e f0 ff       	call   4d483a
  5ca9c1:	89 85 5c fe ff ff    	mov    DWORD PTR [rbp-0x1a4],eax
  5ca9c7:	8b 85 50 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1b0]
  5ca9cd:	48 98                	cdqe
  5ca9cf:	48 89 c1             	mov    rcx,rax
  5ca9d2:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca9d9:	ff
  5ca9da:	8b 95 54 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ac]
  5ca9e0:	89 d0                	mov    eax,edx
  5ca9e2:	c1 e0 02             	shl    eax,0x2
  5ca9e5:	01 d0                	add    eax,edx
  5ca9e7:	01 c0                	add    eax,eax
  5ca9e9:	48 98                	cdqe
  5ca9eb:	48 89 85 b0 f8 ff ff 	mov    QWORD PTR [rbp-0x750],rax
  5ca9f2:	48 89 ca             	mov    rdx,rcx
  5ca9f5:	48 89 d0             	mov    rax,rdx
  5ca9f8:	48 c1 fa 3f          	sar    rdx,0x3f
  5ca9fc:	48 f7 bd b0 f8 ff ff 	idiv   QWORD PTR [rbp-0x750]
  5caa03:	89 85 60 fe ff ff    	mov    DWORD PTR [rbp-0x1a0],eax
  5caa09:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa0f:	3b 85 5c fe ff ff    	cmp    eax,DWORD PTR [rbp-0x1a4]
  5caa15:	7e 0c                	jle    5caa23
  5caa17:	8b 85 5c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a4]
  5caa1d:	89 85 60 fe ff ff    	mov    DWORD PTR [rbp-0x1a0],eax
  5caa23:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa29:	89 c1                	mov    ecx,eax
  5caa2b:	0f af 8d 54 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1ac]
  5caa32:	ba 67 66 66 66       	mov    edx,0x66666667
  5caa37:	89 c8                	mov    eax,ecx
  5caa39:	f7 ea                	imul   edx
  5caa3b:	c1 fa 02             	sar    edx,0x2
  5caa3e:	89 c8                	mov    eax,ecx
  5caa40:	c1 f8 1f             	sar    eax,0x1f
  5caa43:	89 d1                	mov    ecx,edx
  5caa45:	29 c1                	sub    ecx,eax
  5caa47:	89 c8                	mov    eax,ecx
  5caa49:	48 98                	cdqe
  5caa4b:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5caa52:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa58:	89 c2                	mov    edx,eax
  5caa5a:	f7 da                	neg    edx
  5caa5c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5caa63:	48 05 c0 01 00 00    	add    rax,0x1c0
  5caa69:	b9 01 00 00 00       	mov    ecx,0x1
  5caa6e:	be 0f 00 00 00       	mov    esi,0xf
  5caa73:	48 89 c7             	mov    rdi,rax
  5caa76:	e8 65 01 04 00       	call   60abe0
