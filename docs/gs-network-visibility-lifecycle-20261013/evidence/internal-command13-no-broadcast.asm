# 0x5ab2f0..0x5ab354 exclusive
  5ab2f0:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5ab2f7:	00 00 00 
  5ab2fa:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5ab301:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5ab307:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  5ab30e:	89 85 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],eax
  5ab314:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5ab31b:	89 85 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],eax
  5ab321:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ab327:	83 f8 14             	cmp    eax,0x14
  5ab32a:	0f 87 be 16 00 00    	ja     5ac9ee
  5ab330:	89 c0                	mov    eax,eax
  5ab332:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5ab339:	00 
  5ab33a:	48 8d 05 cb c2 dd 00 	lea    rax,[rip+0xddc2cb]        # 138760c
  5ab341:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5ab344:	48 63 d0             	movsxd rdx,eax
  5ab347:	48 8d 05 be c2 dd 00 	lea    rax,[rip+0xddc2be]        # 138760c
  5ab34e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ab352:	ff e0                	jmp    rax
# 0x5abdee..0x5abe02 exclusive
  5abdee:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abdf5:	48 89 c7             	mov    rdi,rax
  5abdf8:	e8 79 a4 00 00       	call   5b6276
  5abdfd:	e9 ec 0b 00 00       	jmp    5ac9ee
# 0x5ac9ee..0x5aca44 exclusive
  5ac9ee:	83 bd 18 ff ff ff 00 	cmp    DWORD PTR [rbp-0xe8],0x0
  5ac9f5:	74 47                	je     5aca3e
  5ac9f7:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ac9fd:	0f b6 d0             	movzx  edx,al
  5aca00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aca07:	8b bd 24 ff ff ff    	mov    edi,DWORD PTR [rbp-0xdc]
  5aca0d:	8b b5 20 ff ff ff    	mov    esi,DWORD PTR [rbp-0xe0]
  5aca13:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5aca19:	8b 9d 54 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x1ac]
  5aca1f:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5aca22:	41 89 f9             	mov    r9d,edi
  5aca25:	41 89 f0             	mov    r8d,esi
  5aca28:	48 89 c6             	mov    rsi,rax
  5aca2b:	48 8b 05 b6 ff 8d 01 	mov    rax,QWORD PTR [rip+0x18dffb6]        # 1e8c9e8
  5aca32:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5aca39:	e8 72 ca 09 00       	call   6494b0
  5aca3e:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
