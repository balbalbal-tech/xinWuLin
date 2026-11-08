
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

000000000060c3e9 <.data+0x20c3e9>:
  60c3e9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c3f0:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60c3f7:	48 89 d6             	mov    rsi,rdx
  60c3fa:	48 89 c7             	mov    rdi,rax
  60c3fd:	e8 0e 84 ec ff       	call   0x4d4810
  60c402:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c409:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c410:	84 c0                	test   al,al
  60c412:	0f 84 a0 00 00 00    	je     0x60c4b8
  60c418:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c41f:	0f 84 93 00 00 00    	je     0x60c4b8
  60c425:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c42c:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c430:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c437:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c43a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c441:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c444:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c44b:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c44f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c456:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c459:	89 c7                	mov    edi,eax
  60c45b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c462:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c466:	0f be d0             	movsx  edx,al
  60c469:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c470:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c474:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c47b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c482:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c489:	00
  60c48a:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c48e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c492:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c497:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c49a:	45 89 c1             	mov    r9d,r8d
  60c49d:	41 89 f8             	mov    r8d,edi
  60c4a0:	89 d1                	mov    ecx,edx
  60c4a2:	48 89 f2             	mov    rdx,rsi
  60c4a5:	48 89 c6             	mov    rsi,rax
  60c4a8:	48 8b 05 39 05 88 01 	mov    rax,QWORD PTR [rip+0x1880539]        # 0x1e8c9e8
  60c4af:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c4b3:	e8 f6 33 10 00       	call   0x70f8ae
  60c4b8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c4bf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c4c2:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60c4c5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c4cc:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60c4d3:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  60c4d7:	48 89 c6             	mov    rsi,rax
  60c4da:	48 89 d7             	mov    rdi,rdx
  60c4dd:	e8 8e 72 ee ff       	call   0x4f3770
  60c4e2:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
