
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>:
  4ca0a4:	55                   	push   rbp
  4ca0a5:	48 89 e5             	mov    rbp,rsp
  4ca0a8:	53                   	push   rbx
  4ca0a9:	48 83 ec 48          	sub    rsp,0x48
  4ca0ad:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  4ca0b1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  4ca0b4:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  4ca0b7:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4ca0be:	48 8b 05 03 44 9c 01 	mov    rax,QWORD PTR [rip+0x19c4403]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca0c5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4ca0cc:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4ca0cf:	89 d6                	mov    esi,edx
  4ca0d1:	48 89 c7             	mov    rdi,rax
  4ca0d4:	e8 55 13 ff ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4ca0d9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca0dd:	48 8b 05 e4 43 9c 01 	mov    rax,QWORD PTR [rip+0x19c43e4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca0e4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4ca0eb:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca0ee:	89 d6                	mov    esi,edx
  4ca0f0:	48 89 c7             	mov    rdi,rax
  4ca0f3:	e8 36 13 ff ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4ca0f8:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4ca0fc:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ca101:	74 23                	je     4ca126 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb0ac>
  4ca103:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ca108:	74 1c                	je     4ca126 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb0ac>
  4ca10a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca10e:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  4ca111:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca115:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4ca118:	39 c2                	cmp    edx,eax
  4ca11a:	74 0a                	je     4ca126 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb0ac>
  4ca11c:	b8 ff ff ff ff       	mov    eax,0xffffffff
  4ca121:	e9 3f 01 00 00       	jmp    4ca265 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb1eb>
  4ca126:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca12a:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  4ca12d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca131:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  4ca134:	39 c2                	cmp    edx,eax
  4ca136:	0f 85 ab 00 00 00    	jne    4ca1e7 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb16d>
  4ca13c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca140:	8b 90 80 00 00 00    	mov    edx,DWORD PTR [rax+0x80]
  4ca146:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca14a:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  4ca150:	89 d1                	mov    ecx,edx
  4ca152:	29 c1                	sub    ecx,eax
  4ca154:	89 c8                	mov    eax,ecx
  4ca156:	c1 e0 05             	shl    eax,0x5
  4ca159:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4ca15c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca160:	8b 90 8c 00 00 00    	mov    edx,DWORD PTR [rax+0x8c]
  4ca166:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca16a:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  4ca170:	89 d3                	mov    ebx,edx
  4ca172:	29 c3                	sub    ebx,eax
  4ca174:	89 d8                	mov    eax,ebx
  4ca176:	c1 f8 0a             	sar    eax,0xa
  4ca179:	01 45 e8             	add    DWORD PTR [rbp-0x18],eax
  4ca17c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca180:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  4ca186:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca18a:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  4ca190:	89 d6                	mov    esi,edx
  4ca192:	29 c6                	sub    esi,eax
  4ca194:	89 f0                	mov    eax,esi
  4ca196:	c1 e0 05             	shl    eax,0x5
  4ca199:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4ca19c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca1a0:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  4ca1a6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca1aa:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  4ca1b0:	89 d1                	mov    ecx,edx
  4ca1b2:	29 c1                	sub    ecx,eax
  4ca1b4:	89 c8                	mov    eax,ecx
  4ca1b6:	c1 f8 0a             	sar    eax,0xa
  4ca1b9:	01 45 ec             	add    DWORD PTR [rbp-0x14],eax
  4ca1bc:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ca1bf:	89 c2                	mov    edx,eax
  4ca1c1:	0f af 55 e8          	imul   edx,DWORD PTR [rbp-0x18]
  4ca1c5:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4ca1c8:	0f af 45 ec          	imul   eax,DWORD PTR [rbp-0x14]
  4ca1cc:	8d 04 02             	lea    eax,[rdx+rax*1]
  4ca1cf:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  4ca1d3:	0f 14 c0             	unpcklps xmm0,xmm0
  4ca1d6:	0f 5a c0             	cvtps2pd xmm0,xmm0
  4ca1d9:	e8 5a 13 f8 ff       	call   44b538 <sqrt@plt>
  4ca1de:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  4ca1e2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4ca1e5:	eb 7b                	jmp    4ca262 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb1e8>
  4ca1e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca1eb:	48 8d 55 cc          	lea    rdx,[rbp-0x34]
  4ca1ef:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  4ca1f3:	48 89 ce             	mov    rsi,rcx
  4ca1f6:	48 89 c7             	mov    rdi,rax
  4ca1f9:	e8 8c 5a 13 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  4ca1fe:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ca202:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  4ca206:	48 8d 4d c8          	lea    rcx,[rbp-0x38]
  4ca20a:	48 89 ce             	mov    rsi,rcx
  4ca20d:	48 89 c7             	mov    rdi,rax
  4ca210:	e8 75 5a 13 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  4ca215:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  4ca218:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ca21b:	89 d1                	mov    ecx,edx
  4ca21d:	29 c1                	sub    ecx,eax
  4ca21f:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  4ca222:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ca225:	89 d3                	mov    ebx,edx
  4ca227:	29 c3                	sub    ebx,eax
  4ca229:	89 d8                	mov    eax,ebx
  4ca22b:	89 ca                	mov    edx,ecx
  4ca22d:	0f af d0             	imul   edx,eax
  4ca230:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  4ca233:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4ca236:	89 cb                	mov    ebx,ecx
  4ca238:	29 c3                	sub    ebx,eax
  4ca23a:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  4ca23d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4ca240:	89 ce                	mov    esi,ecx
  4ca242:	29 c6                	sub    esi,eax
  4ca244:	89 f0                	mov    eax,esi
  4ca246:	0f af c3             	imul   eax,ebx
  4ca249:	8d 04 02             	lea    eax,[rdx+rax*1]
  4ca24c:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  4ca250:	0f 14 c0             	unpcklps xmm0,xmm0
  4ca253:	0f 5a c0             	cvtps2pd xmm0,xmm0
  4ca256:	e8 dd 12 f8 ff       	call   44b538 <sqrt@plt>
  4ca25b:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  4ca25f:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4ca262:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ca265:	48 83 c4 48          	add    rsp,0x48
  4ca269:	5b                   	pop    rbx
  4ca26a:	c9                   	leave
  4ca26b:	c3                   	ret
