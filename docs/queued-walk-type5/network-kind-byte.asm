  649895:	c1 e0 10                                        	shl    eax,0x10
  649898:	41 8d 04 04                                     	lea    eax,[r12+rax*1]
  64989c:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  6498a2:	8b 95 3d fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1c3]
  6498a8:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498ac:	0f b6 80 94 00 00 00                            	movzx  eax,BYTE PTR [rax+0x94]
  6498b3:	0f be c0                                        	movsx  eax,al
  6498b6:	83 e0 3f                                        	and    eax,0x3f
  6498b9:	c1 e0 18                                        	shl    eax,0x18
  6498bc:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  6498bf:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  6498c5:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498c9:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6498cf:	88 85 47 fe ff ff                               	mov    BYTE PTR [rbp-0x1b9],al
  6498d5:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498d9:	0f b6 80 d0 00 00 00                            	movzx  eax,BYTE PTR [rax+0xd0]
  6498e0:	88 85 48 fe ff ff                               	mov    BYTE PTR [rbp-0x1b8],al
  6498e6:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498ea:	48 05 c0 01 00 00                               	add    rax,0x1c0
  6498f0:	be 99 00 00 00                                  	mov    esi,0x99
  6498f5:	48 89 c7                                        	mov    rdi,rax
  6498f8:	e8 3d af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
