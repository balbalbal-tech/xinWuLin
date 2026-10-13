
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000072b202 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base>:
  72b202:	55                   	push   rbp
  72b203:	48 89 e5             	mov    rbp,rsp
  72b206:	48 83 ec 30          	sub    rsp,0x30
  72b20a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72b20e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72b211:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72b215:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72b218:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b21c:	48 89 c7             	mov    rdi,rax
  72b21f:	e8 ca ec d8 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  72b224:	85 c0                	test   eax,eax
  72b226:	75 2a                	jne    72b252 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0x50>
  72b228:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b22c:	be 05 00 00 00       	mov    esi,0x5
  72b231:	48 89 c7             	mov    rdi,rax
  72b234:	e8 cd 96 da ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  72b239:	85 c0                	test   eax,eax
  72b23b:	75 1c                	jne    72b259 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0x57>
  72b23d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b241:	be 06 00 00 00       	mov    esi,0x6
  72b246:	48 89 c7             	mov    rdi,rax
  72b249:	e8 b8 96 da ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  72b24e:	85 c0                	test   eax,eax
  72b250:	75 07                	jne    72b259 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0x57>
  72b252:	b8 01 00 00 00       	mov    eax,0x1
  72b257:	eb 05                	jmp    72b25e <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0x5c>
  72b259:	b8 00 00 00 00       	mov    eax,0x0
  72b25e:	84 c0                	test   al,al
  72b260:	75 63                	jne    72b2c5 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0xc3>
  72b262:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b266:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  72b26c:	8d 50 01             	lea    edx,[rax+0x1]
  72b26f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b273:	89 90 5c 13 00 00    	mov    DWORD PTR [rax+0x135c],edx
  72b279:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b27d:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  72b283:	85 c0                	test   eax,eax
  72b285:	7e 3f                	jle    72b2c6 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0xc4>
  72b287:	c6 45 f0 29          	mov    BYTE PTR [rbp-0x10],0x29
  72b28b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b28f:	48 89 c7             	mov    rdi,rax
  72b292:	e8 33 ec d8 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72b297:	89 45 f1             	mov    DWORD PTR [rbp-0xf],eax
  72b29a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  72b29e:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  72b2a2:	41 b8 64 00 00 00    	mov    r8d,0x64
  72b2a8:	b9 09 00 00 00       	mov    ecx,0x9
  72b2ad:	48 89 c6             	mov    rsi,rax
  72b2b0:	48 8b 05 31 17 76 01 	mov    rax,QWORD PTR [rip+0x1761731]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72b2b7:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  72b2be:	e8 87 d1 f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  72b2c3:	eb 01                	jmp    72b2c6 <_ZN17KSpecialAttribute14NpcCorpseClearEiP4KNpci@@Base+0xc4>
  72b2c5:	90                   	nop
  72b2c6:	c9                   	leave
  72b2c7:	c3                   	ret
