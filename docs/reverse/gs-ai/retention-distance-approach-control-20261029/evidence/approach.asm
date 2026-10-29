
exact-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>:
  641faa:	55                   	push   rbp
  641fab:	48 89 e5             	mov    rbp,rsp
  641fae:	53                   	push   rbx
  641faf:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  641fb3:	89 75 dc             	mov    DWORD PTR [rbp-0x24],esi
  641fb6:	89 55 d8             	mov    DWORD PTR [rbp-0x28],edx
  641fb9:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  641fbc:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  641fc0:	4c 89 4d c8          	mov    QWORD PTR [rbp-0x38],r9
  641fc4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  641fc7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  641fca:	29 c2                	sub    edx,eax
  641fcc:	89 d0                	mov    eax,edx
  641fce:	c1 f8 1f             	sar    eax,0x1f
  641fd1:	31 c2                	xor    edx,eax
  641fd3:	29 c2                	sub    edx,eax
  641fd5:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  641fd8:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  641fdb:	89 cb                	mov    ebx,ecx
  641fdd:	29 c3                	sub    ebx,eax
  641fdf:	89 d8                	mov    eax,ebx
  641fe1:	89 c1                	mov    ecx,eax
  641fe3:	c1 f9 1f             	sar    ecx,0x1f
  641fe6:	31 c8                	xor    eax,ecx
  641fe8:	29 c8                	sub    eax,ecx
  641fea:	8d 04 02             	lea    eax,[rdx+rax*1]
  641fed:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  641ff1:	f3 0f 11 45 f0       	movss  DWORD PTR [rbp-0x10],xmm0
  641ff6:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  641ffa:	74 08                	je     642004 <_ZN11KResListSvrD1Ev@@Base+0x17e54>
  641ffc:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  641fff:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  642002:	eb 07                	jmp    64200b <_ZN11KResListSvrD1Ev@@Base+0x17e5b>
  642004:	c7 45 f4 28 00 00 00 	mov    DWORD PTR [rbp-0xc],0x28
  64200b:	f3 0f 2a 45 f4       	cvtsi2ss xmm0,DWORD PTR [rbp-0xc]
  642010:	0f 2e 45 f0          	ucomiss xmm0,DWORD PTR [rbp-0x10]
  642014:	0f 97 c0             	seta   al
  642017:	84 c0                	test   al,al
  642019:	74 17                	je     642032 <_ZN11KResListSvrD1Ev@@Base+0x17e82>
  64201b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64201f:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  642022:	89 10                	mov    DWORD PTR [rax],edx
  642024:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  642028:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  64202b:	89 10                	mov    DWORD PTR [rax],edx
  64202d:	e9 82 00 00 00       	jmp    6420b4 <_ZN11KResListSvrD1Ev@@Base+0x17f04>
  642032:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  642035:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  642038:	89 d1                	mov    ecx,edx
  64203a:	29 c1                	sub    ecx,eax
  64203c:	89 c8                	mov    eax,ecx
  64203e:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  642042:	f3 0f 2a 4d f4       	cvtsi2ss xmm1,DWORD PTR [rbp-0xc]
  642047:	f3 0f 10 55 f0       	movss  xmm2,DWORD PTR [rbp-0x10]
  64204c:	0f 28 da             	movaps xmm3,xmm2
  64204f:	f3 0f 5e d9          	divss  xmm3,xmm1
  642053:	0f 28 cb             	movaps xmm1,xmm3
  642056:	0f 28 d0             	movaps xmm2,xmm0
  642059:	f3 0f 5e d1          	divss  xmm2,xmm1
  64205d:	0f 28 ca             	movaps xmm1,xmm2
  642060:	f3 0f 2a 45 d4       	cvtsi2ss xmm0,DWORD PTR [rbp-0x2c]
  642065:	f3 0f 58 c1          	addss  xmm0,xmm1
  642069:	f3 0f 2c d0          	cvttss2si edx,xmm0
  64206d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  642071:	89 10                	mov    DWORD PTR [rax],edx
  642073:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  642076:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  642079:	89 d1                	mov    ecx,edx
  64207b:	29 c1                	sub    ecx,eax
  64207d:	89 c8                	mov    eax,ecx
  64207f:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  642083:	f3 0f 2a 4d f4       	cvtsi2ss xmm1,DWORD PTR [rbp-0xc]
  642088:	f3 0f 10 55 f0       	movss  xmm2,DWORD PTR [rbp-0x10]
  64208d:	0f 28 da             	movaps xmm3,xmm2
  642090:	f3 0f 5e d9          	divss  xmm3,xmm1
  642094:	0f 28 cb             	movaps xmm1,xmm3
  642097:	0f 28 d0             	movaps xmm2,xmm0
  64209a:	f3 0f 5e d1          	divss  xmm2,xmm1
  64209e:	0f 28 ca             	movaps xmm1,xmm2
  6420a1:	f3 0f 2a 45 d0       	cvtsi2ss xmm0,DWORD PTR [rbp-0x30]
  6420a6:	f3 0f 58 c1          	addss  xmm0,xmm1
  6420aa:	f3 0f 2c d0          	cvttss2si edx,xmm0
  6420ae:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  6420b2:	89 10                	mov    DWORD PTR [rax],edx
  6420b4:	b8 01 00 00 00       	mov    eax,0x1
  6420b9:	5b                   	pop    rbx
  6420ba:	c9                   	leave
  6420bb:	c3                   	ret
