  5c93c5:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c93cb:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  5c93d1:	89 d1                	mov    ecx,edx
  5c93d3:	29 c1                	sub    ecx,eax
  5c93d5:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c93db:	8b 95 b8 fd ff ff    	mov    edx,DWORD PTR [rbp-0x248]
  5c93e1:	89 d3                	mov    ebx,edx
  5c93e3:	29 c3                	sub    ebx,eax
  5c93e5:	89 d8                	mov    eax,ebx
  5c93e7:	39 c1                	cmp    ecx,eax
  5c93e9:	0f 9c c2             	setl   dl
  5c93ec:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c93f3:	88 90 50 12 00 00    	mov    BYTE PTR [rax+0x1250],dl
