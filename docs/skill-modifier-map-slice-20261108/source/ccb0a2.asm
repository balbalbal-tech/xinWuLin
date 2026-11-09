Static verified ELF disassembly; nearest-symbol annotations removed.

  ccb0a2:	55                   	push   rbp
  ccb0a3:	48 89 e5             	mov    rbp,rsp
  ccb0a6:	53                   	push   rbx
  ccb0a7:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
  ccb0ae:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  ccb0b5:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  ccb0bc:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb0c3:	48 89 c7             	mov    rdi,rax
  ccb0c6:	e8 27 ea ff ff       	call   cc9af2
  ccb0cb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  ccb0cf:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb0d6:	48 89 c7             	mov    rdi,rax
  ccb0d9:	e8 26 ea ff ff       	call   cc9b04
  ccb0de:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  ccb0e2:	c6 45 ef 01          	mov    BYTE PTR [rbp-0x11],0x1
  ccb0e6:	eb 6f                	jmp    ccb157
  ccb0e8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb0ec:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  ccb0f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb0f4:	48 89 c7             	mov    rdi,rax
  ccb0f7:	e8 f2 f7 ff ff       	call   cca8ee
  ccb0fc:	48 89 c3             	mov    rbx,rax
  ccb0ff:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  ccb106:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  ccb10d:	48 89 d6             	mov    rsi,rdx
  ccb110:	48 89 c7             	mov    rdi,rax
  ccb113:	e8 38 f8 ff ff       	call   cca950
  ccb118:	48 89 c1             	mov    rcx,rax
  ccb11b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb122:	48 89 da             	mov    rdx,rbx
  ccb125:	48 89 ce             	mov    rsi,rcx
  ccb128:	48 89 c7             	mov    rdi,rax
  ccb12b:	e8 70 99 79 ff       	call   464aa0
  ccb130:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  ccb133:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  ccb137:	74 0e                	je     ccb147
  ccb139:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb13d:	48 89 c7             	mov    rdi,rax
  ccb140:	e8 1d f8 ff ff       	call   cca962
  ccb145:	eb 0c                	jmp    ccb153
  ccb147:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccb14b:	48 89 c7             	mov    rdi,rax
  ccb14e:	e8 21 f8 ff ff       	call   cca974
  ccb153:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  ccb157:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  ccb15c:	0f 95 c0             	setne  al
  ccb15f:	84 c0                	test   al,al
  ccb161:	75 85                	jne    ccb0e8
  ccb163:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  ccb167:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  ccb16e:	48 89 d6             	mov    rsi,rdx
  ccb171:	48 89 c7             	mov    rdi,rax
  ccb174:	e8 2f ea ff ff       	call   cc9ba8
  ccb179:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  ccb17d:	0f 84 ab 00 00 00    	je     ccb22e
  ccb183:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb18a:	48 89 c7             	mov    rdi,rax
  ccb18d:	e8 4e 07 00 00       	call   ccb8e0
  ccb192:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  ccb199:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  ccb1a0:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  ccb1a7:	48 89 d6             	mov    rsi,rdx
  ccb1aa:	48 89 c7             	mov    rdi,rax
  ccb1ad:	e8 12 da ff ff       	call   cc8bc4
  ccb1b2:	84 c0                	test   al,al
  ccb1b4:	74 69                	je     ccb21f
  ccb1b6:	c6 85 7f ff ff ff 01 	mov    BYTE PTR [rbp-0x81],0x1
  ccb1bd:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  ccb1c1:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  ccb1c5:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  ccb1cc:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb1d3:	48 89 de             	mov    rsi,rbx
  ccb1d6:	48 89 c7             	mov    rdi,rax
  ccb1d9:	e8 e0 fd ff ff       	call   ccafbe
  ccb1de:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  ccb1e2:	48 8d 95 7f ff ff ff 	lea    rdx,[rbp-0x81]
  ccb1e9:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  ccb1ed:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  ccb1f4:	48 89 ce             	mov    rsi,rcx
  ccb1f7:	48 89 c7             	mov    rdi,rax
  ccb1fa:	e8 0d 07 00 00       	call   ccb90c
  ccb1ff:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  ccb206:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  ccb20d:	0f b6 85 68 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x98]
  ccb214:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  ccb21a:	e9 dd 00 00 00       	jmp    ccb2fc
  ccb21f:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  ccb226:	48 89 c7             	mov    rdi,rax
  ccb229:	e8 0c 07 00 00       	call   ccb93a
  ccb22e:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  ccb235:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  ccb239:	48 89 d6             	mov    rsi,rdx
  ccb23c:	48 89 c7             	mov    rdi,rax
  ccb23f:	e8 0c f7 ff ff       	call   cca950
  ccb244:	48 89 c3             	mov    rbx,rax
  ccb247:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  ccb24e:	48 89 c7             	mov    rdi,rax
  ccb251:	e8 aa e7 ff ff       	call   cc9a00
  ccb256:	48 89 c1             	mov    rcx,rax
  ccb259:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb260:	48 89 da             	mov    rdx,rbx
  ccb263:	48 89 ce             	mov    rsi,rcx
  ccb266:	48 89 c7             	mov    rdi,rax
  ccb269:	e8 32 98 79 ff       	call   464aa0
  ccb26e:	84 c0                	test   al,al
  ccb270:	74 57                	je     ccb2c9
  ccb272:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  ccb276:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  ccb27a:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  ccb27e:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  ccb285:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  ccb28c:	48 89 de             	mov    rsi,rbx
  ccb28f:	48 89 c7             	mov    rdi,rax
  ccb292:	e8 27 fd ff ff       	call   ccafbe
  ccb297:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  ccb29b:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  ccb29f:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  ccb2a3:	48 8d 45 90          	lea    rax,[rbp-0x70]
  ccb2a7:	48 89 ce             	mov    rsi,rcx
  ccb2aa:	48 89 c7             	mov    rdi,rax
  ccb2ad:	e8 5a 06 00 00       	call   ccb90c
  ccb2b2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  ccb2b6:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  ccb2bd:	0f b6 45 98          	movzx  eax,BYTE PTR [rbp-0x68]
  ccb2c1:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  ccb2c7:	eb 33                	jmp    ccb2fc
  ccb2c9:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  ccb2cd:	48 8d 55 d7          	lea    rdx,[rbp-0x29]
  ccb2d1:	48 8d 8d 30 ff ff ff 	lea    rcx,[rbp-0xd0]
  ccb2d8:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  ccb2dc:	48 89 ce             	mov    rsi,rcx
  ccb2df:	48 89 c7             	mov    rdi,rax
  ccb2e2:	e8 25 06 00 00       	call   ccb90c
  ccb2e7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  ccb2eb:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  ccb2f2:	0f b6 45 c8          	movzx  eax,BYTE PTR [rbp-0x38]
  ccb2f6:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  ccb2fc:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  ccb303:	8b 95 58 ff ff ff    	mov    edx,DWORD PTR [rbp-0xa8]
  ccb309:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
  ccb310:	5b                   	pop    rbx
  ccb311:	c9                   	leave
  ccb312:	c3                   	ret
